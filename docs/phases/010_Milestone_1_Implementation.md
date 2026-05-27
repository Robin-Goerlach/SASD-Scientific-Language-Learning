# Milestone 1 – Application Shell, Domain Foundation und SQLite-Grundlage

## Ziel

Milestone 1 legt die technische Basis für die SASD Scientific Language Learning App. Der Meilenstein soll noch kein fertiger Reader sein, aber eine solide Grundlage schaffen, auf der spätere Meilensteine ohne Architekturbruch aufbauen können.

## Enthaltene Bestandteile

- Solution-Struktur
- Domain-Projekt
- Application-Projekt
- Infrastructure-Projekt
- WPF-App-Projekt
- Testprojekte
- SQLite-Initialschema
- erste Repository-Implementierungen
- Anwendungsshell mit Dashboarddaten

## Architekturentscheidung

Die Lösung folgt einer klassischen Schichtenarchitektur:

- Domain: reine Fachobjekte
- Application: Use Cases und fachliche Dienste
- Infrastructure: SQLite und technische Details
- App: WPF-Oberfläche

Der Code-Behind der WPF-Oberfläche bleibt klein. Die UI nutzt ein ViewModel und ruft Application Services auf.

## Datenbankentscheidung

Schon Milestone 1 vermeidet eine einfache Vokabeltabellen-Struktur. Stattdessen werden zentrale Tabellen vorbereitet:

- languages
- learning_profiles
- source_documents
- text_segments
- annotations
- lexical_entries
- meanings
- translations
- learning_items
- review_cards
- review_states
- review_attempts
- learning_journal_entries

Damit ist das Projekt auf mehrere Sprachen, mehrere Lernprofile und spätere wissenschaftliche Lernfunktionen vorbereitet.

## Nicht enthalten

Noch nicht enthalten sind:

- echter Reader mit Textauswahl
- vollständiger Importdialog
- Review-UI
- persistente ReviewCard-Repositories
- Audio
- KI-Adapter
- Cloud-Synchronisation
- Benutzerkonten

Diese Punkte sollen bewusst in späteren Meilensteinen folgen.

## Build- und Testbefehle

```bash
dotnet restore
dotnet build
dotnet test
```

## Empfohlene Commit Message

```text
feat: add milestone 1 application shell and domain foundation
```
