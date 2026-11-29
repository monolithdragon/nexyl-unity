using System.Linq;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Tests;
using NUnit.Framework;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>
    /// L3: the generated layout (Nexyl.Inspector.Generator inside Unity) and the reflection fallback describe every
    /// test type identically, row by row (P06-T03, D-058 2.). Also proves that the generator ran in Unity.
    /// </summary>
    internal sealed class LayoutEquivalenceTests
    {
        [Test]
        public void GeneratedLayouts_ExistForTheAttributedTestTypes()
        {
            var generated = InspectedTypeCache.GeneratedLayoutClasses();

            Assert.That(generated.ContainsKey(typeof(TreeTestTarget)), Is.True);
            Assert.That(generated.ContainsKey(typeof(NonPartialTestTarget)), Is.True);
            Assert.That(generated.ContainsKey(typeof(AssetTestTarget)), Is.True);
            Assert.That(generated[typeof(TreeTestTarget)].DeclaringType, Is.EqualTo(typeof(TreeTestTarget)), "partial type: nested layout");
            Assert.That(generated[typeof(NonPartialTestTarget)].Namespace, Is.EqualTo("Nexyl.Generated"));
        }

        [Test]
        public void GeneratedAndReflectedRows_AreIdenticalForEveryTestType()
        {
            var compared = 0;
            foreach (var pair in InspectedTypeCache.GeneratedLayoutClasses())
            {
                if (pair.Key.Assembly != typeof(TreeTestTarget).Assembly)
                {
                    continue;
                }

                var generated = GeneratedLayout.TryBind(pair.Value);
                Assert.That(generated, Is.Not.Null, pair.Value.FullName);
                var reflected = ReflectionLayoutReader.ReadRows(pair.Key);

                Assert.That(reflected.Select(Join), Is.EqualTo(generated!.Rows.Select(Join)), pair.Key.FullName);
                compared++;
            }

            Assert.That(compared, Is.GreaterThanOrEqualTo(3));
        }

        private static string Join(string?[] row) => string.Join("|", row.Select(c => c ?? "<null>"));
    }
}
