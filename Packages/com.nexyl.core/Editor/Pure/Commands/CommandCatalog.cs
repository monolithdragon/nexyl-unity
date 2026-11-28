using System;
using System.Collections.Generic;
using Nexyl.Core.Diagnostics;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// An immutable set of commands, keyed by identifier. Invalid and duplicate identifiers are rejected with an
    /// NXL0404 diagnostic instead of an exception, so one broken command does not hide the others.
    /// </summary>
    public sealed class CommandCatalog
    {
        private readonly Dictionary<string, INexylCommand> _byId;
        private readonly INexylCommand[] _ordered;

        /// <summary>Builds a catalog.</summary>
        /// <param name="commands">The candidate commands.</param>
        public CommandCatalog(IEnumerable<INexylCommand> commands)
        {
            _byId = new Dictionary<string, INexylCommand>(StringComparer.Ordinal);
            var rejected = new List<Diagnostic>();
            var duplicates = new HashSet<string>(StringComparer.Ordinal);
            foreach (var command in commands)
            {
                var id = command.Id;
                var typeName = command.GetType().FullName ?? command.GetType().Name;
                if (!CommandIds.IsValid(id))
                {
                    rejected.Add(CommandRunner.InvalidDefinition(id, typeName));
                }
                else if (_byId.TryGetValue(id, out var existing))
                {
                    rejected.Add(CommandRunner.InvalidDefinition(id, typeName));
                    if (duplicates.Add(id))
                    {
                        rejected.Add(CommandRunner.InvalidDefinition(id, existing.GetType().FullName ?? existing.GetType().Name));
                    }
                }
                else
                {
                    _byId.Add(id, command);
                }
            }

            // A duplicated identifier is ambiguous, so no command keeps it.
            foreach (var id in duplicates)
            {
                _byId.Remove(id);
            }

            _ordered = new INexylCommand[_byId.Count];
            _byId.Values.CopyTo(_ordered, 0);
            Array.Sort(_ordered, (a, b) => string.CompareOrdinal(a.Id, b.Id));
            Rejected = rejected;
        }

        /// <summary>The accepted commands in ordinal identifier order.</summary>
        public IReadOnlyList<INexylCommand> Commands => _ordered;

        /// <summary>Diagnostics for rejected commands (NXL0404).</summary>
        public IReadOnlyList<Diagnostic> Rejected { get; }

        /// <summary>Finds a command.</summary>
        /// <param name="id">The identifier.</param>
        /// <param name="command">The command, or null.</param>
        /// <returns>True when found.</returns>
        public bool TryGet(string id, out INexylCommand? command)
        {
            if (_byId.TryGetValue(id, out var found))
            {
                command = found;
                return true;
            }

            command = null;
            return false;
        }

        /// <summary>Runs a command by identifier; an unknown identifier gives a failed NXL0401 result.</summary>
        /// <param name="id">The identifier.</param>
        /// <param name="arguments">The arguments, or null.</param>
        /// <returns>The result.</returns>
        public CommandResult Run(string id, CommandArguments? arguments = null) =>
            TryGet(id, out var command) && command != null
                ? CommandRunner.Run(command, arguments)
                : CommandRunner.NotFound(id);
    }
}
