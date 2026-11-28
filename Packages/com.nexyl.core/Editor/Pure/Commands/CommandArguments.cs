using System;
using System.Collections.Generic;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// Immutable, ordinal name-value arguments of a command run. Names are snake_case. Two names are reserved:
    /// <c>confirm</c> (<c>true</c> runs a destructive command for real) and <c>dry_run</c> (<c>true</c> forces a plan).
    /// </summary>
#if UNITY_6000_5_OR_NEWER
    // Only the immutable Empty instance is static (D-052).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public sealed class CommandArguments
    {
        /// <summary>Reserved argument that confirms a destructive run (D-019).</summary>
        public const string Confirm = "confirm";

        /// <summary>Reserved argument that forces a dry-run.</summary>
        public const string DryRun = "dry_run";

        private readonly Dictionary<string, string> _values;
        private readonly string[] _names;

        private CommandArguments(Dictionary<string, string> values)
        {
            _values = values;
            _names = new string[values.Count];
            values.Keys.CopyTo(_names, 0);
            Array.Sort(_names, StringComparer.Ordinal);
        }

        /// <summary>No arguments.</summary>
        public static CommandArguments Empty { get; } = new CommandArguments(new Dictionary<string, string>(StringComparer.Ordinal));

        /// <summary>The argument names in ordinal order.</summary>
        public IReadOnlyList<string> Names => _names;

        /// <summary>True when <c>confirm=true</c> was given.</summary>
        public bool IsConfirmed => IsTrue(Confirm);

        /// <summary>True when <c>dry_run=true</c> was given.</summary>
        public bool IsDryRunRequested => IsTrue(DryRun);

        /// <summary>Creates arguments from name-value pairs. A later duplicate name replaces the earlier value.</summary>
        /// <param name="pairs">The pairs.</param>
        /// <returns>The arguments.</returns>
        /// <exception cref="ArgumentException">A name is empty.</exception>
        public static CommandArguments From(IEnumerable<KeyValuePair<string, string>> pairs)
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var pair in pairs)
            {
                if (string.IsNullOrEmpty(pair.Key))
                {
                    throw new ArgumentException("Argument names must not be empty.", nameof(pairs));
                }

                values[pair.Key] = pair.Value ?? string.Empty;
            }

            return new CommandArguments(values);
        }

        /// <summary>
        /// Parses <c>name=value</c> items, as given on a command line. The value may be empty and may contain '='.
        /// </summary>
        /// <param name="items">The items.</param>
        /// <param name="arguments">The parsed arguments, or <see cref="Empty"/> on failure.</param>
        /// <param name="invalidItem">The first item without a name, or null on success.</param>
        /// <returns>True on success.</returns>
        public static bool TryParse(IEnumerable<string> items, out CommandArguments arguments, out string? invalidItem)
        {
            var pairs = new List<KeyValuePair<string, string>>();
            foreach (var item in items)
            {
                var separator = item.IndexOf('=');
                if (separator <= 0)
                {
                    arguments = Empty;
                    invalidItem = item;
                    return false;
                }

                pairs.Add(new KeyValuePair<string, string>(item.Substring(0, separator), item.Substring(separator + 1)));
            }

            arguments = From(pairs);
            invalidItem = null;
            return true;
        }

        /// <summary>
        /// Parses <c>name=value</c> pairs separated by ';' in one string, as the Pipeline adapter receives them.
        /// Empty entries are ignored, so null or an empty string gives <see cref="Empty"/>.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="arguments">The parsed arguments, or <see cref="Empty"/> on failure.</param>
        /// <param name="invalidItem">The first item without a name, or null on success.</param>
        /// <returns>True on success.</returns>
        public static bool TryParseInline(string? text, out CommandArguments arguments, out string? invalidItem)
        {
            var items = new List<string>();
            if (text != null)
            {
                foreach (var item in text.Split(';'))
                {
                    var trimmed = item.Trim();
                    if (trimmed.Length > 0)
                    {
                        items.Add(trimmed);
                    }
                }
            }

            return TryParse(items, out arguments, out invalidItem);
        }

        /// <summary>Returns a copy with one argument added or replaced.</summary>
        /// <param name="name">The name.</param>
        /// <param name="value">The value.</param>
        /// <returns>The new arguments.</returns>
        public CommandArguments With(string name, string value)
        {
            var pairs = new List<KeyValuePair<string, string>>(_values) { new KeyValuePair<string, string>(name, value) };
            return From(pairs);
        }

        /// <summary>Gets the raw value of an argument.</summary>
        /// <param name="name">The name.</param>
        /// <param name="value">The value, or null when absent.</param>
        /// <returns>True when the argument is present.</returns>
        public bool TryGet(string name, out string? value)
        {
            if (_values.TryGetValue(name, out var found))
            {
                value = found;
                return true;
            }

            value = null;
            return false;
        }

        private bool IsTrue(string name) =>
            _values.TryGetValue(name, out var value) && string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
    }
}
