# Diagnostics

Nexyl reports expected problems as `Nexyl.Core.Diagnostics.Diagnostic` objects rather than exceptions. Each diagnostic has:

- a code (`NXL` and four digits)
- a severity (`Info`, `Warning` or `Error`)
- a one-sentence message that also names the fix
- a documentation anchor
- an optional location: asset path or GUID, object path, property path, or source file and line

Format: `NXL0101 Error: Message. [Assets/a.prefab | Root/Child | m_Field | File.cs:12] (help: lifecycle#nxl0101)`

## Code ranges

| Range | Package |
|---|---|
| NXL0001–0999 | core |
| NXL1000–1999 | serialization |
| NXL2000–2999 | inspector |
| NXL3000–3999 | hierarchy |
| NXL4000–4999 | setup |
| NXL5000–5999 | workflow |
| NXL6000–6999 | reload-doctor |
| NXL7000–7999 | graph |
| NXL8000–8999 | validator |
| NXL9000–9999 | reserved |

## Core codes

| Code | Meaning | Page |
|---|---|---|
| NXL0101 | A reset callback threw an exception | [lifecycle](lifecycle.md#nxl0101) |
| NXL0102 | A code-unloading callback threw an exception | [lifecycle](lifecycle.md#nxl0102) |
| NXL0201 | A log sink threw an exception | [logging](logging.md#nxl0201) |
| NXL0301 | A package root folder was not found | [paths](paths.md#nxl0301) |
