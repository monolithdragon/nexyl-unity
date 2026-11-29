using System;

namespace Spike.Inspector
{
    /// <summary>Marks a generated layout class for a target type (probe 3/4). Not conditional: the editor finds it with TypeCache.</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class SpikeGeneratedLayoutAttribute : Attribute
    {
        public SpikeGeneratedLayoutAttribute(Type target, bool hasAccessors)
        {
            Target = target;
            HasAccessors = hasAccessors;
        }

        public Type Target { get; }

        public bool HasAccessors { get; }
    }
}
