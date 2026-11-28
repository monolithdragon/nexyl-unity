# Commands

The command layer (`Nexyl.Core.Editor.Commands`, editor only) runs the same command object from a menu, from code and tests, from the Unity command line and, when the package is installed, from the Unity Pipeline. Every run returns one JSON envelope, so people and AI agents read the same result.

## Write a command

```csharp
using Nexyl.Core.Editor.Commands;

internal sealed class CleanCacheCommand : INexylCommand
{
    public string Id => "game.tools.clean_cache";           // <namespace>.<group>.<verb>, snake_case
    public CommandKind Kind => CommandKind.Destructive;      // ReadOnly or Destructive
    public string Description => "Deletes the generated cache folder.";

    public IJsonWritable? Execute(CommandContext context)
    {
        var folder = context.GetString("folder", "Library/GameCache");
        if (context.IsDryRun)
        {
            return null;                                     // plan only: change nothing
        }

        // ... delete the folder, report expected problems with context.Report(...)
        return null;
    }
}
```

- A command needs a public parameterless constructor. The editor finds it with `TypeCache`; no registration is needed.
- **Destructive commands only plan by default.** They run for real only with `confirm=true`. `dry_run=true` always forces a plan.
- Report expected problems as diagnostics (`context.Report`). An error diagnostic makes the run fail. An exception is caught, logged and reported as NXL0403.
- Data that implements `IPlanSummary` is shown in the confirmation dialog of `NexylCommands.RunInteractive`.

## Run a command

| From | How |
|---|---|
| Code and tests | `NexylCommands.Run("game.tools.clean_cache", arguments)` |
| A menu item | `NexylCommands.RunInteractive(id)`: dry-run, confirmation dialog, then the confirmed run |
| The command line | `Unity -batchmode -projectPath <p> -executeMethod Nexyl.Core.Editor.Commands.CommandLineEntry.Run -nexylCommand <id> [-nexylArg name=value]... [-nexylResult <project-relative path>]` |

The command line writes the result to `Logs/Nexyl/Commands/last-result.json` inside the project (or to `-nexylResult`, which must be project-relative) and exits with 0 for `Succeeded` or `PlannedOnly`, otherwise 1. `nexyl.core.list_commands` lists every command. The menu item **Tools > Nexyl > Commands > Copy Command List as JSON** copies the list to the clipboard.

## Unity Pipeline (optional)

When `com.unity.pipeline` 1.0.0 or newer is installed, the `Nexyl.Core.Editor.Pipeline` assembly compiles and adds two Pipeline commands. Without the package the assembly is skipped; nothing else changes and there is no package dependency.

| Pipeline command | What it does |
|---|---|
| `unity command nexyl list` | Returns the `nexyl.core.list_commands` result |
| `unity command nexyl run --id <id> --args "name=value;name=value"` | Runs a Nexyl command. A destructive command still only plans unless `args` contains `confirm=true` |

The reply's `result` is the Nexyl result envelope as JSON text. The Pipeline server listens on localhost only; starting it is your choice and is not network traffic of Nexyl.

## Result envelope

```json
{"schema":"nexyl.command-result/1","command":"game.tools.clean_cache","runId":"…","status":"PlannedOnly",
 "dryRun":true,"startedUtc":"2026-11-28T12:00:00.000Z","durationMs":3,"data":null,"diagnostics":[]}
```

`status` is `Succeeded`, `Failed`, `PlannedOnly` or `Cancelled`. `data` is the command's own JSON value; it starts with its own `schema` property.

## Diagnostics

### NXL0401

No command has the requested identifier. Check the spelling, or run `nexyl.core.list_commands`.

### NXL0402

A command argument is missing or has an invalid value, or the command line is not valid. Pass every argument as `name=value`; booleans are `true` or `false`.

### NXL0403

A command threw an exception. The exception is in the Nexyl log (`Logs/Nexyl/`). Fix the command so that it reports a diagnostic instead of throwing.

### NXL0404

A command type has an invalid or a duplicate identifier, so it is not available. Give every command a unique `<namespace>.<group>.<verb>` identifier in snake_case.
