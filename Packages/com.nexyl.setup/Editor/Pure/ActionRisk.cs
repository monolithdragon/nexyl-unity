namespace Nexyl.Setup.Editor
{
    /// <summary>Risk of a planned change (DATA_DICTIONARY 4.).</summary>
    public enum ActionRisk
    {
        /// <summary>Something new is added.</summary>
        Low = 0,

        /// <summary>Something existing is changed.</summary>
        Medium = 1,

        /// <summary>Something existing is replaced.</summary>
        High = 2,
    }
}
