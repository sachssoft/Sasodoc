# Sasodoc

[![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc?label=NuGet)](https://www.nuget.org/packages/Sachssoft.Sasodoc)
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-512BD4)](https://dotnet.microsoft.com/)
[![Native AOT](https://img.shields.io/badge/Native%20AOT-oriented-blue)](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
[![Tests](https://img.shields.io/badge/Tests-11080%20passed-brightgreen)](Tests/Documents/)
[![License](https://img.shields.io/badge/License-MIT-lightgrey)](LICENSE.md)

**[English](README.md) | [Deutsch](README_de.md)**

## Übersicht

Sasodoc ist eine leichtgewichtige, modulare Bibliothek zur Dokumentformatierung und Serialisierung in C# für .NET.

Sie stellt eine gemeinsame Reader- und Writer-API für JSON, XML, INI, YAML und Binärdokumente bereit. Die einzelnen Formatimplementierungen werden in separaten Paketen bereitgestellt.

Der Schwerpunkt liegt auf expliziter Serialisierung, vorhersehbarem Verhalten, Erweiterbarkeit, Native-AOT-Kompatibilität und möglichst geringer Laufzeit-Reflection.

## Entwicklungsstatus

| Komponente | Status |
|---|---|
| Paketversion | 2.1.0 |
| Entwicklungsversion | 2.1.0 |
| Veröffentlichte Zielframeworks | .NET 8, .NET 9, .NET 10, .NET 11 |
| Zielframeworks der Entwicklungsversion | .NET 8, .NET 9, .NET 10, .NET 11 |
| Core, JSON und XML | Stabil |
| INI, YAML und Binary | Bedingt stabil |

Stabile Pakete gelten als ausreichend ausgereift für den regulären Einsatz. Bedingt stabile Pakete eignen sich für geprüfte Anwendungsfälle, können jedoch weiterhin Einschränkungen in Sonderfällen aufweisen.

Die Stabilitätsbewertung beschreibt den aktuellen Entwicklungsstand. Veröffentlichte NuGet-Versionen können davon abweichen.

Siehe [Changelog](CHANGELOG.md) für veröffentlichte und geplante Änderungen.

## Hauptfunktionen

- Gemeinsame formatunabhängige Reader- und Writer-API
- JSON-, XML-, INI-, YAML- und Binärdokumente
- Primitive Werte und Arrays
- Verschachtelte Objekte und Objekt-Arrays
- Explizite Objektserialisierung
- Benutzerdefinierte Wertkonverter
- Konfigurierbare Namenskonventionen für Eigenschaften und Felder
- Formatunabhängige semantische Datenbezeichner
- Serialisierung von Enums und Flags
- Konfigurierbare binäre Identifier-Modi und Längenkodierungen
- Synchrone und asynchrone Stream-Ein-/Ausgabe
- Unterstützung für Abbruchanforderungen
- Native-AOT- und Trimming-orientierte Entwicklung
- Eigenständige NuGet-Pakete für einzelne Formate

## Architektur

Sasodoc trennt die gemeinsame Dokument-API von den einzelnen Formatimplementierungen.

```mermaid
flowchart TD
    A[Applications] --> B[Sasodoc Core]
    B --> C[JSON]
    B --> D[XML]
    B --> E[INI]
    B --> F[YAML]
    B --> G[Binary]
```

| Modul | Verantwortungsbereich |
|---|---|
| Core | Reader- und Writer-APIs, Identifier, Naming, Konverter und Serialisierung |
| JSON | JSON-Dokumentformatierung |
| XML | Attributbasierte Eigenschaften und verschachtelte Elemente |
| INI | Schlüssel-Wert-Paare und hierarchische Sektionen |
| YAML | Dokumente auf Basis von Mappings und Sequenzen |
| Binary | Konfigurierbare binäre Dokumentdarstellung |

Anwendungen müssen nur die tatsächlich verwendeten Dokumentformate referenzieren.

## Dokumentformate

| Format | Typische Anwendungsbereiche |
|---|---|
| JSON | Konfiguration, Anwendungsdaten und Datenaustausch |
| XML | Strukturierte Definitionen, Konfiguration und hierarchische Dokumente |
| INI | Anwendungseinstellungen und einfache Konfiguration |
| YAML | Menschenlesbare Konfiguration und strukturierte Daten |
| Binary | Anwendungsspezifische Binärdaten und konfigurierbare Speicherung |

### Binärdokumente

Der Binary-Formatter unterstützt drei Identifier-Modi:

| Modus | Beschreibung |
|---|---|
| None | Sequenzielle Daten ohne gespeicherte Identifier |
| Inline | Identifier werden direkt mit den Einträgen gespeichert |
| Registry | Identifier werden über eine Registry verwaltet |

Feste und variable Längenkodierungen werden unterstützt.

Zu den Magic-Werten gehören `SDB`, `BIN`, `DAT`, `SASODOCBIN` und `SASODOCDAT`.

## Serialisierung

Sasodoc stellt eine explizite Serialisierungsinfrastruktur unabhängig von den einzelnen Dokumentformaten bereit.

Serialisierungshandler verwenden die gemeinsamen APIs `FormatReaderBase` und `FormatWriterBase`. Dadurch kann dieselbe Serialisierungsimplementierung für verschiedene Formate verwendet werden.

Die Infrastruktur bevorzugt explizite Objekterzeugung und Konverter anstelle automatischer Laufzeit-Reflection.

### Datenbezeichner und Namenskonventionen

`DataIdentifier` repräsentiert einen textuellen Datenbezeichner zusammen mit seiner semantischen Art.

Namenskonventionen für Eigenschaften und Felder können unabhängig voneinander konfiguriert werden.

```text
PlayerName
playerName
player_name
player-name
```

Semantische Identifier bleiben unabhängig von Namenskonventionen erhalten.

### Enums

Die Entwicklungsversion stellt einen gemeinsamen Enum-Parser für alle Dokumentformate bereit.

| Option | Standardwert |
|---|---|
| EnumFlagsSeparator | Komma mit anschließendem Leerzeichen |
| TrimEnumFlags | true |
| IgnoreEnumCase | false |

Kombinierte Flags, maskierte Namen und die Erkennung von Namenskollisionen werden unterstützt.

> [!IMPORTANT]
> Version 2.1.0 verändert das Verhalten der Enum-Konvertierung. Ältere gespeicherte Enum-Werte können eine Migration erfordern.

## Native AOT und Qualitätssicherung

Sasodoc aktiviert während der Entwicklung die Analyzer für Trimming und Native AOT.

Die Bibliothek bevorzugt explizite Serialisierung, vorhersehbare Objekterzeugung und möglichst geringe Laufzeit-Reflection.

### Regressionstests

Die Entwicklungsversion wurde mit 1.385 Testfällen pro Framework und Ausführungsmodus geprüft.

| Framework | JIT | Native AOT |
|---|---:|---:|
| .NET 8 | 1.385 / 1.385 | 1.385 / 1.385 |
| .NET 9 | 1.385 / 1.385 | 1.385 / 1.385 |
| .NET 10 | 1.385 / 1.385 | 1.385 / 1.385 |
| .NET 11 | 1.385 / 1.385 | 1.385 / 1.385 |
| **Gesamt** | **5.540 / 5.540** | **5.540 / 5.540** |

Alle 11.080 Testausführungen wurden erfolgreich abgeschlossen.

Die Testsuite umfasst primitive Werte, Arrays, verschachtelte Objekte, Enums, Namenskonventionen, Konverter, Serialisierung, Fallback-Verhalten, fehlerhafte Eingaben, asynchrone Ein-/Ausgabe und binäre Konfigurationsoptionen.

Die Native-AOT-Prüfung erfolgte unter Windows x64. Die Ergebnisse belegen keine vollständige Formatkonformität oder Kompatibilität mit sämtlichen externen Dokumenten.

[Testsuite](Tests/Documents/) ausführen:

```sh
dotnet run --project Tests/Documents/Documents.Tests.csproj -c Release -f net11.0
```

## Erste Schritte

Installiere das für dein Projekt benötigte .NET SDK. Zum Erstellen aller Zielframeworks der aktuellen Entwicklungsversion wird ein kompatibles .NET 11 SDK benötigt.

### Installation

Installiere das für deine Anwendung benötigte Dokumentformat:

```sh
dotnet add package Sachssoft.Sasodoc.Json --version 2.1.0
```

### Grundlegende Verwendung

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

### NuGet-Pakete

| Paket | Beschreibung | Stabilität | NuGet | Downloads |
|---|---|---|---|---|
| [Sachssoft.Sasodoc](https://www.nuget.org/packages/Sachssoft.Sasodoc) | Zentrale Dokument-API | Stabil | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc)](https://www.nuget.org/packages/Sachssoft.Sasodoc) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc)](https://www.nuget.org/packages/Sachssoft.Sasodoc) |
| [Sachssoft.Sasodoc.Json](https://www.nuget.org/packages/Sachssoft.Sasodoc.Json) | JSON-Dokumente | Stabil | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Json)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Json) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Json)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Json) |
| [Sachssoft.Sasodoc.Xml](https://www.nuget.org/packages/Sachssoft.Sasodoc.Xml) | XML-Dokumente | Stabil | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Xml)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Xml) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Xml)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Xml) |
| [Sachssoft.Sasodoc.Ini](https://www.nuget.org/packages/Sachssoft.Sasodoc.Ini) | INI-Dokumente | Bedingt stabil | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Ini)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Ini) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Ini)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Ini) |
| [Sachssoft.Sasodoc.Yaml](https://www.nuget.org/packages/Sachssoft.Sasodoc.Yaml) | YAML-Dokumente | Bedingt stabil | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Yaml)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Yaml) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Yaml)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Yaml) |
| [Sachssoft.Sasodoc.Binary](https://www.nuget.org/packages/Sachssoft.Sasodoc.Binary) | Binärdokumente | Bedingt stabil | [![NuGet](https://img.shields.io/nuget/v/Sachssoft.Sasodoc.Binary)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Binary) | [![Downloads](https://img.shields.io/nuget/dt/Sachssoft.Sasodoc.Binary)](https://www.nuget.org/packages/Sachssoft.Sasodoc.Binary) |

[Alle veröffentlichten Sachssoft-Pakete](https://www.nuget.org/profiles/tcs-1986).

## Beispiele

| Beispiel | Beschreibung |
|---|---|
| [01.Json.Basic](Examples/01.Json.Basic/) | JSON-Grundlagen |
| [02.Xml.Basic](Examples/02.Xml.Basic/) | XML-Grundlagen |
| [03.Ini.Basic](Examples/03.Ini.Basic/) | INI-Grundlagen |
| [04.Yaml.Basic](Examples/04.Yaml.Basic/) | YAML-Grundlagen |
| [05.Binary.Basic](Examples/05.Binary.Basic/) | Binary-Grundlagen |
| [06.Binary.Identifier.None](Examples/06.Binary.Identifier.None/) | Binary ohne Identifier |
| [07.Binary.Identifier.Inline](Examples/07.Binary.Identifier.Inline/) | Inline-Identifier |
| [08.Binary.Identifier.Registry](Examples/08.Binary.Identifier.Registry/) | Identifier-Registry |
| [09.Binary.Magics](Examples/09.Binary.Magics/) | Binary-Magic-Werte |
| [10.Binary.LengthEncodings](Examples/10.Binary.LengthEncodings/) | Längenkodierungen |
| [11.Binary.Async](Examples/11.Binary.Async/) | Asynchrone Ein-/Ausgabe |
| [12.Binary.Arrays](Examples/12.Binary.Arrays/) | Binary-Arrays |
| [13.Json.NamingConventions](Examples/13.Json.NamingConventions/) | Namenskonventionen |

## Repository-Struktur

```text
Sasodoc/
  Examples/     Beispielanwendungen
  Projects/     Core- und Dokumentformatbibliotheken
  Tests/        Automatisierte Regressionstests
```

## Dokumentation

- [Changelog](CHANGELOG.md)
- [Anleitung zur Paketerstellung](PackageBuildInstructions.md)
- [Beispiele](Examples/)
- [Regressionstests](Tests/Documents/)
- [GitHub Issues](https://github.com/sachssoft/Sasodoc/issues)

## Roadmap

Die weitere Entwicklung konzentriert sich auf:

- AutoSerializer-Infrastruktur
- Dokumentvalidierung
- Weitere Verbesserungen der Formatkompatibilität
- Erweiterung der Regressionstests
- Verbesserungen für Native AOT und Trimming
- Performance-Optimierung

Die Roadmap kann sich im Laufe der Entwicklung ändern.

Siehe [Meilensteine](https://github.com/sachssoft/Sasodoc/milestones) und [Issues](https://github.com/sachssoft/Sasodoc/issues) für die aktuelle Planung.

## Mitwirken

Beiträge, reproduzierbare Fehlerberichte und technisches Feedback sind willkommen.

Fehlerberichte zu Dokumenten sollten das Dokumentformat, die Paketversion, das Zielframework und ein minimales reproduzierbares Beispiel enthalten.

## Lizenz

Sasodoc steht unter der MIT-Lizenz.

Siehe [LICENSE.md](LICENSE.md) für weitere Informationen.

Sasodoc wird von Tobias Sachs (Sachssoft) entwickelt.
