using System.Reflection;
using NUnit.Framework;

namespace Nexyl.Inspector.Tests
{
    /// <summary>P06-T02: the attributes compile in the runtime assembly and are present in the editor (D-013).</summary>
    internal sealed class InspectorAttributesSmokeTests
    {
        [Test]
        public void ConditionalAttributes_AreVisibleInTheEditor()
        {
            var field = typeof(SmokeTarget).GetField(nameof(SmokeTarget.value), BindingFlags.Instance | BindingFlags.Public);

            Assert.That(field, Is.Not.Null);
            Assert.That(field!.IsDefined(typeof(ReadOnlyAttribute), true), Is.True);
            Assert.That(field.GetCustomAttribute<ShowIfAttribute>()!.Condition, Is.EqualTo("flag"));
        }

        private sealed class SmokeTarget
        {
            public bool flag;

            [ReadOnly, ShowIf("flag")] public int value;
        }
    }
}
