using System;
using System.Diagnostics;
using System.Globalization;

namespace Nexyl.Core.Logging
{
    /// <summary>
    /// Nexyl logging facade (FR-CORE-01, D-015). Entries go to every registered <see cref="ILogSink"/> whose
    /// minimum level they reach. A disabled level does not format or allocate. Trace and Debug calls are
    /// <c>[Conditional]</c>: they are removed from the calling code unless the caller is compiled with
    /// <c>UNITY_EDITOR</c> or <c>NEXYL_LOG_VERBOSE</c>, so they never reach player builds.
    /// </summary>
    /// <remarks>
    /// Sinks live for the whole code domain and survive play mode changes; add them idempotently with a stable id.
    /// Level settings are reset on every play mode entry (<see cref="ResetConfiguration"/>).
    /// </remarks>
#if UNITY_6000_5_OR_NEWER
    // Static state is reset by NexylLifecycle, not by Unity (D-052, K-09).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class NexylLog
    {
        /// <summary>The minimum level after <see cref="ResetConfiguration"/>.</summary>
        public const LogLevel DefaultMinimumLevel = LogLevel.Info;

        /// <summary>Category used by the logging system itself.</summary>
        public const string Category = "Nexyl.Core.Logging";

        private const int NoSink = int.MaxValue;

        private static readonly object Gate = new object();

        // Copy-on-write arrays: writers lock, readers take a snapshot without locking.
        private static SinkSlot[] _sinks = new SinkSlot[0];
        private static CategoryLevel[] _categoryLevels = new CategoryLevel[0];
        private static volatile int _minimumLevel = (int)DefaultMinimumLevel;
        private static volatile int _lowestSinkLevel = NoSink;

        [ThreadStatic]
        private static bool _reportingSinkFailure;

        /// <summary>Global minimum level, used for categories without their own level.</summary>
        public static LogLevel MinimumLevel
        {
            get => (LogLevel)_minimumLevel;
            set => _minimumLevel = (int)value;
        }

        /// <summary>
        /// Sets the minimum level of a category and its sub-categories. For example, <c>Nexyl.Core</c> also
        /// applies to <c>Nexyl.Core.Lifecycle</c>, unless that category has its own level.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <param name="level">The minimum level.</param>
        public static void SetCategoryLevel(string category, LogLevel level)
        {
            if (string.IsNullOrEmpty(category))
            {
                throw new ArgumentException("Category must not be empty.", nameof(category));
            }

            lock (Gate)
            {
                var current = _categoryLevels;
                for (var i = 0; i < current.Length; i++)
                {
                    if (string.Equals(current[i].Category, category, StringComparison.Ordinal))
                    {
                        var copy = (CategoryLevel[])current.Clone();
                        copy[i] = new CategoryLevel(category, level);
                        _categoryLevels = copy;
                        return;
                    }
                }

                var grown = new CategoryLevel[current.Length + 1];
                Array.Copy(current, grown, current.Length);
                grown[current.Length] = new CategoryLevel(category, level);
                _categoryLevels = grown;
            }
        }

        /// <summary>Removes the level of a category.</summary>
        /// <param name="category">The category.</param>
        /// <returns>True if the category had its own level.</returns>
        public static bool ClearCategoryLevel(string category)
        {
            lock (Gate)
            {
                var current = _categoryLevels;
                var index = -1;
                for (var i = 0; i < current.Length; i++)
                {
                    if (string.Equals(current[i].Category, category, StringComparison.Ordinal))
                    {
                        index = i;
                        break;
                    }
                }

                if (index < 0)
                {
                    return false;
                }

                var shrunk = new CategoryLevel[current.Length - 1];
                Array.Copy(current, 0, shrunk, 0, index);
                Array.Copy(current, index + 1, shrunk, index, current.Length - index - 1);
                _categoryLevels = shrunk;
                return true;
            }
        }

        /// <summary>Restores the default level settings. Sinks are kept. Registered as a lifecycle reset.</summary>
        public static void ResetConfiguration()
        {
            lock (Gate)
            {
                _minimumLevel = (int)DefaultMinimumLevel;
                _categoryLevels = new CategoryLevel[0];
            }
        }

        /// <summary>Adds a sink, or replaces the sink that has the same id. Safe to call repeatedly.</summary>
        /// <param name="id">Stable id, for example <c>nexyl.console</c>.</param>
        /// <param name="sink">The sink.</param>
        public static void AddSink(string id, ILogSink sink)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("Sink id must not be empty.", nameof(id));
            }

