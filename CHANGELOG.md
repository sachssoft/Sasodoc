# Sachssoft Sasodoc Changelog

All notable changes to this project will be documented in this file.

> Package maturity varies by document format. See the README for the current stability status.

<small>

## Changelog Legend

| Tag     | Description        | Note                                                                                                                   |
| ------- | ------------------ | ---------------------------------------------------------------------------------------------------------------------- |
| Feature | New feature or API | Adds new functionality                                                                                                 |
| Change  | Functional change  | Changes behavior and may include breaking changes in Alpha and Beta versions                                           |
| Improve | Improvement        | Improves or refactors existing functionality and architecture. May include breaking changes in Alpha and Beta versions |
| Bug     | Bug fix            | Fixes errors or unexpected behavior                                                                                    |

> **Notice:** Changes requiring migration are explicitly documented.

</small>

## Version 2.1.0 - 2026-12-28
* [Feature] Add .NET 11 support to all packages and examples.
* [Change] Unify enumeration representations across all document formats. Previously stored enumeration values may require migration.
* [Improve] Add configurable enumeration flag separators, whitespace handling, and case sensitivity.
* [Improve] Support escaped enumeration names and detect naming collisions.
* [Improve] Centralize enumeration conversion in a shared internal parser.
* [Improve] Update YamlDotNet from 18.1.0 to 18.1.2 to address a security vulnerability.
* [Improve] Add automated regression tests for all document formats.
* [Improve] Verify 1,385 test cases per framework in JIT and Native AOT configurations on Windows x64.
* [Improve] Document enumeration migration requirements in the reader and writer APIs.
* [Bug] Fix serialization and deserialization of combined enumeration flags.
* [Bug] INI: Fix nested writer isolation and object serialization.
* [Bug] Binary: Fix replacement of existing identified entries.
* [Bug] Binary: Reset the sequential reader position when loading a document.
* [Bug] Binary: Fix inconsistent enumeration naming conversion.
* [Bug] YAML: Preserve null scalar strings separately from empty strings.

## Version 2.0.1 - 2026-12-22
* [Bug] Fix scalar reader conversions to preserve explicitly supplied fallback values for missing or invalid properties in JSON, XML, INI, and YAML.
* [Bug] Binary: Return the supplied fallback for undefined scalar enum values, preserving flags compatibility.
* [Improve] Clarify fallback behavior for scalar values and collection conversion errors.

## Version 2.0.0 - 2026-05-22
* [Feature] Add XML, INI, YAML, and Binary document format support.
* [Feature] Add synchronous and asynchronous stream I/O with cancellation support.
* [Feature] Add Read/Write Version support.
* [Feature] Add AOT-friendly serialization generators based on `ISerializable`.
* [Feature] Add format-independent `DataIdentifier` with support for semantic identifier kinds.
* [Feature] Binary: Add configurable magic values, identifier modes, registries, and length encodings.
* [Change] Frameworks: Drop support for .NET 5, .NET 6, and .NET 7; target .NET 8, .NET 9, and .NET 10.
* [Change] API: Root namespace changed from `Sachssoft.Sasodoc` to `Sachssoft.Documents`.
* [Change] Reader/Writer API: Replace arbitrary `object context` and property identifiers with `DataIdentifier`.
* [Change] Reader/Writer API: Remove `TProperty` and simplify generic format reader/writer types.
* [Change] Reader/Writer API: Remove obsolete and ambiguous overloads with optional context and fallback parameters to provide a more consistent API.
* [Change] Serialization: Move common serialization infrastructure into Sasodoc.
* [Change] API: Clean up and correct the public API by removing unused, redundant, or unintentionally exposed classes, structs, and members.
* [Improve] Add trimming and Native AOT compatibility analysis.
* [Improve] Strengthen build-time code quality checks and treat warnings as errors.
* [Improve] Preserve semantic identifiers independently of naming conventions.
* [Improve] Split document formats into dedicated JSON, XML, INI, YAML, and Binary packages.
* [Improve] Project: Migrate solution format from `.sln` to `.slnx`.
* [Bug] Fix inconsistent Reader/Writer member signatures that could cause ambiguous or error-prone calls, particularly combinations such as `(object context = null)` and `(object context = null, fallback)`.
* [Bug] Fix multiple Reader/Writer conversion and array handling inconsistencies.

## Version 1.0.0 - 2026-04-10
* Initial release.
* Supports .NET 5.0, .NET 6.0, and .NET 7.0.

