# Sasodoc

[![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc?label=NuGet)](https://www.nuget.org/packages/Sachssoft.Sasodoc)
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-512BD4)](https://dotnet.microsoft.com/)
[![Native AOT](https://img.shields.io/badge/Native%20AOT-oriented-blue)](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
[![Tests](https://img.shields.io/badge/Tests-11080%20passed-brightgreen)](Tests/Documents/)
[![License](https://img.shields.io/badge/License-MIT-lightgrey)](LICENSE.md)

**[English](README.md) | [Deutsch](README_de.md)**

## Overview

Sasodoc is a lightweight, modular document formatting and serialization library written in C# for .NET.

It provides a common reader and writer API for JSON, XML, INI, YAML and binary documents while keeping individual format implementations in separate packages.

The library focuses on explicit serialization, predictable behavior, extensibility, Native AOT compatibility and minimal runtime reflection.

## Development status

| Component | Status |
|---|---|
| Package version | 2.1.0 |
| Development version | 2.1.0 |
| Published target frameworks | .NET 8, .NET 9, .NET 10, .NET 11 |
| Development target frameworks | .NET 8, .NET 9, .NET 10, .NET 11 |
| Core, JSON and XML | Stable |
| INI, YAML and Binary | Conditionally stable |

Stable packages are considered sufficiently mature for regular use. Conditionally stable packages are suitable for verified use cases, but limitations may remain in edge cases.

The stability assessment describes the current development state. Published NuGet versions may differ.

See the [changelog](CHANGELOG.md) for released and planned changes.

## Key features

- Common format-independent reader and writer API
- JSON, XML, INI, YAML and binary document formats
- Primitive values and arrays
- Nested objects and object arrays
- Explicit object serialization
- Custom value converters
- Configurable property and field naming conventions
- Format-independent semantic data identifiers
- Enumeration and flags serialization
- Configurable binary identifier modes and length encodings
- Synchronous and asynchronous stream I/O
- Cancellation support
- Native AOT and trimming-oriented development
- Independent NuGet packages for individual formats

## Architecture

Sasodoc separates the common document API from individual format implementations.

```mermaid
flowchart TD
    A[Applications] --> B[Sasodoc Core]
    B --> C[JSON]
    B --> D[XML]
    B --> E[INI]
    B --> F[YAML]
    B --> G[Binary]
```

| Module | Responsibility |
|---|---|
| Core | Reader and writer APIs, identifiers, naming, converters and serialization |
| JSON | JSON document formatting |
| XML | Attribute-based properties and nested elements |
| INI | Key/value pairs and hierarchical sections |
| YAML | Mapping and sequence-based documents |
| Binary | Configurable binary document representation |

Applications only need to reference the document formats they actually use.

## Document formats

| Format | Typical use cases |
|---|---|
| JSON | Configuration, application data and data exchange |
| XML | Structured definitions, configuration and hierarchical documents |
| INI | Application settings and simple configuration |
| YAML | Human-readable configuration and structured data |
| Binary | Application-specific binary data and configurable storage |

### Binary documents

The binary formatter supports three identifier modes:

| Mode | Description |
|---|---|
| None | Sequential data without stored identifiers |
| Inline | Identifiers stored directly with entries |
| Registry | Identifiers managed through a registry |

Fixed and variable-length encodings are supported.

File magic values include `SDB`, `BIN`, `DAT`, `SASODOCBIN` and `SASODOCDAT`.

## Serialization

Sasodoc provides explicit serialization infrastructure independently of individual document formats.

Serialization handlers use the common `FormatReaderBase` and `FormatWriterBase` APIs. The same serialization implementation can therefore be reused across multiple formats.

The serialization infrastructure favors explicit object creation and converters rather than automatic runtime reflection.

### Data identifiers and naming

`DataIdentifier` represents a textual identifier together with its semantic kind.

Property and field naming conventions can be configured independently.

```text
PlayerName
playerName
player_name
player-name
```

Semantic identifiers are preserved independently of naming conventions.

### Enumerations

The development version provides a shared enumeration parser across all document formats.

| Option | Default |
|---|---|
| EnumFlagsSeparator | Comma followed by a space |
| TrimEnumFlags | true |
| IgnoreEnumCase | false |

Combined flags, escaped names and naming collision detection are supported.

> [!IMPORTANT]
> Version 2.1.0 changes enumeration conversion behavior. Previously stored enumeration values may require migration.

## Native AOT and quality assurance

Sasodoc enables trimming and Native AOT analyzers during development.

The library favors explicit serialization, predictable object creation and minimal runtime reflection.

### Regression tests

The development version was tested with 1,385 test cases per framework and execution mode.

| Framework | JIT | Native AOT |
|---|---:|---:|
| .NET 8 | 1,385 / 1,385 | 1,385 / 1,385 |
| .NET 9 | 1,385 / 1,385 | 1,385 / 1,385 |
| .NET 10 | 1,385 / 1,385 | 1,385 / 1,385 |
| .NET 11 | 1,385 / 1,385 | 1,385 / 1,385 |
| **Total** | **5,540 / 5,540** | **5,540 / 5,540** |

All 11,080 test executions completed successfully.

The test suite covers scalar values, arrays, nested objects, enumerations, naming conventions, converters, serialization, fallback behavior, malformed input, asynchronous I/O and binary configuration options.

Native AOT testing was performed on Windows x64. These results do not establish complete format conformance or guarantee compatibility with every external document.

Run the [test suite](Tests/Documents/):

```sh
dotnet run --project Tests/Documents/Documents.Tests.csproj -c Release -f net11.0
```

## Getting started

Install the .NET SDK required by your project. Building all targets of the current development version requires a compatible .NET 11 SDK.

### Installation

Install the document format required by your application:

```sh
dotnet add package Sachssoft.Sasodoc.Json --version 2.1.0
```

### Basic usage

```csharp
using System.IO;
using Sachssoft.Documents.Formats.Json;

var formatter = new JsonDocumentFormatter();

formatter.Writer.WriteString("name", "Sasodoc");
formatter.Writer.WriteInt32("version", 2);

using var stream = new MemoryStream();
formatter.SaveTo(stream);

stream.Position = 0;

var loaded = new JsonDocumentFormatter();
loaded.LoadFrom(stream);

var name = loaded.Reader.ReadString("name");
var version = loaded.Reader.ReadInt32("version");
```

### NuGet packages

| Package | Description | Stability | NuGet | Downloads |
|---|---|---|---|---|
| [Sachssoft.Sasodoc](https://www.nuget.org/packages/Sachssoft.Sasodoc) | Core document API | Stable | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc)](https://www.nuget.org/packages/Sachssoft.Sasodoc) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc)](https://www.nuget.org/packages/Sachssoft.Sasodoc) |
| [Sachssoft.Sasodoc.Json](https://www.nuget.org/packages/Sachssoft.Sasodoc.Json) | JSON documents | Stable | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Json)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Json) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Json)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Json) |
| [Sachssoft.Sasodoc.Xml](https://www.nuget.org/packages/Sachssoft.Sasodoc.Xml) | XML documents | Stable | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Xml)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Xml) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Xml)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Xml) |
| [Sachssoft.Sasodoc.Ini](https://www.nuget.org/packages/Sachssoft.Sasodoc.Ini) | INI documents | Conditionally stable | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Ini)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Ini) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Ini)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Ini) |
| [Sachssoft.Sasodoc.Yaml](https://www.nuget.org/packages/Sachssoft.Sasodoc.Yaml) | YAML documents | Conditionally stable | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Yaml)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Yaml) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Yaml)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Yaml) |
| [Sachssoft.Sasodoc.Binary](https://www.nuget.org/packages/Sachssoft.Sasodoc.Binary) | Binary documents | Conditionally stable | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Binary)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Binary) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Binary)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Binary) |

[View all published Sachssoft packages](https://www.nuget.org/profiles/tcs-1986).

## Examples

| Example | Description |
|---|---|
| [01.Json.Basic](Examples/01.Json.Basic/) | JSON basics |
| [02.Xml.Basic](Examples/02.Xml.Basic/) | XML basics |
| [03.Ini.Basic](Examples/03.Ini.Basic/) | INI basics |
| [04.Yaml.Basic](Examples/04.Yaml.Basic/) | YAML basics |
| [05.Binary.Basic](Examples/05.Binary.Basic/) | Binary basics |
| [06.Binary.Identifier.None](Examples/06.Binary.Identifier.None/) | Binary without identifiers |
| [07.Binary.Identifier.Inline](Examples/07.Binary.Identifier.Inline/) | Inline identifiers |
| [08.Binary.Identifier.Registry](Examples/08.Binary.Identifier.Registry/) | Identifier registry |
| [09.Binary.Magics](Examples/09.Binary.Magics/) | Binary magic values |
| [10.Binary.LengthEncodings](Examples/10.Binary.LengthEncodings/) | Length encodings |
| [11.Binary.Async](Examples/11.Binary.Async/) | Asynchronous I/O |
| [12.Binary.Arrays](Examples/12.Binary.Arrays/) | Binary arrays |
| [13.Json.NamingConventions](Examples/13.Json.NamingConventions/) | Naming conventions |

## Repository structure

```text
Sasodoc/
  Examples/     Example applications
  Projects/     Core and document format libraries
  Tests/        Automated regression tests
```

## Documentation

- [Changelog](CHANGELOG.md)
- [Package build instructions](PackageBuildInstructions.md)
- [Examples](Examples/)
- [Regression tests](Tests/Documents/)
- [GitHub Issues](https://github.com/sachssoft/Sasodoc/issues)

## Roadmap

Future development focuses on:

- AutoSerializer infrastructure
- Document validation
- Continued format compatibility improvements
- Extended regression testing
- Native AOT and trimming improvements
- Performance optimization

The roadmap is subject to change.

See the [milestones](https://github.com/sachssoft/Sasodoc/milestones) and [issues](https://github.com/sachssoft/Sasodoc/issues) for the current planning.

## Contributing

Contributions, reproducible bug reports and technical feedback are welcome.

When reporting document-related issues, include the document format, package version, target framework and a minimal reproducible example.

## License

Sasodoc is licensed under the MIT License.

See [LICENSE.md](LICENSE.md) for licensing information.

Sasodoc is developed by Tobias Sachs (Sachssoft).
