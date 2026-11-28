# Nexyl Serialization

Foundation of the Nexyl serializer.

**Version 0.1.0 contains only the source generator toolchain:** a hello-world Roslyn source generator (`Runtime/Analyzers/Nexyl.Serialization.Generator.dll`). It runs only for assemblies that reference `Nexyl.Serialization`, and in each of them it generates `Nexyl.Serialization.Generated.NexylGeneratedInfo`. The serializer itself comes in a later version.

Requirements: Unity 6.3 LTS (6000.3) or newer, and `com.nexyl.core`. No third-party dependencies.
