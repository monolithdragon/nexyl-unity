namespace Nexyl.Inspector.Editor.Diagnostics
{
    /// <summary>Diagnostic codes of com.nexyl.inspector (range NXL2000-2999, DATA_DICTIONARY.md).</summary>
    internal static class InspectorDiagnosticCodes
    {
        /// <summary>A drawer threw; the member falls back to Unity's PropertyField (Error).</summary>
        public const string DrawerFailed = "NXL2001";

        /// <summary>A condition member does not exist or is not a bool field, property or parameterless method (Warning).</summary>
        public const string ConditionNotFound = "NXL2002";

        /// <summary>An expression ("@...") was used; expressions come with P07 (Warning).</summary>
        public const string ExpressionNotSupported = "NXL2003";

        /// <summary>Two attributes declare the same group path with different group kinds; the first wins (Warning).</summary>
        public const string GroupKindConflict = "NXL2004";

        /// <summary>A Nexyl attribute is on a field that Unity does not serialize; it is ignored (Warning).</summary>
        public const string MemberNotSerialized = "NXL2005";

        /// <summary>A method called by Button or OnValueChanged threw (Error).</summary>
        public const string MethodCallFailed = "NXL2006";

        /// <summary>A method named by Button or OnValueChanged does not exist or has parameters (Warning).</summary>
        public const string MethodNotFound = "NXL2007";
    }
}
