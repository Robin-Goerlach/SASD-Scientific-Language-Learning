# SASD Scientific Language Learning

![SASD Scientific Language Learning Screenshot](assets/screenshots/sasd-scientific-language-learning-reader.png)

**SASD Scientific Language Learning** ist eine local-first Desktop-Anwendung für wissenschaftlich orientiertes Sprachenlernen. Die App soll echte Texte, Annotationen, Spaced Repetition, Retrieval Practice, Lernjournal, Mehrsprachigkeit und saubere Wissensarbeit verbinden.

Dieses Paket enthält **Milestone 1**: eine erste technische Grundlage mit Solution-Struktur, Domänenmodell, Application Services, SQLite-Schema, WPF-Shell und Tests.

## Repository Description

```text
Local-first Scientific Language Learning App mit Reader, Annotationen, Spaced Repetition, Retrieval Practice, Lernjournal, Mehrsprachigkeitsmodell und sauberer .NET/WPF-Architektur.
```

## Milestone 1 Umfang

Milestone 1 ist bewusst klein, aber tragfähig:

- Visual-Studio-/dotnet-Solution
- `Domain`-Projekt mit zentralen Fachklassen
- `Application`-Projekt mit Services und Repository-Abstraktionen
- `Infrastructure`-Projekt mit SQLite-Schema, SQLite-Repositories für Sprachen/Profile und InMemory-Repositories für Tests
- `App`-Projekt als WPF-Anwendungsshell
- erste xUnit-Testprojekte
- XML-Kommentare und erklärende Inline-Kommentare
- SQLite-Grundschema für spätere Mehrsprachigkeit, Annotationen und Reviews

## Architektur

```text
src/
├─ Sasd.LanguageLearning.Domain/          # reine Fachlogik und Entitäten
├─ Sasd.LanguageLearning.Application/     # Use Cases, Services, Repository-Interfaces
├─ Sasd.LanguageLearning.Infrastructure/  # SQLite, technische Implementierungen
└─ Sasd.LanguageLearning.App/             # WPF UI, ViewModels, Composition Root

tests/
├─ Sasd.LanguageLearning.Domain.Tests/
├─ Sasd.LanguageLearning.Application.Tests/
└─ Sasd.LanguageLearning.Infrastructure.Tests/
```

Die wichtigste Architekturregel lautet:

> Die Fachlogik gehört nicht in die WPF-Oberfläche. Die UI zeigt und verdrahtet, aber entscheidet nicht fachlich.

## Build und Test

Voraussetzungen:

- Windows 10/11
- Visual Studio 2022 oder .NET SDK 8+

Befehle:

```bash
dotnet restore
dotnet build
dotnet test
```

Die WPF-App ist Windows-zielgerichtet (`net8.0-windows`). Das Projekt enthält `EnableWindowsTargeting=true`, damit Restore/Build auch auf Build-Agenten vorbereitet ist. Für die praktische App-Ausführung ist Windows sinnvoll.

## Start der App

```bash
dotnet run --project src/Sasd.LanguageLearning.App/Sasd.LanguageLearning.App.csproj
```

Beim Start wird eine lokale SQLite-Datenbank angelegt unter ungefähr:

```text
%LocalAppData%\SASD-GmbH\ScientificLanguageLearning\language-learning.db
```

## Wichtige Designentscheidung

Die Datenbank ist **nicht** als simple Vokabelliste modelliert. Schon im ersten Schema werden Sprache, Lernprofil, Quelltext, Textsegment, Annotation, lexikalischer Eintrag, Bedeutung, Übersetzung, Lernobjekt, Review-Karte und Review-Zustand getrennt vorbereitet.

Dadurch kann die App später mehrere Sprachen, mehrere Lernrichtungen und fachliche Lernprofile sauber unterstützen.

## Nächster sinnvoller Meilenstein

**Milestone 2: Reader + Textimport + Segmentliste + erste Annotationen**

Vorgeschlagener Umfang:

1. einfache Textanlage im UI
2. Speicherung von SourceDocument in SQLite
3. Segmentierung in Paragraphen
4. Anzeige der Segmente im Reader
5. Auswahl/Markierung eines Wortes oder einer Phrase
6. Speicherung einer Annotation
7. erste Erzeugung eines LearningItem aus Annotation

## Lizenz

Die endgültige Lizenz ist bewusst noch offen. Für ein öffentliches GitHub-Repository sollte entschieden werden, ob das Projekt Portfolio, Open Source oder späteres SASD-Produkt werden soll.
