using System;
using System.Globalization;

namespace Nexyl.Core.Hashing
{
    /// <summary>
    /// Deterministic 64-bit FNV-1a hash over the UTF-8 bytes of a string. The value never changes between
    /// processes, platforms or Unity versions, so it is safe for persisted data and cache keys
    /// (unlike <see cref="string.GetHashCode()"/>). The algorithm is frozen (D-039).
    /// </summary>
    public static class StableHash
    {
        /// <summary>The FNV-1a 64-bit offset basis; this is the hash of the empty input.</summary>
        public const ulong OffsetBasis = 0xcbf29ce484222325UL;

        private const ulong Prime = 0x100000001b3UL;

        /// <summary>Hashes the UTF-8 encoding of <paramref name="value"/> without allocating.</summary>
        /// <param name="value">The string to hash. Unpaired surrogates are hashed as U+FFFD, like <c>Encoding.UTF8</c>.</param>
        /// <param name="seed">Start value; pass a previous result to hash several strings as one sequence.</param>
        /// <returns>The 64-bit hash.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
        public static ulong Fnv1a64(string value, ulong seed = OffsetBasis)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var hash = seed;
            for (var i = 0; i < value.Length; i++)
            {
                int codePoint = value[i];
                if (codePoint >= 0xD800 && codePoint <= 0xDFFF)
                {
                    if (codePoint <= 0xDBFF && i + 1 < value.Length && value[i + 1] >= 0xDC00 && value[i + 1] <= 0xDFFF)
                    {
                        codePoint = 0x10000 + ((codePoint - 0xD800) << 10) + (value[i + 1] - 0xDC00);
                        i++;
                    }
                    else
                    {
                        codePoint = 0xFFFD;
                    }
                }

                if (codePoint < 0x80)
                {
                    hash = Step(hash, (byte)codePoint);
                }
                else if (codePoint < 0x800)
                {
                    hash = Step(hash, (byte)(0xC0 | (codePoint >> 6)));
                    hash = Step(hash, (byte)(0x80 | (codePoint & 0x3F)));
                }
                else if (codePoint < 0x10000)
                {
                    hash = Step(hash, (byte)(0xE0 | (codePoint >> 12)));
                    hash = Step(hash, (byte)(0x80 | ((codePoint >> 6) & 0x3F)));
                    hash = Step(hash, (byte)(0x80 | (codePoint & 0x3F)));
                }
                else
                {
                    hash = Step(hash, (byte)(0xF0 | (codePoint >> 18)));
                    hash = Step(hash, (byte)(0x80 | ((codePoint >> 12) & 0x3F)));
                    hash = Step(hash, (byte)(0x80 | ((codePoint >> 6) & 0x3F)));
                    hash = Step(hash, (byte)(0x80 | (codePoint & 0x3F)));
                }
            }

            return hash;
        }

        /// <summary>Hashes raw bytes without allocating.</summary>
        /// <param name="bytes">The bytes to hash.</param>
        /// <param name="seed">Start value; pass a previous result to continue a sequence.</param>
        /// <returns>The 64-bit hash.</returns>
        public static ulong Fnv1a64(ReadOnlySpan<byte> bytes, ulong seed = OffsetBasis)
        {
            var hash = seed;
            for (var i = 0; i < bytes.Length; i++)
            {
                hash = Step(hash, bytes[i]);
            }

            return hash;
        }

        /// <summary>Formats a hash in its persisted form: 16 lowercase hexadecimal characters (DATA_DICTIONARY 5.).</summary>
        /// <param name="hash">The hash value.</param>
        /// <returns>For example <c>cbf29ce484222325</c>.</returns>
        public static string ToHex(ulong hash)
        {
            return hash.ToString("x16", CultureInfo.InvariantCulture);
        }

        private static ulong Step(ulong hash, byte value)
        {
            unchecked
            {
                return (hash ^ value) * Prime;
            }
        }
    }
}
