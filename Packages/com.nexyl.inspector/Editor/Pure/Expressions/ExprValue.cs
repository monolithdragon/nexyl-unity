namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>
    /// A value inside an inspector expression (D-062). A struct without object references other than strings, so reading
    /// and comparing values never boxes (NFR-04). An object reference is reduced to whether it is non-null.
    /// </summary>
    internal readonly struct ExprValue
    {
        private readonly double _number;
        private readonly long _enum;
        private readonly bool _bool;

        private ExprValue(ExprValueKind kind, bool b, double number, long enumValue, string? text)
        {
            Kind = kind;
            _bool = b;
            _number = number;
            _enum = enumValue;
            String = text;
        }

        public ExprValueKind Kind { get; }

        /// <summary>The bool value; for <see cref="ExprValueKind.Object"/>, true when the reference is non-null.</summary>
        public bool Bool => _bool;

        public double Number => _number;

        /// <summary>The underlying value of an enum, as a 64-bit integer.</summary>
        public long Enum => _enum;

        public string? String { get; }

        public bool IsMissing => Kind == ExprValueKind.Missing;

        public static ExprValue Missing => default;

        public static ExprValue Null => new ExprValue(ExprValueKind.Null, false, 0, 0, null);

        public static ExprValue FromBool(bool value) => new ExprValue(ExprValueKind.Bool, value, 0, 0, null);

        public static ExprValue FromNumber(double value) => new ExprValue(ExprValueKind.Number, false, value, 0, null);

        public static ExprValue FromEnum(long value) => new ExprValue(ExprValueKind.Enum, false, 0, value, null);

        public static ExprValue FromString(string? value) => new ExprValue(ExprValueKind.String, false, 0, 0, value);

        /// <summary>An object reference, reduced to its null state (Unity's overloaded null check is the caller's job).</summary>
        public static ExprValue FromObject(bool isNonNull) => new ExprValue(ExprValueKind.Object, isNonNull, 0, 0, null);
    }
}
