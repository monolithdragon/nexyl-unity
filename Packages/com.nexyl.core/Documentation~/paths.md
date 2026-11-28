# Package paths

`Nexyl.Core.Editor.Paths.NexylPackagePaths` finds the project-relative root folder of a package without any hard-coded path. It works for both install modes:

1. **UPM install** (`Packages/…`): asks the Package Manager (`PackageInfo.FindForPackageName`).
2. **Assets/ install** (for example from a `.unitypackage`): walks up from a marker asset (a GUID fixed in a `.meta` file) to the folder whose `package.json` has the package's name.

```csharp
string coreRoot = NexylPackagePaths.CoreRoot; // "Packages/com.nexyl.core" or for example "Assets/Nexyl/com.nexyl.core"
```

## Manual check: Assets/ install

The Packages/ install is covered by automated tests. Until the Assets/ install is automated (P04), check it by hand before each release:

1. Create an empty Unity project (6000.6 or newer).
2. Copy the `com.nexyl.core` folder, together with all its `.meta` files, to `Assets/Nexyl/com.nexyl.core`.
3. Wait for compilation to finish. The Console must show 0 errors and 0 warnings.
4. Run this in a temporary editor script or in the Immediate window:
   `Debug.Log(Nexyl.Core.Editor.Paths.NexylPackagePaths.CoreRoot);`
5. Expected output: `Assets/Nexyl/com.nexyl.core`.

## Diagnostics

### NXL0301

The root folder of a package was not found. The package is neither registered with the Package Manager, nor could its marker asset and `package.json` be found. Reimport the package so that its files and `.meta` files are complete.

### NXL0302

A path that a Nexyl command wanted to write was rejected: it is empty or absolute, contains `..` or an invalid character, leaves the project folder, or passes through a symbolic link or junction. Use a project-relative path such as `Assets/Settings/file.asset`.
