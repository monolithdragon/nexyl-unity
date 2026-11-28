# Nexyl Serialization

Version 0.1.0 contains only the source generator toolchain. The serializer itself is planned for a later phase.

## Source generator

- **Location:** `Runtime/Analyzers/Nexyl.Serialization.Generator.dll`. The DLL has the `RoslynAnalyzer` label and is disabled for every platform. It sits inside the folder of `Nexyl.Serialization.asmdef`, so Unity runs it only for `Nexyl.Serialization` and for the assemblies that reference it.
- **Additional guard:** the generator itself checks that the assembly references `Nexyl.Serialization`. Because of this, it does not leak into other assemblies even after an install under `Assets/`.
- **Output:** `internal static class Nexyl.Serialization.Generated.NexylGeneratedInfo`, with `AssemblyName`, `GeneratorVersion` and `Hello()`. There is no module initializer: Unity 6.3 does not support module initializers.
- **Building:** run `tools/build-generators.ps1` in the repository. Never edit the DLL by hand.
