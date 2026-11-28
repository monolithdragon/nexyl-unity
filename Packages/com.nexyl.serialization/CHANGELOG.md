# Changelog

All notable changes to this package are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.2.0] - 2026-11-28

### Changed
- **Minimum Unity version is 6000.6** (`"unity": "6000.6"`, was 6000.3).

## [0.1.0] - 2026-11-28

### Added
- Package skeleton with the `Nexyl.Serialization` runtime assembly.
- Source generator toolchain: `Nexyl.Serialization.Generator` (netstandard2.0, Roslyn 4.3, incremental). It generates `NexylGeneratedInfo` only into assemblies that reference `Nexyl.Serialization`, and it generates no module initializer.