            if (sink == null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            lock (Gate)
            {
                var current = _sinks;
                SinkSlot[] next;
                var index = IndexOf(current, id);
                if (index >= 0)
                {
                    next = (SinkSlot[])current.Clone();
                    next[index] = new SinkSlot(id, sink);
                }
                else
                {
                    next = new SinkSlot[current.Length + 1];
                    Array.Copy(current, next, current.Length);
                    next[current.Length] = new SinkSlot(id, sink);
                }

                Publish(next);
            }
        }

        /// <summary>Removes a sink.</summary>
        /// <param name="id">The sink id.</param>
        /// <returns>True if the sink was registered.</returns>
        public static bool RemoveSink(string id)
        {
            lock (Gate)
            {
                var current = _sinks;
                var index = IndexOf(current, id);
                if (index < 0)
                {
                    return false;
                }

                var next = new SinkSlot[current.Length - 1];
                Array.Copy(current, 0, next, 0, index);
                Array.Copy(current, index + 1, next, index, current.Length - index - 1);
                Publish(next);
                return true;
            }
        }

        /// <summary>Gets a registered sink.</summary>
        /// <param name="id">The sink id.</param>
        /// <param name="sink">The sink, or null.</param>
        /// <returns>True if a sink with this id is registered.</returns>
        public static bool TryGetSink(string id, out ILogSink? sink)
        {
            var current = _sinks;
            var index = IndexOf(current, id);
            sink = index >= 0 ? current[index].Sink : null;
            return index >= 0;
        }

        /// <summary>Flushes every sink.</summary>
        public static void Flush()
        {
            var sinks = _sinks;
            for (var i = 0; i < sinks.Length; i++)
            {
                try
                {
                    sinks[i].Sink.Flush();
                }
                catch (Exception ex)
                {
                    ReportSinkFailure(sinks, i, ex);
                }
            }
        }

        /// <summary>Returns true if an entry of this level and category would reach at least one sink.</summary>
        /// <param name="level">The level.</param>
        /// <param name="category">The category.</param>
        /// <returns>True if enabled.</returns>
        public static bool IsEnabled(LogLevel level, string category)
        {
            var value = (int)level;
            return value >= _lowestSinkLevel && value >= (int)ThresholdFor(category);
        }

        /// <summary>Writes an entry if its level is enabled for the category.</summary>
        /// <param name="level">The level.</param>
        /// <param name="category">The category.</param>
        /// <param name="message">The message.</param>
        /// <param name="exception">Optional exception.</param>
        /// <param name="context">Optional project-relative object or asset reference.</param>
        /// <param name="runId">Optional command run id.</param>
        public static void Write(LogLevel level, string category, string message, Exception? exception = null,
            string? context = null, string? runId = null)
        {
            if (!IsEnabled(level, category))
            {
                return;
            }

            Dispatch(new LogEntry(DateTime.UtcNow, level, category, message ?? string.Empty,
                exception?.ToString(), context, runId));
        }

        /// <summary>Writes a Trace entry. Compiled out of player builds.</summary>
        /// <param name="category">The category.</param>
        /// <param name="message">The message.</param>
        [Conditional("UNITY_EDITOR"), Conditional("NEXYL_LOG_VERBOSE")]
        public static void Trace(string category, string message) => Write(LogLevel.Trace, category, message);

        /// <summary>Writes a formatted Trace entry. Compiled out of player builds.</summary>
        /// <typeparam name="T0">Type of the argument.</typeparam>
        /// <param name="category">The category.</param>
        /// <param name="format">Composite format string, formatted with the invariant culture.</param>
        /// <param name="arg0">The argument.</param>
        [Conditional("UNITY_EDITOR"), Conditional("NEXYL_LOG_VERBOSE")]
        public static void Trace<T0>(string category, string format, T0 arg0)
        {
            if (IsEnabled(LogLevel.Trace, category))
            {
                Write(LogLevel.Trace, category, string.Format(CultureInfo.InvariantCulture, format, arg0));
            }
        }

