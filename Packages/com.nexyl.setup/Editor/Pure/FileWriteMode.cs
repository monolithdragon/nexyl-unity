namespace Nexyl.Setup.Editor
{
    /// <summary>What the setup does when a target file already exists.</summary>
    public enum FileWriteMode
    {
        /// <summary>Create the file only when it is missing; an existing file is kept as it is.</summary>
        CreateIfMissing = 0,

        /// <summary>Replace the file when its content differs (backed up first).</summary>
        Overwrite = 1,
    }
}
