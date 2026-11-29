using System;

namespace Nexyl.Inspector.Tests
{
    /// <summary>A plain serializable class, reached by expression field paths ("@stats.armor >= 5", P07-T02).</summary>
    [Serializable]
    public sealed class ExpressionStats
    {
        public int armor;
    }
}
