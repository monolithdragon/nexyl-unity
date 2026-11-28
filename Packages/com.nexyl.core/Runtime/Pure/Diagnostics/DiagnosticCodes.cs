namespace Nexyl.Core.Diagnostics
{
    /// <summary>Validation and code ranges of <c>NXL####</c> diagnostic codes (DATA_DICTIONARY 2.).</summary>
    public static class DiagnosticCodes
    {
        /// <summary>Code prefix shared by all Nexyl diagnostics.</summary>
        public const string Prefix = "NXL";

        /// <summary>A reset callback registered with the lifecycle service threw an exception.</summary>
        public const string ResetCallbackFailed = "NXL0101";

        /// <summary>A code-unloading callback registered with the lifecycle service threw an exception.</summary>
        public const string CodeUnloadingCallbackFailed = "NXL0102";

        /// <summary>A log sink threw an exception while writing an entry.</summary>
        public const string LogSinkFailed = "NXL0201";

        /// <summary>The root folder of a package could not be resolved.</summary>
        public const string PackageRootNotFound = "NXL0301";

        /// <summary>A path given to a Nexyl write is not a safe project-relative path (D-019).</summary>
        public const string PathOutsideProject = "NXL0302";

        /// <summary>No command with the requested identifier exists.</summary>
        public const string CommandNotFound = "NXL0401";

        /// <summary>A command argument is missing or has an invalid value.</summary>
        public const string InvalidCommandArgument = "NXL0402";

        /// <summary>A command threw an exception instead of reporting a diagnostic.</summary>
        public const string CommandThrew = "NXL0403";

        /// <summary>A command type has an invalid or duplicate identifier.</summary>
        public const string InvalidCommandDefinition = "NXL0404";

        /// <summary>Returns true if <paramref name="code"/> is <c>NXL</c> followed by exactly four digits, 0001-9999.</summary>
        /// <param name="code">The code to check.</param>
        /// <returns>True for a valid code.</returns>
        public static bool IsValid(string? code)
        {
            if (code == null || code.Length != 7 || string.CompareOrdinal(code, 0, Prefix, 0, 3) != 0)
            {
                return false;
            }

            for (var i = 3; i < 7; i++)
            {
                if (code[i] < '0' || code[i] > '9')
                {
                    return false;
                }
            }

            return Number(code) > 0;
        }

        /// <summary>Returns the package that owns a valid code, for example <c>core</c> for NXL0001-0999.</summary>
        /// <param name="code">The code.</param>
        /// <returns>The owner name, <c>reserved</c> for NXL9000-9999, or null for an invalid code.</returns>
        public static string? OwnerOf(string? code)
        {
            if (code == null || !IsValid(code))
            {
                return null;
            }

            switch (Number(code) / 1000)
            {
                case 0: return "core";
                case 1: return "serialization";
                case 2: return "inspector";
                case 3: return "hierarchy";
                case 4: return "setup";
                case 5: return "workflow";
                case 6: return "reload-doctor";
                case 7: return "graph";
                case 8: return "validator";
                default: return "reserved";
            }
        }

        private static int Number(string code)
        {
            return ((code[3] - '0') * 1000) + ((code[4] - '0') * 100) + ((code[5] - '0') * 10) + (code[6] - '0');
        }
    }
}