        /// <summary>Writes a Debug entry. Compiled out of player builds.</summary>
        /// <param name="category">The category.</param>
        /// <param name="message">The message.</param>
        [Conditional("UNITY_EDITOR"), Conditional("NEXYL_LOG_VERBOSE")]
        public static void Debug(string category, string message) => Write(LogLevel.Debug, category, message);

        /// <summary>Writes a formatted Debug entry. Compiled out of player builds.</summary>
        /// <typeparam name="T0">Type of the argument.</typeparam>
        /// <param name="category">The category.</param>
        /// <param name="format">Composite format string, formatted with the invariant culture.</param>
        /// <param name="arg0">The argument.</param>
        [Conditional("UNITY_EDITOR"), Conditional("NEXYL_LOG_VERBOSE")]
        public static void Debug<T0>(string category, string format, T0 arg0)
        {
            if (IsEnabled(LogLevel.Debug, category))
            {
                Write(LogLevel.Debug, category, string.Format(CultureInfo.InvariantCulture, format, arg0));
            }
        }

        /// <summary>Writes an Info entry.</summary>
        /// <param name="category">The category.</param>
        /// <param name="message">The message.</param>
        public static void Info(string category, string message) => Write(LogLevel.Info, category, message);

        /// <summary>Writes a formatted Info entry. Formats only when the level is enabled.</summary>
        /// <typeparam name="T0">Type of the argument.</typeparam>
        /// <param name="category">The category.</param>
        /// <param name="format">Composite format string, formatted with the invariant culture.</param>
        /// <param name="arg0">The argument.</param>
        public static void Info<T0>(string category, string format, T0 arg0)
        {
            if (IsEnabled(LogLevel.Info, category))
            {
                Write(LogLevel.Info, category, string.Format(CultureInfo.InvariantCulture, format, arg0));
            }
        }

        /// <summary>Writes a formatted Info entry. Formats only when the level is enabled.</summary>
        /// <typeparam name="T0">Type of the first argument.</typeparam>
        /// <typeparam name="T1">Type of the second argument.</typeparam>
        /// <param name="category">The category.</param>
        /// <param name="format">Composite format string, formatted with the invariant culture.</param>
        /// <param name="arg0">The first argument.</param>
        /// <param name="arg1">The second argument.</param>
        public static void Info<T0, T1>(string category, string format, T0 arg0, T1 arg1)
        {
            if (IsEnabled(LogLevel.Info, category))
            {
                Write(LogLevel.Info, category, string.Format(CultureInfo.InvariantCulture, format, arg0, arg1));
            }
        }

        /// <summary>Writes a Warning entry. Use it only for problems the user can fix.</summary>
        /// <param name="category">The category.</param>
        /// <param name="message">The message.</param>
        public static void Warning(string category, string message) => Write(LogLevel.Warning, category, message);

        /// <summary>Writes a formatted Warning entry. Formats only when the level is enabled.</summary>
        /// <typeparam name="T0">Type of the argument.</typeparam>
        /// <param name="category">The category.</param>
        /// <param name="format">Composite format string, formatted with the invariant culture.</param>
        /// <param name="arg0">The argument.</param>
        public static void Warning<T0>(string category, string format, T0 arg0)
        {
            if (IsEnabled(LogLevel.Warning, category))
            {
                Write(LogLevel.Warning, category, string.Format(CultureInfo.InvariantCulture, format, arg0));
            }
        }

        /// <summary>Writes an Error entry. Use it only for failures the user can fix.</summary>
        /// <param name="category">The category.</param>
        /// <param name="message">The message.</param>
        public static void Error(string category, string message) => Write(LogLevel.Error, category, message);

