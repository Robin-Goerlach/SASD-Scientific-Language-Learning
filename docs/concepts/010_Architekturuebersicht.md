# Architekturübersicht

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel der Architektur

Die App soll langfristig erweiterbar bleiben, aber in V1 klein genug sein, um realistisch entwickelt werden zu können. Deshalb wird eine klare, lokale Desktop-Architektur vorgeschlagen:

- **WPF/.NET 8 oder neuer** für die Desktop-Oberfläche.
- **SQLite** als lokale Datenbank.
- **Schichtenarchitektur** mit Domain, Application, Infrastructure und App/UI.
- **Keine harte Abhängigkeit von KI, Cloud oder externen Diensten im Kern**.
- **Adapter-Prinzip** für spätere Importer, KI-Dienste, Audioanalyse und Synchronisation.
- **Testbarkeit** der fachlichen Logik ohne UI.

## 2. Schichtenmodell

```text
Sasd.LanguageLearning.App
  WPF UI, ViewModels, Dialoge, Ressourcen, Navigation

Sasd.LanguageLearning.Application
  Use Cases, Services, DTOs, Validierung, Review-Orchestrierung

Sasd.LanguageLearning.Domain
  Fachliche Modelle, Value Objects, Domänenregeln, Lernlogik

Sasd.LanguageLearning.Infrastructure
  SQLite-Repositories, Dateiimport, Export, Backup, Logging, Adapter

Sasd.LanguageLearning.Tests
  Unit-Tests, Integrationstests, Datenbanktests, Migrations-Tests
```

## 3. Abhängigkeitsrichtung

Die Abhängigkeiten müssen nach innen zeigen:

```text
App/UI --> Application --> Domain
Infrastructure --> Application/Domain
Tests --> alle relevanten Schichten
```

Die Domain darf nicht wissen, ob Daten in SQLite, JSON oder später PostgreSQL gespeichert werden. Die UI darf keine Geschäftslogik enthalten. Import, Export, Logging und Datenbankzugriffe gehören nicht in die Domain.

## 4. Fachliche Hauptmodule

### 4.1 Library / Content Management

Verwaltet Inhalte, die der Nutzer lesen, annotieren und lernen möchte:

- eigene Texte,
- eingefügte Artikel,
- später HTML/PDF/RSS/EPUB,
- Audio-/Video-Transkripte,
- wissenschaftliche Texte,
- technische Dokumentation.

### 4.2 Scientific Reader

Der Reader ist das Herzstück. Er zeigt Texte in der Zielsprache an und erlaubt:

- Markierungen,
- Wort-/Satzannotationen,
- Übersetzungshilfen,
- Grammatiknotizen,
- Erstellung von Lernobjekten,
- Lesefortschritt,
- Kontextanzeige.

### 4.3 Annotation Engine

Annotationen sind strukturierte Markierungen. Sie können sich beziehen auf:

- Zeichenbereich im Text,
- Wortform,
- Satz,
- Absatz,
- Begriff,
- Grammatikstruktur,
- persönliche Notiz,
- Unsicherheit,
- Forschungsfrage,
- Review-Quelle.

### 4.4 Learning Object Engine

Aus Annotationen entstehen Lernobjekte. Ein Lernobjekt ist noch keine Karteikarte. Es beschreibt, was gelernt werden soll:

- Wort,
- Ausdruck,
- Satzmuster,
- Grammatikstruktur,
- Ausspracheelement,
- Fachbegriff,
- Lesestrategie,
- Schreibformulierung.

Aus einem Lernobjekt können mehrere Karten entstehen, z. B. Erkennen, Produzieren, Lückentext, Satzverständnis.

### 4.5 SRS / Review Engine

Die Review Engine plant Wiederholungen. Sie soll zuerst einfach, erklärbar und testbar sein. Für V1 reicht ein eigener einfacher Scheduler. Später kann ein SM-2-ähnliches oder FSRS-inspiriertes Modell geprüft werden.

Wichtig ist nicht maximale mathematische Perfektion, sondern:

- nachvollziehbare Wiederholungsintervalle,
- robuste Speicherung,
- keine verlorenen Reviews,
- gute Bedienbarkeit,
- einfache Auswertung.

### 4.6 Learning Analytics

Die Statistik soll nicht nur motivieren, sondern Lernen reflektierbar machen:

- fällige Karten,
- Lernfortschritt nach Sprache,
- schwierige Begriffe,
- vergessene Karten,
- Aktivität pro Tag,
- Lesefortschritt,
- Verteilung nach Kompetenzbereich,
- Metakognitionsnotizen.

### 4.7 Import/Export/Backup

Die App muss von Anfang an Datenhoheit respektieren:

- Import einfacher Textdateien in V1.
- Export in Markdown/CSV/JSON.
- Backup der SQLite-Datenbank.
- Später Import von HTML, RSS, PDF, EPUB, YouTube-Transkripten.

## 5. Vorgeschlagene Projektstruktur

```text
SASD-Scientific-Language-Learning/
  src/
    Sasd.LanguageLearning.App/
    Sasd.LanguageLearning.Application/
    Sasd.LanguageLearning.Domain/
    Sasd.LanguageLearning.Infrastructure/
  tests/
    Sasd.LanguageLearning.Domain.Tests/
    Sasd.LanguageLearning.Application.Tests/
    Sasd.LanguageLearning.Infrastructure.Tests/
  docs/
  scripts/
  samples/
```

## 6. Zentrale Architekturentscheidungen

| Entscheidung | Begründung |
|---|---|
| Lokaler Kern statt Cloud-first | Datenschutz, einfache Entwicklung, SASD-typische lokale Kontrolle |
| SQLite statt sofort Serverdatenbank | Robuste lokale Desktop-App, einfacher Betrieb, Backup-freundlich |
| Trennung von Text, Annotation, Lernobjekt und Karte | Verhindert spätere Datenmodell-Sackgassen |
| Sprachmodell mit BCP-47 Codes | Unterstützt Sprachvarianten wie `en-US`, `de-DE`, `pt-BR` |
| KI nur über Adapter | Kern bleibt funktionsfähig ohne externe Dienste |
| SRS als eigene Service-Schicht | Lernlogik bleibt testbar und austauschbar |
| Importpipeline modular | Spätere Formate können ergänzt werden, ohne den Reader umzubauen |

## 7. Nicht-Ziele für V1

Nicht in V1 enthalten sein sollten:

- Cloud-Synchronisation,
- Mobile-App,
- Community-Funktionen,
- Live-Sprachchat,
- automatische Aussprachebewertung,
- komplexe KI-Agenten,
- Lernplattform mit mehreren Nutzern,
- Rechte-/Rollenmodell für Organisationen,
- vollständige CEFR-Zertifizierungslogik.

Diese Funktionen können später vorbereitet werden, dürfen aber den V1-Kern nicht verkomplizieren.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |
