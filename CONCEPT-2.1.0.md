# Sasodoc 2.1.0 – Development Concept

Status: planned, not implemented. Baseline: 2.0.1.

## Automatic serialization

Introduce an independent SasodocAutoSerializer using a source generator and analyzer instead of runtime reflection. Preserve the existing manual serialization API. Use shared reader, writer and converter infrastructure without format-specific generated code. Support primitives, nullable values, enums, nested objects, collections, generic types, constructors, immutable types and custom converters; define polymorphism and other advanced cases before implementation. Ensure Native AOT and trimming compatibility.

## Document validation

Introduce an independent SasodocValidator usable with both manual and automatic serialization. Share generated structural metadata with the auto serializer where appropriate, and allow manually supplied rules.

Validate unknown, missing and required properties, types, values, nullability, ranges, collections and nested structures. Provide validation results, individual issues, severity, context and configurable handling. Pure validation must not modify data by default.

Optional delegates allow applications to handle unknown or missing properties, invalid types or values and custom validation. Applications decide whether to retain, discard, rename or convert obsolete properties and how to provide replacement values. Applications are responsible for retaining and writing unknown data. Sasodoc does not automatically store unknown properties or overwrite documents.

No integrated document versioning, migration system or common mutable document model. Before implementation, verify whether the existing shared reader API can enumerate properties and expose their values without changing format implementations. If not, reassess feasibility before proceeding.

## Data type coverage

Audit existing support and supplement only missing or defective implementations. Prefer shared converters and preserve existing behavior.

- Integers: byte, sbyte, short, ushort, int, uint, long, ulong, Int128, UInt128, BigInteger, nint, nuint.
- Floating-point and decimal: Half, float, double, decimal.
- Date and time: DateOnly, TimeOnly, DateTime, DateTimeOffset, TimeSpan.
- Text and logic: char, string, Rune, bool.
- Other values: Guid, Version, Uri.
- Binary data: byte[], Memory<byte>, ReadOnlyMemory<byte>.
- Enums, flags enums and Nullable<T>.

Ensure culture-independent conversion, lossless round trips where supported, correct fallback handling and boundary values. Consider 32-bit and 64-bit portability for native-sized integers. TimeOnly has not been found in the initial code search; Version already has a registered converter. This list is an audit scope, not a confirmed list of missing types.

## Architecture and compatibility

Sasodoc Core depends exclusively on .NET base libraries. No dependencies on Sasogine, MonoGame, WPF or Avalonia. Sasogine extends Sasodoc through its own extensions and custom converters for engine-specific types. Both new features must respect converter extensibility.

Keep existing JSON, XML, INI, YAML and Binary implementations unchanged for automatic serialization and validation. Targeted type-support additions and verified bug fixes are permitted where necessary. Avoid unrelated restructuring.

Officially support .NET 11 while retaining existing target frameworks where compatible. Determine exact multi-targeting configuration after inspecting project files.

## Improvements and bug fixes

Audit existing APIs, converters, fallback handling, null and empty values, missing properties, numerical overflow and precision, culture-dependent behavior, nested structures, allocations and cross-format inconsistencies. Apply justified improvements and verified fixes only. No new defects are asserted by this plan.

## Verification and release

- Develop features in separate feature branches; use a release integration branch before merging to main.
- Follow AGENTS.md and referenced project standards.
- Test all five formats: JSON, XML, INI, YAML and Binary.
- Cover manual and automatic serialization, validation, delegates, custom converters, round trips, boundaries, regression and existing format limitations.
- Verify .NET 11, existing target frameworks, Native AOT and trimming.
- Preserve backward compatibility with 2.0.1.
- Update README, API documentation, examples and changelog as implementation progresses.
- Merge to main and release 2.1.0 only after successful integration and complete verification.

This document is a planning commit only. It does not change source code, project versions or release status.
