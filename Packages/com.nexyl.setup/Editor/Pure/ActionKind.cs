namespace Nexyl.Setup.Editor
{
    /// <summary>Kind of a planned change (DATA_DICTIONARY 3.5, 4.).</summary>
    public enum ActionKind
    {
        /// <summary>Create a folder.</summary>
        CreateFolder = 0,

        /// <summary>Create a file that does not exist.</summary>
        CreateFile = 1,

        /// <summary>Replace the content of an existing file.</summary>
        ModifyFile = 2,

        /// <summary>Change a project setting.</summary>
        ModifySetting = 3,

        /// <summary>Create an assembly definition file.</summary>
        CreateAssembly = 4,
    }
}
