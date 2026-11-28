# Nexyl Setup

Nexyl Setup brings a project to a **profile**: folders, assembly definitions, project files and a small set of project settings. It never writes without showing the plan first.

## Requirements

- Unity 6.6 (6000.6) or newer, `com.nexyl.core`.
- Editor only. No third-party dependencies, no network access, no package changes (D-029).

## Quick start

1. **Tools > Nexyl > Setup > Apply Default Profile...** plans the built-in default profile and shows the changes.
2. Select **Apply** to write them, or **Cancel** to leave the project as it is.
3. Run it again: the plan is empty when the project already matches.

To keep your own profile in the project, create one with **Assets > Create > Nexyl > Setup Profile** (it starts as a copy of the default), edit it in the Inspector, then right-click it and select **Assets > Nexyl > Apply Setup Profile...**.

## How a run works

1. The profile is loaded and checked (schema version, paths, settings).
2. The project is compared with the profile. The result is a **plan**: a list of actions with their risk (`Low`: new, `Medium`: changed setting, `High`: replaced file).
3. Without confirmation nothing is written (dry-run).
4. After confirmation every action is applied in order. A replaced file is first copied to `Library/Nexyl/Setup/Backups/<runId>/`. Files are written atomically.
5. If an action fails, the completed actions are undone in reverse order, and the run reports NXL4005.

## Profile contents

| Entry | Meaning |
|---|---|
| Folders | Project-relative folders. Missing parents are created too. |
| Files | Target path, content and mode. `CreateIfMissing` keeps an existing file (NXL4008, Info); `Overwrite` replaces it when the content differs. Line endings are LF; a CRLF-only difference is not a change. Use files for `.gitignore`, `.gitattributes`, `.editorconfig` and script templates (`Assets/ScriptTemplates/`). |
| Assemblies | Name, root namespace, folder, references, editor-only flag. Creates `<folder>/<name>.asmdef` and an `AssemblyInfo.cs` anchor, so Unity compiles the assembly. |
| Settings | Supported keys only (below). |
| Packages | Not added by this build (FR-SET-04, D-029); a listed package produces NXL4007. |

Paths must be project-relative: absolute paths, `..`, links and paths outside the project are rejected (NXL0302). Text may contain the tokens `{{PROJECT_NAME}}` (the project folder name) and `{{PROJECT_NAMESPACE}}` (the folder name as a C# identifier, for example `my-game` becomes `MyGame`).

## Supported settings

| Key | Values | Unity setting |
|---|---|---|
| `editor.enter_play_mode_options_enabled` | `true`, `false` | Enter Play Mode Options |
| `editor.disable_domain_reload` | `true`, `false` | Enter Play Mode Options > Reload Domain (off when `true`) |
| `editor.disable_scene_reload` | `true`, `false` | Enter Play Mode Options > Reload Scene (off when `true`) |
| `editor.serialization_mode` | `ForceText`, `ForceBinary`, `Mixed` | Asset Serialization Mode |
| `editor.line_endings_for_new_scripts` | `OSNative`, `Unix`, `Windows` | Line Endings For New Scripts |
| `player.company_name` | text | Company Name |
| `player.product_name` | text | Product Name |
| `player.standalone_scripting_backend` | `Mono2x`, `IL2CPP` | Scripting Backend (Standalone) |

## Commands

| Command | Kind | Arguments |
|---|---|---|
| `nexyl.setup.plan` | ReadOnly | `profile` = asset path of a `SetupProfile`, or `builtin:default` (default) |
| `nexyl.setup.apply` | Destructive | `profile` as above; `confirm=true` to write |

From the command line (see the Nexyl Core command documentation):

```
Unity -batchmode -projectPath <project> -executeMethod Nexyl.Core.Editor.Commands.CommandLineEntry.Run -nexylCommand nexyl.setup.apply -nexylArg profile=builtin:default -nexylArg confirm=true
```

The result (`nexyl.command-result/1`) contains the plan (`nexyl.setup-plan/1`) or the apply report (`nexyl.setup-apply/1`).

## Diagnostics

### NXL4001
No setup profile was found at the given path. Pass the asset path of a `SetupProfile`, or `builtin:default`.

### NXL4002
The profile names a setting that is not supported. Use a key from the supported settings table.

### NXL4003
A setting value is not valid. Use a value from the supported settings table.

### NXL4004
The profile was written by a newer version of Nexyl Setup. Update the package, or recreate the profile.

### NXL4005
Applying the plan failed, and the completed changes were rolled back. The message names the failing target and the cause. Replaced files are also in `Library/Nexyl/Setup/Backups/<runId>/`.

### NXL4006
Two profile entries write the same target. Keep one entry for each target.

### NXL4007
The profile lists packages. This build does not add packages; add them with the Package Manager.

### NXL4008
A file exists with different content and its entry uses `CreateIfMissing`, so it is kept. Set the entry to `Overwrite` to replace it (a backup is made).
