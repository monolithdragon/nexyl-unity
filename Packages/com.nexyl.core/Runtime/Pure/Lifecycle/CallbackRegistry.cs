using System;
using System.Collections.Generic;
using System.Globalization;
using Nexyl.Core.Diagnostics;

namespace Nexyl.Core.Lifecycle
{
    /// <summary>
    /// Ordered owner-to-callback registry. Registering an owner again replaces its callback and keeps its
    /// position, so registration hooks can safely run on every play mode entry. Callbacks run in isolation:
    /// a throwing callback becomes a <see cref="Diagnostic"/> and the others still run.
    /// </summary>
    internal sealed class CallbackRegistry
    {
        private readonly object _gate = new object();
        private readonly List<Entry> _entries = new List<Entry>();
        private readonly string _failureCode;
        private readonly string _kind;
        private readonly string _helpAnchor;

        public CallbackRegistry(string kind, string failureCode, string helpAnchor)
        {
            _kind = kind;
            _failureCode = failureCode;
            _helpAnchor = helpAnchor;
        }

        public int Count
        {
            get
            {
                lock (_gate)
                {
                    return _entries.Count;
                }
            }
        }

        /// <returns>True if the owner is new, false if its callback was replaced.</returns>
        public bool Register(string owner, Action callback)
        {
            if (string.IsNullOrEmpty(owner))
            {
                throw new ArgumentException("Owner must not be empty.", nameof(owner));
            }

            if (callback == null)
            {
                throw new ArgumentNullException(nameof(callback));
            }

            lock (_gate)
            {
                var index = IndexOf(owner);
                if (index >= 0)
                {
                    _entries[index] = new Entry(owner, callback);
                    return false;
                }

                _entries.Add(new Entry(owner, callback));
                return true;
            }
        }

        public bool Unregister(string owner)
        {
            lock (_gate)
            {
                var index = IndexOf(owner);
                if (index < 0)
                {
                    return false;
                }

                _entries.RemoveAt(index);
                return true;
            }
        }

        public bool Contains(string owner)
        {
            lock (_gate)
            {
                return IndexOf(owner) >= 0;
            }
        }

        /// <summary>Invokes every callback outside the lock (callbacks may register or unregister).</summary>
        /// <param name="reverse">Invoke in reverse registration order.</param>
        /// <param name="failures">Receives one diagnostic per throwing callback; may be null.</param>
        /// <param name="exceptions">Receives the exceptions, in the same order as <paramref name="failures"/>; may be null.</param>
        /// <returns>Number of callbacks invoked.</returns>
        public int InvokeAll(bool reverse, List<Diagnostic>? failures, List<Exception>? exceptions)
        {
            Entry[] snapshot;
            lock (_gate)
            {
                snapshot = _entries.ToArray();
            }

            for (var n = 0; n < snapshot.Length; n++)
            {
                var entry = snapshot[reverse ? snapshot.Length - 1 - n : n];
                try
                {
                    entry.Callback();
                }
                catch (Exception ex)
                {
                    var message = string.Format(CultureInfo.InvariantCulture,
                        "{0} callback '{1}' threw {2}: {3} Fix the callback so that it does not throw.",
                        _kind, entry.Owner, ex.GetType().Name, ex.Message);
                    failures?.Add(new Diagnostic(_failureCode, Severity.Error, message, _helpAnchor));
                    exceptions?.Add(ex);
                }
            }

            return snapshot.Length;
        }

        private int IndexOf(string owner)
        {
            for (var i = 0; i < _entries.Count; i++)
            {
                if (string.Equals(_entries[i].Owner, owner, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        private readonly struct Entry
        {
            public Entry(string owner, Action callback)
            {
                Owner = owner;
                Callback = callback;
            }

            public string Owner { get; }

            public Action Callback { get; }
        }
    }
}
