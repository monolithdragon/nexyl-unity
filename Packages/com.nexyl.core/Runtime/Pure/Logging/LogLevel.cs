namespace Nexyl.Core.Logging
{
    /// <summary>Log levels, from the most verbose to the most severe (DATA_DICTIONARY 4.).</summary>
    public enum LogLevel
    {
        /// <summary>Very detailed tracing. Compiled out of player builds.</summary>
        Trace = 0,

        /// <summary>Debugging information. Compiled out of player builds.</summary>
        Debug = 1,

        /// <summary>Normal operation. Written to the file log, never to the Console.</summary>
        Info = 2,

        /// <summary>A problem the user can fix; the operation continued.</summary>
        Warning = 3,

        /// <summary>A failure the user can fix.</summary>
        Error = 4,
    }
}
