using System;
using NUnit.Framework;

namespace Nexyl.Pure.Tests
{
    internal static class Allocations
    {
        /// <summary>
        /// Asserts that <paramref name="call"/> allocates nothing per call. A few bytes of one-off JIT or tiering
        /// noise can appear, but any per-call allocation would cost at least one object per iteration.
        /// </summary>
        public static void AssertNonePerCall(Action call, int iterations = 10000)
        {
            for (var i = 0; i < 1000; i++)
            {
                call();
            }

            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < iterations; i++)
            {
                call();
            }

            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(allocated, Is.LessThan(iterations), $"{allocated} bytes over {iterations} calls.");
        }
    }
}
