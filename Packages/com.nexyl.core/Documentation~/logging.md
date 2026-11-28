# Logging

`Nexyl.Core.Logging.NexylLog` writes entries with a level and a category to every registered sink.

| Level | Console | File log (editor) | Memory (editor) |
|---|---|---|---|
| Trace, Debug | never | no (default minimum level is Info) | no (default minimum level is Info) |
| Info | never | yes | yes |
| Warning, Error | yes | yes | yes |

- The Console only receives problems that the user can fix.
- **Categories:** `Nexyl.<Package>[.<Subsystem>]`. A category level also applies to its sub-categories: `NexylLog.SetCategoryLevel("Nexyl.Core", LogLevel.Trace)` also covers `Nexyl.Core.Lifecycle`.
- **Cost:** a disabled level does not format or allocate. Use the formatted overloads (`NexylLog.Info(category, "Loaded {0} items", count)`) instead of string interpolation.
- **Trace and Debug:** these calls are removed from code compiled without `UNITY_EDITOR` or `NEXYL_LOG_VERBOSE`, so they never reach player builds.
- **File log:** `Logs/Nexyl/nexyl-yyyyMMdd.log` (UTC dates), UTF-8 with LF line endings. A file is rotated at 5 MB, and at most 5 files are kept. Line format: `timestamp | level | category | runId | message`.
- **Sinks:** implement `ILogSink` and register it with a stable id: `NexylLog.AddSink("mygame.sink", sink)`. Sinks live as long as the loaded code and survive Play mode changes. Level settings are reset on every Play mode entry.

## Diagnostics

### NXL0201

A log sink threw an exception while it wrote an entry. The other sinks receive this report and keep working. Fix or remove the sink named in the message.
