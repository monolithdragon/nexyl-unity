using System;
using System.Text;
using Nexyl.Core.Hashing;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Hashing
{
    internal sealed class StableHashTests
    {
        // Golden values computed independently (Python, FNV-1a 64 over UTF-8). They must never change (D-039):
        // persisted data and cache keys depend on them.
        [TestCase("", "cbf29ce484222325")]
        [TestCase("a", "af63dc4c8601ec8c")]
        [TestCase("foobar", "85944171f73967e8")]
        [TestCase("Nexyl", "58a0f28492829899")]
        [TestCase("com.nexyl.core", "ecbe141d573e9c2b")]
        [TestCase("árvíztűrő tükörfúrógép", "b0fc3178771348e4")]
        [TestCase("\U0001F600", "feff073875020288")]
        public void Fnv1a64_KnownInput_ReturnsGoldenValue(string input, string expectedHex)
        {
            Assert.That(StableHash.ToHex(StableHash.Fnv1a64(input)), Is.EqualTo(expectedHex));
        }

        [Test]
        public void Fnv1a64_UnpairedSurrogates_HashAsReplacementCharacter()
        {
            // Not in [TestCase]: attribute strings are stored as UTF-8 metadata, which cannot hold lone surrogates.
            Assert.That(StableHash.ToHex(StableHash.Fnv1a64("\ud800x")), Is.EqualTo("af46b2e0782edaf6"));
            Assert.That(StableHash.ToHex(StableHash.Fnv1a64("\udc00")), Is.EqualTo("6f6d661b9658624a"));
        }

        [Test]
        public void Fnv1a64_EmptyString_ReturnsOffsetBasis()
        {
            Assert.That(StableHash.Fnv1a64(string.Empty), Is.EqualTo(StableHash.OffsetBasis));
        }

        [Test]
        public void Fnv1a64_String_MatchesHashOfUtf8Bytes()
        {
            var random = new Random(12345);
            for (var n = 0; n < 500; n++)
            {
                var chars = new char[random.Next(0, 40)];
                for (var i = 0; i < chars.Length; i++)
                {
                    // Includes ASCII, two- and three-byte ranges and (lone or paired) surrogates.
                    chars[i] = (char)random.Next(0, 0x10000);
                }

                var text = new string(chars);
                var expected = StableHash.Fnv1a64(Encoding.UTF8.GetBytes(text));
                Assert.That(StableHash.Fnv1a64(text), Is.EqualTo(expected), "Input #" + n);
            }
        }

        [Test]
        public void Fnv1a64_WithSeed_EqualsHashOfConcatenation()
        {
            var chained = StableHash.Fnv1a64("bar", StableHash.Fnv1a64("foo"));
            Assert.That(chained, Is.EqualTo(StableHash.Fnv1a64("foobar")));
        }

        [Test]
        public void Fnv1a64_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => StableHash.Fnv1a64((string)null!));
        }

        [Test]
        public void Fnv1a64_String_DoesNotAllocate()
        {
            const string input = "Nexyl.Core.Lifecycle árvíztűrő \U0001F600";
            ulong sink = 0;
            Allocations.AssertNonePerCall(() => sink ^= StableHash.Fnv1a64(input));
            Assert.That(sink, Is.Not.EqualTo(1UL));
        }

        [Test]
        public void ToHex_Always_Returns16LowercaseCharacters()
        {
            Assert.That(StableHash.ToHex(0), Is.EqualTo("0000000000000000"));
            Assert.That(StableHash.ToHex(ulong.MaxValue), Is.EqualTo("ffffffffffffffff"));
        }
    }
}
