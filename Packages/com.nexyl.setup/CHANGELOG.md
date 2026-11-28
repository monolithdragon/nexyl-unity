# Changelog

All notable changes to this package are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2026-11-28

### Added
- `SetupProfile` asset (**Assets > Create > Nexyl > Setup Profile**): versioned profile with folders, files (create if missing or overwrite), assembly definitions, supported settings and a package list. A new asset starts as a copy of the built-in default profile.
- Built-in profile `builtin:default`: `Assets/_Project` folders, a runtime and an editor assembly definition, `.gitignore`, `.gitattributes`, `.editorconfig`, Enter Play Mode Options without domain reload, text serialization, Unix line endings.
- `SetupPlanner` (dry-run plan and diff, tokens `{{PROJECT_NAME}}` and `{{PROJECT_NAMESPACE}}`) and `SetupApplier` (atomic writes, backup to `Library/Nexyl/Setup/Backups/<runId>/`, rollback on failure). A second plan after an apply is empty.
- Commands `nexyl.setup.plan` (read-only) and `nexyl.setup.apply` (destructive: plans unless `confirm=true`), menu items **Tools > Nexyl > Setup > Apply Default Profile...** and **Assets > Nexyl > Apply Setup Profile...**.
- Diagnostics NXL4001-NXL4008.
