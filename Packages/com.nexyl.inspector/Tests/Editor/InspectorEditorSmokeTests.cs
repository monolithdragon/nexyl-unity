using NUnit.Framework;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>P06-T02: the editor assembly compiles and references the runtime hook.</summary>
    internal sealed class InspectorEditorSmokeTests
    {
        [Test]
        public void EditorHook_LivesInTheRuntimeAssembly()
        {
            Assert.That(typeof(NexylEditorHook).Assembly.GetName().Name, Is.EqualTo("Nexyl.Inspector"));
        }
    }
}
