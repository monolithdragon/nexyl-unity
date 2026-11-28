namespace Nexyl.Setup.Editor
{
    /// <summary>Diagnostic codes of the setup package (range NXL4001-4999, DATA_DICTIONARY 2.).</summary>
    public static class SetupDiagnosticCodes
    {
        /// <summary>The profile was not found or could not be loaded.</summary>
        public const string ProfileNotFound = "NXL4001";

        /// <summary>The profile names a setting that Nexyl Setup does not support.</summary>
        public const string UnsupportedSetting = "NXL4002";

        /// <summary>A setting value is not valid for its setting.</summary>
        public const string InvalidSettingValue = "NXL4003";

        /// <summary>The profile was written by a newer version of Nexyl Setup.</summary>
        public const string UnsupportedSchemaVersion = "NXL4004";

        /// <summary>Applying the plan failed; the changes made so far were rolled back.</summary>
        public const string ApplyFailed = "NXL4005";

        /// <summary>Two profile entries write the same target.</summary>
        public const string DuplicateTarget = "NXL4006";

        /// <summary>The profile lists packages, which this build does not add (FR-SET-04, D-029).</summary>
        public const string PackagesNotSupported = "NXL4007";

        /// <summary>A file exists with different content and the profile keeps existing files.</summary>
        public const string ExistingFileKept = "NXL4008";
    }
}
