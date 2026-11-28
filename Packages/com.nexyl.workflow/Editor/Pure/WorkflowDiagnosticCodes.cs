namespace Nexyl.Workflow.Editor
{
    /// <summary>Diagnostic codes of the workflow package (range NXL5001-5999, DATA_DICTIONARY 2.).</summary>
    public static class WorkflowDiagnosticCodes
    {
        /// <summary>The namespace or class name of the generated constants is not a valid C# name.</summary>
        public const string InvalidIdentifier = "NXL5001";

        /// <summary>The requested scene does not exist.</summary>
        public const string SceneNotFound = "NXL5002";

        /// <summary>A scene has unsaved changes, so another scene is not opened.</summary>
        public const string UnsavedScenes = "NXL5003";

        /// <summary>The project has no enabled build scene to use as the bootstrap scene.</summary>
        public const string NoBootstrapScene = "NXL5004";
    }
}