        /// <summary>Writes an Error entry with an exception. Use it only for failures the user can fix.</summary>
        /// <param name="category">The category.</param>
        /// <param name="exception">The exception; its type, message and stack trace are kept.</param>
        /// <param name="message">The message.</param>
        public static void Error(string category, Exception exception, string message) =>
            Write(LogLevel.Error, category, message, exception);

        /// <summary>Writes a formatted Error entry. Formats only when the level is enabled.</summary>
        /// <typeparam name="T0">Type of the argument.</typeparam>
        /// <param name="category">The category.</param>
        /// <param name="format">Composite format string, formatted with the invariant culture.</param>
        /// <param name="arg0">The argument.</param>
        public static void Error<T0>(string category, string format, T0 arg0)
        {
            if (IsEnabled(LogLevel.Error, category))
            {
                Write(LogLevel.Error, category, string.Format(CultureInfo.InvariantCulture, format, arg0));
            }
        }

        private static void Dispatch(in LogEntry entry)
        {
            var sinks = _sinks;
            for (var i = 0; i < sinks.Length; i++)
            {
                var sink = sinks[i].Sink;
                if (entry.Level < sink.MinimumLevel)
                {
                    continue;
                }

                try
                {
                    sink.Write(entry);
                }
                catch (Exception ex)
                {
                    ReportSinkFailure(sinks, i, ex);
                }
            }
        }

        private static void ReportSinkFailure(SinkSlot[] sinks, int failedIndex, Exception exception)
        {
            // A failing sink is reported to the other sinks once. If reporting fails too, there is nowhere
            // left to report it, so that second failure is dropped on purpose.
            if (_reportingSinkFailure)
            {
                return;
            }

            _reportingSinkFailure = true;
            try
            {
                var message = string.Format(CultureInfo.InvariantCulture,
                    "{0} Log sink '{1}' threw {2}: {3} Fix or remove the sink.",
                    Diagnostics.DiagnosticCodes.LogSinkFailed, sinks[failedIndex].Id, exception.GetType().Name, exception.Message);
                var report = new LogEntry(DateTime.UtcNow, LogLevel.Error, Category, message, exception.ToString());
                for (var i = 0; i < sinks.Length; i++)
                {
                    if (i == failedIndex)
                    {
                        continue;
                    }

                    try
                    {
                        sinks[i].Sink.Write(report);
                    }
                    catch (Exception)
                    {
                        // Intentionally dropped, see above.
                    }
                }
            }
            finally
            {
                _reportingSinkFailure = false;
            }
        }

        private static LogLevel ThresholdFor(string category)
        {
            var levels = _categoryLevels;
            if (levels.Length == 0 || category == null)
            {
                return (LogLevel)_minimumLevel;
            }

            var bestLength = -1;
            var best = (LogLevel)_minimumLevel;
            for (var i = 0; i < levels.Length; i++)
            {
                var key = levels[i].Category;
                if (key.Length <= bestLength || key.Length > category.Length)
                {
                    continue;
                }

                var matches = string.CompareOrdinal(category, 0, key, 0, key.Length) == 0
                    && (category.Length == key.Length || category[key.Length] == '.');
                if (matches)
                {
                    bestLength = key.Length;
                    best = levels[i].Level;
                }
            }

            return best;
        }

        private static int IndexOf(SinkSlot[] sinks, string id)
        {
            for (var i = 0; i < sinks.Length; i++)
            {
                if (string.Equals(sinks[i].Id, id, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        private static void Publish(SinkSlot[] sinks)
        {
            var lowest = NoSink;
            for (var i = 0; i < sinks.Length; i++)
            {
                var level = (int)sinks[i].Sink.MinimumLevel;
                if (level < lowest)
                {
                    lowest = level;
                }
            }

            _sinks = sinks;
            _lowestSinkLevel = lowest;
        }

        private readonly struct SinkSlot
        {
            public SinkSlot(string id, ILogSink sink)
            {
                Id = id;
                Sink = sink;
            }

            public string Id { get; }

            public ILogSink Sink { get; }
        }

        private readonly struct CategoryLevel
        {
            public CategoryLevel(string category, LogLevel level)
            {
                Category = category;
                Level = level;
            }

            public string Category { get; }

            public LogLevel Level { get; }
        }
    }
}
