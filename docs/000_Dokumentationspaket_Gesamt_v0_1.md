<!-- Datei: 000_Dokumentationslandkarte.md -->

# Dokumentationslandkarte und empfohlene Projektdokumente

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Zweck dieses Dokuments

Dieses Dokument beschreibt, welche weiteren Unterlagen für die **SASD Scientific Language Learning App** sinnvoll sind. Das Projekt ist nicht nur eine einfache Vokabel-App. Es verbindet Sprachlernen, wissenschaftliche Lernmethoden, Quellenarbeit, Mehrsprachigkeit, lokale Datenhaltung, später mögliche KI-Adapter und langfristig eine ausbaufähige Lern- und Forschungsumgebung.

Deshalb sollte die Dokumentation nicht nur aus Lastenheft und Pflichtenheft bestehen. Lastenheft und Pflichtenheft beantworten vor allem:

- **Was soll fachlich erreicht werden?**
- **Wie soll die Lösung grundsätzlich umgesetzt werden?**

Für eine robuste Entwicklung fehlen zusätzlich Unterlagen zu Architektur, Domänenmodell, Datenbank, Lernalgorithmus, Importpipeline, Sicherheit, Tests, UX und Roadmap.

## 2. Empfohlene Dokumente

| Dokument | Zweck | Priorität |
|---|---|---:|
| `010_Architekturuebersicht.md` | Technische Grundstruktur, Schichten, Modulgrenzen, Abhängigkeiten | Hoch |
| `020_Domaenenmodell.md` | Fachliche Begriffe und Beziehungen: Sprache, Text, Annotation, Lernobjekt, Review | Sehr hoch |
| `030_Datenbankdesign_SQLite.md` | Konkretes relationales Datenmodell für V1 | Sehr hoch |
| `031_Mehrsprachigkeitsmodell.md` | Modellierung beliebiger Sprachen, Skripte, Sprachpaare, Mehrsprachigkeit | Sehr hoch |
| `032_Migrationen_und_Schemaversionierung.md` | Umgang mit Datenbankänderungen über mehrere Versionen | Hoch |
| `040_Lernwissenschaftliches_Modell.md` | Umsetzung von Spaced Repetition, Retrieval Practice, Interleaving, Metakognition | Hoch |
| `050_Content_Import_Annotationen.md` | Import von Texten, Segmentierung, Markierungen, Notizen, Quellen | Hoch |
| `060_SRS_Review_Design.md` | Review-Queue, Bewertung, Wiederholungsplanung, Kartenarten | Sehr hoch |
| `070_UI_UX_Informationsarchitektur.md` | Aufbau der Oberfläche, Navigationsstruktur, Workflows | Mittel bis hoch |
| `080_Datenschutz_Sicherheit_Backup.md` | Lokale Daten, sensible Lernnotizen, Backups, Export, Logging | Hoch |
| `090_Teststrategie_Qualitaet.md` | Unit-, Integrations-, Datenbank-, UI- und Migrations-Tests | Hoch |
| `100_Roadmap_Meilensteine.md` | Realistische Reihenfolge für die Umsetzung | Hoch |
| `110_Offene_Fragen_und_Decision_Log.md` | Architekturentscheidungen und offene Punkte dokumentieren | Hoch |

## 3. Warum die Datenbank besonders wichtig ist

Die Datenbank wird anspruchsvoll, weil eine Sprachlern-App leicht zu simpel modelliert wird. Ein klassischer Fehler wäre eine Tabelle `Vocabulary` mit Spalten wie `German`, `English`, `DueDate`. Das funktioniert nur für einen einfachen Deutsch-Englisch-Vokabeltrainer.

Für eine wissenschaftliche, mehrsprachige Lernapp reicht das nicht. Sie muss mindestens unterscheiden zwischen:

- einer **Sprache** als System, z. B. Englisch, Französisch, Japanisch,
- einer **Sprachvariante** oder Locale, z. B. `en-US`, `en-GB`, `pt-BR`,
- einem **Textinhalt**, der aus einer Quelle importiert wurde,
- einem **Textsegment**, z. B. Satz, Absatz oder Überschrift,
- einer **Textstelle**, an der ein Wort oder Ausdruck vorkommt,
- einem **lexikalischen Eintrag**, z. B. Lemma, Wortform, Ausdruck,
- einer **Bedeutung/Sense**, weil ein Wort mehrere Bedeutungen haben kann,
- einer **Übersetzung**, die kontextabhängig sein kann,
- einer **Annotation** des Nutzers,
- einem **Lernobjekt**, das aus einer Annotation oder Quelle entsteht,
- einer oder mehreren **Review-Karten**, die aus dem Lernobjekt abgeleitet werden,
- einem **Review-Zustand**, der pro Nutzer, Karte und Lernrichtung unterschiedlich ist.

Diese Trennung ist entscheidend. Sie verhindert, dass das System später bei mehreren Sprachen, Fachwortschatz, Phrasen, Satzkarten, Grammatikmustern oder Aussprachetraining auseinanderfällt.

## 4. Dokumentationsprinzipien für SASD

Die Dokumentation sollte in kleinen, nummerierten Markdown-Dateien gepflegt werden. Jede Datei sollte einen klaren Zweck haben. Große Sammeldokumente werden schnell unübersichtlich.

Empfohlene Struktur im Repository:

```text
docs/
  000_Dokumentationslandkarte.md
  010_Architekturuebersicht.md
  020_Domaenenmodell.md
  030_Datenbankdesign_SQLite.md
  031_Mehrsprachigkeitsmodell.md
  032_Migrationen_und_Schemaversionierung.md
  040_Lernwissenschaftliches_Modell.md
  050_Content_Import_Annotationen.md
  060_SRS_Review_Design.md
  070_UI_UX_Informationsarchitektur.md
  080_Datenschutz_Sicherheit_Backup.md
  090_Teststrategie_Qualitaet.md
  100_Roadmap_Meilensteine.md
  110_Offene_Fragen_und_Decision_Log.md
```

## 5. Was bewusst noch nicht dokumentiert ist

Für spätere Versionen können weitere Dokumente sinnvoll werden:

- KI-Adapter-Konzept für Übersetzung, Erklärung, Konversation und Fehleranalyse.
- Audio- und Ausspracheanalyse-Konzept.
- CEFR-Kompetenzmodell im Detail.
- Mobile-/Synchronisationskonzept.
- Plugin-/Importadapter-Architektur.
- Lizenz- und Content-Rechte-Konzept.
- Benutzerhandbuch.
- Entwicklerhandbuch.
- Administrationshandbuch, falls später Team-/Schulbetrieb entsteht.

Diese Unterlagen sollten erst entstehen, wenn der Kern stabil genug ist. Für V1 wäre es gefährlich, zu viele Zukunftsthemen in die Implementierung zu ziehen.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 010_Architekturuebersicht.md -->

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


---

<!-- Datei: 020_Domaenenmodell.md -->

# Domänenmodell

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Zweck

Dieses Dokument beschreibt die zentralen fachlichen Begriffe der App. Es ist bewusst unabhängig von Tabellen, Klassen oder UI-Elementen formuliert. Das Domänenmodell soll verhindern, dass Begriffe wie „Vokabel“, „Karte“, „Übersetzung“ und „Annotation“ vermischt werden.

## 2. Zentrale Domänenbegriffe

### 2.1 Language

Eine Sprache oder Sprachvariante, in der Inhalte gelesen, gelernt oder erklärt werden. Beispiele:

- Deutsch `de-DE`,
- Englisch `en-US`,
- Britisches Englisch `en-GB`,
- Französisch `fr-FR`,
- Japanisch `ja-JP`.

Eine Sprache besitzt nicht nur einen Namen, sondern auch Eigenschaften:

- Schreibrichtung,
- Schriftsystem,
- optionale Romanisierung,
- Worttrennungslogik,
- Sortierreihenfolge,
- ggf. Tokenisierungsschwierigkeiten.

### 2.2 Learning Profile

Ein Lernprofil beschreibt, welche Sprache ein Nutzer lernt und welche Ausgangssprache für Erklärungen bevorzugt wird.

Beispiele:

- Muttersprache Deutsch, Zielsprache Englisch.
- Muttersprache Deutsch, Zielsprache Französisch.
- Ausgangssprache Englisch, Zielsprache Japanisch.

Wichtig: Ein Nutzer kann mehrere Lernprofile besitzen.

### 2.3 Content Item

Ein Content Item ist ein importierter oder erstellter Inhalt:

- Text,
- Artikel,
- Notiz,
- PDF-Extrakt,
- HTML-Seite,
- RSS-Artikel,
- Transkript,
- wissenschaftlicher Abstract,
- technischer Blogbeitrag.

Ein Content Item hat Metadaten:

- Titel,
- Quelle,
- Autor,
- Datum,
- Sprache,
- Importzeitpunkt,
- Lizenz-/Rechtehinweis,
- Schwierigkeitsgrad,
- Thema,
- Tags.

### 2.4 Text Segment

Ein Text Segment ist ein Abschnitt innerhalb eines Content Items. Je nach Segmentierungsstufe kann das sein:

- Überschrift,
- Absatz,
- Satz,
- Listenpunkt,
- Bildunterschrift,
- Tabellenzelle.

Segmentierung ist wichtig, damit Annotationen und Lernobjekte stabil bleiben, auch wenn ein Inhalt später anders dargestellt wird.

### 2.5 Text Span

Ein Text Span ist eine konkrete Zeichen- oder Token-Spanne in einem Segment. Beispiel:

> The **testing effect** improves long-term retention.

Der Ausdruck `testing effect` wäre ein Text Span. Annotationen beziehen sich idealerweise auf stabile Segment- und Span-Informationen, nicht nur auf frei gespeicherten Text.

### 2.6 Lexical Entry

Ein Lexical Entry beschreibt eine lexikalische Einheit, also z. B.:

- Wort,
- Lemma,
- Mehrwortausdruck,
- Fachbegriff,
- idiomatische Wendung,
- Phrasal Verb,
- Kollokation.

Beispiele:

- `retain`,
- `retention`,
- `spaced repetition`,
- `evidence-based learning`,
- `take into account`.

### 2.7 Word Form

Eine Word Form ist eine konkrete flektierte oder geschriebene Form eines Lexical Entry.

Beispiel:

- Lemma: `retain`
- Formen: `retain`, `retains`, `retained`, `retaining`

Für V1 muss keine vollständige Morphologie eingebaut werden. Aber das Datenmodell sollte die Unterscheidung zwischen Wortform und Lemma zulassen.

### 2.8 Sense / Bedeutung

Ein Wort kann mehrere Bedeutungen haben. Ein Sense beschreibt eine konkrete Bedeutung in einem Kontext.

Beispiel `retention`:

- Behalten im Gedächtnis,
- Mitarbeiterbindung,
- Zurückhaltung eines Stoffes,
- Wasserrückhalt.

Eine wissenschaftliche App sollte kontextabhängige Bedeutungen unterstützen, sonst entstehen schlechte Lernkarten.

### 2.9 Translation

Eine Translation ist eine Übersetzung oder Erklärung einer Bedeutung in einer anderen Sprache. Sie kann sein:

- einfache Übersetzung,
- Umschreibung,
- fachliche Definition,
- Beispielübersetzung,
- kontextgebundene Erklärung.

Eine Translation gehört fachlich eher zu einem Sense als blind zu einer Wortform.

### 2.10 Annotation

Eine Annotation ist eine Nutzer- oder Systemmarkierung an einem Inhalt. Sie kann enthalten:

- Markierungstyp,
- Notiz,
- Unsicherheit,
- Übersetzung,
- Grammatikhinweis,
- Quelle,
- Priorität,
- späterer Review-Wunsch,
- Verknüpfung zu einem Lexical Entry.

Annotationen sind nicht automatisch Lernkarten. Sie sind erst einmal Arbeitsspuren im Text.

### 2.11 Learning Object

Ein Learning Object beschreibt, was tatsächlich gelernt werden soll. Es kann aus einer Annotation entstehen, aber auch manuell angelegt werden.

Typen:

- Vokabel,
- Ausdruck,
- Satz,
- Lückentext,
- Grammatikmuster,
- Ausspracheelement,
- Schreibformulierung,
- Fachdefinition,
- Lesestrategie.

### 2.12 Review Card

Eine Review Card ist eine konkrete Übung, die aus einem Learning Object abgeleitet wird.

Beispiele:

- Zielsprache → Bedeutung,
- Bedeutung → Zielsprache,
- Lückentext,
- Satzverständnis,
- Definition zu Begriff,
- Begriff zu Definition,
- Aussprache nachsprechen,
- Grammatikmuster erkennen.

Ein Learning Object kann mehrere Review Cards haben.

### 2.13 Review State

Der Review State speichert den Lernzustand einer Karte:

- nächstes Fälligkeitsdatum,
- Intervall,
- Leichtigkeitswert,
- Anzahl Wiederholungen,
- Anzahl Fehler,
- letzte Bewertung,
- letzte Review-Zeit.

Wichtig: Der Review State hängt an einer konkreten Karte und einem Lernprofil.

### 2.14 Learning Session

Eine Learning Session fasst Lernaktivität zusammen:

- Reviews,
- Lesen,
- Annotationen,
- neue Lernobjekte,
- Reflexionsnotizen,
- Dauer,
- Ziel,
- Ergebnis.

### 2.15 Learning Journal Entry

Ein Lernjournal-Eintrag dient der Metakognition. Der Nutzer kann festhalten:

- Was war schwierig?
- Was hat funktioniert?
- Welche Strategien wurden benutzt?
- Welche Begriffe sind wichtig?
- Welche Texte waren hilfreich?
- Was soll wiederholt werden?

## 3. Vereinfachtes Mermaid-Diagramm

```mermaid
erDiagram
    LANGUAGE ||--o{ LEARNING_PROFILE : target_or_base
    LEARNING_PROFILE ||--o{ CONTENT_ITEM : uses
    CONTENT_ITEM ||--o{ TEXT_SEGMENT : contains
    TEXT_SEGMENT ||--o{ ANNOTATION : has
    ANNOTATION }o--o| LEXICAL_ENTRY : references
    LEXICAL_ENTRY ||--o{ WORD_FORM : has
    LEXICAL_ENTRY ||--o{ SENSE : has
    SENSE ||--o{ TRANSLATION : translated_by
    ANNOTATION ||--o{ LEARNING_OBJECT : may_create
    LEARNING_OBJECT ||--o{ REVIEW_CARD : creates
    REVIEW_CARD ||--o{ REVIEW_STATE : has
    LEARNING_PROFILE ||--o{ REVIEW_STATE : owns
    LEARNING_PROFILE ||--o{ LEARNING_SESSION : records
```

## 4. Wichtige Modellierungsregeln

### Regel 1: Nicht jede Markierung ist eine Vokabel

Der Nutzer kann Textstellen markieren, ohne daraus sofort eine Lernkarte zu machen. Das ist wichtig, weil wissenschaftliches Lesen viele Markierungen erzeugt, die nicht alle gelernt werden müssen.

### Regel 2: Nicht jede Vokabel ist ein Wort

Viele wichtige Einheiten sind Phrasen, Formulierungen oder Satzmuster. Deshalb muss das Modell Mehrwortausdrücke unterstützen.

### Regel 3: Eine Karte ist nicht das gleiche wie ein Lernobjekt

Ein Lernobjekt beschreibt den Lerngegenstand. Eine Karte beschreibt eine konkrete Abfrageform. Diese Trennung erlaubt später mehrere Übungsformen pro Objekt.

### Regel 4: Übersetzungen sind kontextabhängig

Fachbegriffe sind häufig nicht 1:1 übersetzbar. Eine App für wissenschaftliches Lernen muss Definitionen, Beispiele und Kontext speichern können.

### Regel 5: Mehrsprachigkeit darf nicht als zwei Spalten modelliert werden

Tabellen wie `GermanText` und `EnglishText` wären eine Sackgasse. Sprachen müssen als Daten modelliert werden, nicht als feste Spalten.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 030_Datenbankdesign_SQLite.md -->

# Datenbankdesign für SQLite

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Dieses Dokument beschreibt ein robustes relationales Datenmodell für V1. Der Fokus liegt auf einer lokalen SQLite-Datenbank, die später erweitert werden kann.

Die Datenbank muss unterstützen:

- mehrere Lernsprachen,
- mehrere Ausgangs-/Erklärungssprachen,
- Texte und importierte Inhalte,
- Annotationen,
- Wort-/Phrasenmodell,
- Lernobjekte,
- Review-Karten,
- SRS-Zustände,
- Lernjournal,
- Backups und Migrationen.

## 2. Grundsätze

### 2.1 UUIDs statt autoincrement als fachliche IDs

Für lokale Desktop-Apps reichen Autoincrement-IDs technisch aus. Für spätere Synchronisation, Exporte oder Zusammenführung von Daten sind UUIDs robuster.

Empfehlung:

- interne Primärschlüssel als `TEXT` UUID,
- `created_at` und `updated_at` als ISO-8601 UTC,
- keine fachliche Bedeutung in IDs.

### 2.2 Keine festen Sprachspalten

Nicht:

```sql
CREATE TABLE vocabulary (
  german TEXT,
  english TEXT
);
```

Sondern:

```sql
languages
lexical_entries
senses
translations
```

### 2.3 Trennung von Inhalt und Lernstatus

Ein Text, eine Annotation oder ein Lernobjekt ist nicht identisch mit dem Review-Zustand. Der Review-Zustand ist dynamisch und sollte getrennt gespeichert werden.

### 2.4 Soft Delete und Archivierung

Gerade bei Lernhistorie sollten Daten nicht still gelöscht werden. Für wichtige Entitäten sollte es geben:

- `is_archived`,
- `archived_at`,
- ggf. `deleted_at` erst später.

## 3. Kern-Tabellen

### 3.1 `app_metadata`

Speichert globale technische Informationen.

```sql
CREATE TABLE app_metadata (
    key TEXT PRIMARY KEY,
    value TEXT NOT NULL
);
```

Beispiele:

- `schema_version`,
- `created_with_app_version`,
- `last_backup_at`.

### 3.2 `languages`

Speichert Sprachen und Sprachvarianten.

```sql
CREATE TABLE languages (
    id TEXT PRIMARY KEY,
    bcp47_code TEXT NOT NULL UNIQUE,
    english_name TEXT NOT NULL,
    native_name TEXT,
    script_code TEXT,
    direction TEXT NOT NULL DEFAULT 'ltr',
    is_enabled INTEGER NOT NULL DEFAULT 1,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
```

Beispiele:

| bcp47_code | english_name | native_name | direction |
|---|---|---|---|
| `de-DE` | German | Deutsch | ltr |
| `en-US` | English | English | ltr |
| `ar-SA` | Arabic | العربية | rtl |
| `ja-JP` | Japanese | 日本語 | ltr |

### 3.3 `learning_profiles`

Ein Profil beschreibt eine konkrete Lernrichtung.

```sql
CREATE TABLE learning_profiles (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    base_language_id TEXT NOT NULL,
    target_language_id TEXT NOT NULL,
    explanation_language_id TEXT,
    is_default INTEGER NOT NULL DEFAULT 0,
    is_archived INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (base_language_id) REFERENCES languages(id),
    FOREIGN KEY (target_language_id) REFERENCES languages(id),
    FOREIGN KEY (explanation_language_id) REFERENCES languages(id)
);
```

Beispiele:

- Deutsch → Englisch
- Deutsch → Französisch
- Englisch → Japanisch

### 3.4 `content_items`

```sql
CREATE TABLE content_items (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    title TEXT NOT NULL,
    content_language_id TEXT NOT NULL,
    source_type TEXT NOT NULL,
    source_title TEXT,
    source_url TEXT,
    source_author TEXT,
    source_published_at TEXT,
    imported_at TEXT NOT NULL,
    difficulty_label TEXT,
    license_note TEXT,
    is_archived INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY (content_language_id) REFERENCES languages(id)
);
```

`source_type` kann z. B. sein:

- `manual_text`,
- `plain_text_file`,
- `html`,
- `pdf_extract`,
- `rss_article`,
- `transcript`.

### 3.5 `text_segments`

```sql
CREATE TABLE text_segments (
    id TEXT PRIMARY KEY,
    content_item_id TEXT NOT NULL,
    segment_index INTEGER NOT NULL,
    segment_type TEXT NOT NULL,
    text TEXT NOT NULL,
    normalized_text TEXT,
    char_start INTEGER,
    char_end INTEGER,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (content_item_id) REFERENCES content_items(id)
);
```

`segment_type`:

- `title`,
- `heading`,
- `paragraph`,
- `sentence`,
- `list_item`,
- `quote`.

Für V1 kann segmentweise Absatz oder Satz genügen. Später kann feinere Segmentierung ergänzt werden.

### 3.6 `annotations`

```sql
CREATE TABLE annotations (
    id TEXT PRIMARY KEY,
    content_item_id TEXT NOT NULL,
    text_segment_id TEXT NOT NULL,
    annotation_type TEXT NOT NULL,
    selected_text TEXT NOT NULL,
    char_start INTEGER NOT NULL,
    char_end INTEGER NOT NULL,
    note TEXT,
    color_label TEXT,
    priority INTEGER NOT NULL DEFAULT 0,
    lexical_entry_id TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    is_archived INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (content_item_id) REFERENCES content_items(id),
    FOREIGN KEY (text_segment_id) REFERENCES text_segments(id),
    FOREIGN KEY (lexical_entry_id) REFERENCES lexical_entries(id)
);
```

`annotation_type`:

- `unknown_word`,
- `important_term`,
- `phrase`,
- `grammar`,
- `definition`,
- `question`,
- `summary`,
- `metacognition`,
- `pronunciation`,
- `writing_style`.

### 3.7 `lexical_entries`

```sql
CREATE TABLE lexical_entries (
    id TEXT PRIMARY KEY,
    language_id TEXT NOT NULL,
    canonical_text TEXT NOT NULL,
    entry_type TEXT NOT NULL,
    part_of_speech TEXT,
    normalized_text TEXT,
    notes TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    is_archived INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (language_id) REFERENCES languages(id)
);
```

`entry_type`:

- `word`,
- `phrase`,
- `idiom`,
- `collocation`,
- `technical_term`,
- `grammar_pattern`.

### 3.8 `word_forms`

```sql
CREATE TABLE word_forms (
    id TEXT PRIMARY KEY,
    lexical_entry_id TEXT NOT NULL,
    form_text TEXT NOT NULL,
    normalized_text TEXT,
    form_type TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (lexical_entry_id) REFERENCES lexical_entries(id)
);
```

`form_type` kann später Morphologie aufnehmen:

- `plural`,
- `past`,
- `participle`,
- `inflected`,
- `romanized`,
- `variant`.

### 3.9 `senses`

```sql
CREATE TABLE senses (
    id TEXT PRIMARY KEY,
    lexical_entry_id TEXT NOT NULL,
    sense_index INTEGER NOT NULL,
    definition_text TEXT,
    domain_label TEXT,
    register_label TEXT,
    example_text TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (lexical_entry_id) REFERENCES lexical_entries(id)
);
```

`domain_label`:

- `general`,
- `science`,
- `medicine`,
- `computer_science`,
- `law`,
- `business`,
- `biology`,
- `mathematics`.

### 3.10 `translations`

```sql
CREATE TABLE translations (
    id TEXT PRIMARY KEY,
    sense_id TEXT NOT NULL,
    target_language_id TEXT NOT NULL,
    translation_text TEXT NOT NULL,
    explanation_text TEXT,
    confidence_label TEXT,
    source_label TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (sense_id) REFERENCES senses(id),
    FOREIGN KEY (target_language_id) REFERENCES languages(id)
);
```

`source_label` kann sein:

- `user`,
- `dictionary`,
- `ai_suggestion`,
- `manual_import`,
- `teacher`.

### 3.11 `learning_objects`

```sql
CREATE TABLE learning_objects (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    source_annotation_id TEXT,
    lexical_entry_id TEXT,
    learning_object_type TEXT NOT NULL,
    title TEXT NOT NULL,
    prompt_text TEXT,
    answer_text TEXT,
    context_text TEXT,
    explanation_text TEXT,
    difficulty_label TEXT,
    competency_area TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    is_archived INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY (source_annotation_id) REFERENCES annotations(id),
    FOREIGN KEY (lexical_entry_id) REFERENCES lexical_entries(id)
);
```

`competency_area`:

- `reading`,
- `listening`,
- `speaking`,
- `writing`,
- `grammar`,
- `vocabulary`,
- `metacognition`.

### 3.12 `review_cards`

```sql
CREATE TABLE review_cards (
    id TEXT PRIMARY KEY,
    learning_object_id TEXT NOT NULL,
    card_type TEXT NOT NULL,
    front_text TEXT NOT NULL,
    back_text TEXT NOT NULL,
    hint_text TEXT,
    example_text TEXT,
    is_active INTEGER NOT NULL DEFAULT 1,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (learning_object_id) REFERENCES learning_objects(id)
);
```

`card_type`:

- `recognition`,
- `production`,
- `cloze`,
- `definition_to_term`,
- `term_to_definition`,
- `sentence_translation`,
- `grammar_recognition`,
- `pronunciation_prompt`.

### 3.13 `review_states`

```sql
CREATE TABLE review_states (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    review_card_id TEXT NOT NULL,
    due_at TEXT NOT NULL,
    interval_days REAL NOT NULL DEFAULT 0,
    ease_factor REAL NOT NULL DEFAULT 2.5,
    repetition_count INTEGER NOT NULL DEFAULT 0,
    lapse_count INTEGER NOT NULL DEFAULT 0,
    last_reviewed_at TEXT,
    last_rating TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    UNIQUE (learning_profile_id, review_card_id),
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY (review_card_id) REFERENCES review_cards(id)
);
```

### 3.14 `review_logs`

```sql
CREATE TABLE review_logs (
    id TEXT PRIMARY KEY,
    review_state_id TEXT NOT NULL,
    reviewed_at TEXT NOT NULL,
    rating TEXT NOT NULL,
    response_time_ms INTEGER,
    previous_due_at TEXT,
    next_due_at TEXT NOT NULL,
    previous_interval_days REAL,
    next_interval_days REAL NOT NULL,
    note TEXT,
    FOREIGN KEY (review_state_id) REFERENCES review_states(id)
);
```

`rating`:

- `again`,
- `hard`,
- `good`,
- `easy`.

### 3.15 `learning_sessions`

```sql
CREATE TABLE learning_sessions (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    session_type TEXT NOT NULL,
    started_at TEXT NOT NULL,
    ended_at TEXT,
    duration_seconds INTEGER,
    summary_text TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id)
);
```

### 3.16 `learning_journal_entries`

```sql
CREATE TABLE learning_journal_entries (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    content_item_id TEXT,
    session_id TEXT,
    title TEXT NOT NULL,
    body TEXT NOT NULL,
    mood_label TEXT,
    difficulty_label TEXT,
    strategy_label TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY (content_item_id) REFERENCES content_items(id),
    FOREIGN KEY (session_id) REFERENCES learning_sessions(id)
);
```

### 3.17 `tags` und Zuordnungstabellen

Tags sollten generisch modelliert werden:

```sql
CREATE TABLE tags (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL UNIQUE,
    color_label TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
```

Beispiel-Zuordnungstabellen:

```sql
CREATE TABLE content_item_tags (
    content_item_id TEXT NOT NULL,
    tag_id TEXT NOT NULL,
    PRIMARY KEY (content_item_id, tag_id),
    FOREIGN KEY (content_item_id) REFERENCES content_items(id),
    FOREIGN KEY (tag_id) REFERENCES tags(id)
);

CREATE TABLE learning_object_tags (
    learning_object_id TEXT NOT NULL,
    tag_id TEXT NOT NULL,
    PRIMARY KEY (learning_object_id, tag_id),
    FOREIGN KEY (learning_object_id) REFERENCES learning_objects(id),
    FOREIGN KEY (tag_id) REFERENCES tags(id)
);
```

## 4. Indizes

Wichtige Indizes:

```sql
CREATE INDEX idx_content_items_profile ON content_items(learning_profile_id);
CREATE INDEX idx_text_segments_content ON text_segments(content_item_id, segment_index);
CREATE INDEX idx_annotations_segment ON annotations(text_segment_id);
CREATE INDEX idx_annotations_lexical_entry ON annotations(lexical_entry_id);
CREATE INDEX idx_lexical_entries_language_text ON lexical_entries(language_id, normalized_text);
CREATE INDEX idx_review_states_due ON review_states(learning_profile_id, due_at);
CREATE INDEX idx_review_logs_reviewed_at ON review_logs(reviewed_at);
```

## 5. Full-Text-Search

Für V1 kann normale Suche genügen. Für V1.1 oder V2 ist SQLite FTS5 sinnvoll:

```sql
CREATE VIRTUAL TABLE content_segments_fts USING fts5(
    text,
    content_item_id UNINDEXED,
    text_segment_id UNINDEXED
);
```

Wichtig: Für Sprachen ohne Leerzeichen, z. B. Chinesisch oder Japanisch, reicht der Standard-Tokenizer nicht. Das sollte dokumentiert, aber nicht sofort gelöst werden.

## 6. Risiken

| Risiko | Gegenmaßnahme |
|---|---|
| Zu einfaches Vokabelmodell | Lexical Entry, Sense, Translation und Learning Object trennen |
| Mehrsprachigkeit wird zu spät berücksichtigt | Sprachen von Anfang an als Daten modellieren |
| SRS-Daten verlieren Historie | `review_logs` immer speichern |
| Importierte Texte ändern sich | Content Items als Momentaufnahme speichern |
| Annotationen brechen bei Textänderung | V1: importierte Texte nicht still verändern |
| Datenbankmigrationen zerstören Nutzerdaten | Migrationsstrategie und Backup vor Migration |
| Suche funktioniert schlecht für CJK-Sprachen | Tokenizer-Thema als spätere technische Aufgabe dokumentieren |

## 7. V1-Minimalschema

Für einen wirklich kleinen ersten Meilenstein könnten folgende Tabellen genügen:

- `app_metadata`
- `languages`
- `learning_profiles`
- `content_items`
- `text_segments`
- `annotations`
- `learning_objects`
- `review_cards`
- `review_states`
- `review_logs`
- `learning_journal_entries`
- `tags`

`lexical_entries`, `senses`, `translations` und `word_forms` sollten dennoch früh eingeplant werden, weil sie die spätere Mehrsprachigkeit stark beeinflussen. Wenn sie nicht in Milestone 1 implementiert werden, sollte die Architektur trotzdem darauf vorbereitet sein.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 031_Mehrsprachigkeitsmodell.md -->

# Mehrsprachigkeitsmodell

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Dieses Dokument beschreibt, wie die App beliebige und mehrere Sprachen unterstützen soll. Das ist ein Kernpunkt, weil die App nicht auf Deutsch-Englisch reduziert werden darf.

Eine robuste Sprachlern-App muss unterscheiden zwischen:

- Nutzersprache,
- Erklärungssprache,
- Zielsprache,
- Content-Sprache,
- Übersetzungssprache,
- Schriftsystem,
- Sprachvariante,
- Lernrichtung.

## 2. Warum einfache Sprachpaare nicht reichen

Viele einfache Vokabeltrainer arbeiten nach dem Muster:

```text
Deutsch <-> Englisch
```

Das reicht nicht für eine wissenschaftliche App. Beispiele:

1. Ein deutscher Nutzer liest englische Fachartikel.
2. Derselbe Nutzer lernt später Französisch.
3. Er möchte japanische Texte lesen, aber Erklärungen auf Englisch erhalten.
4. Ein Fachbegriff kann in Deutsch anders erklärt werden als in Englisch.
5. Ein englisches Wort hat unterschiedliche Bedeutungen in Medizin, Informatik und Alltagssprache.
6. Ein Text kann Zielsprache Englisch sein, enthält aber lateinische Fachbegriffe.
7. Eine Karte kann von Deutsch nach Englisch oder von Englisch nach Deutsch abgefragt werden.
8. Eine Ausspracheübung benötigt Audio und ggf. IPA oder Romanisierung.

## 3. Sprachcodes

Empfehlung: Verwendung von **BCP-47-Sprachcodes** als fachliche Referenz.

Beispiele:

| Code | Bedeutung |
|---|---|
| `de-DE` | Deutsch, Deutschland |
| `de-AT` | Deutsch, Österreich |
| `en-US` | Englisch, USA |
| `en-GB` | Englisch, Großbritannien |
| `fr-FR` | Französisch, Frankreich |
| `es-ES` | Spanisch, Spanien |
| `pt-BR` | Portugiesisch, Brasilien |
| `ja-JP` | Japanisch, Japan |
| `zh-Hans-CN` | Chinesisch vereinfacht, China |
| `zh-Hant-TW` | Chinesisch traditionell, Taiwan |

Für die Datenbank sollte der Code als Text gespeichert werden, aber zusätzlich eine interne `language_id` verwendet werden.

## 4. Learning Profile statt globales Sprachpaar

Die App sollte nicht eine globale Zielsprache haben. Stattdessen gibt es Lernprofile.

Beispiel:

```text
Profil 1:
  Name: Englisch für Wissenschaft und IT
  Basissprache: Deutsch
  Zielsprache: Englisch
  Erklärungssprache: Deutsch

Profil 2:
  Name: Französisch Grundlagen
  Basissprache: Deutsch
  Zielsprache: Französisch
  Erklärungssprache: Deutsch

Profil 3:
  Name: Japanese Reading
  Basissprache: Deutsch
  Zielsprache: Japanisch
  Erklärungssprache: Englisch
```

Ein Content Item gehört in V1 zu einem Lernprofil. Später könnte ein Content Item profilübergreifend wiederverwendet werden.

## 5. Spracheigenschaften

Eine Sprache benötigt technische Eigenschaften:

| Eigenschaft | Bedeutung |
|---|---|
| `bcp47_code` | stabiler Sprach-/Locale-Code |
| `native_name` | Anzeige in Originalsprache |
| `english_name` | technische Anzeige |
| `script_code` | z. B. Latin, Cyrl, Arab, Hans, Hant |
| `direction` | `ltr` oder `rtl` |
| `supports_word_spacing` | spätere Hilfe für Tokenisierung |
| `default_voice` | später für TTS |
| `default_dictionary` | später für Wörterbuchadapter |
| `default_tokenizer` | später für CJK/Morphologie |

Für V1 müssen nicht alle Felder umgesetzt werden, aber sie sollten architektonisch mitgedacht werden.

## 6. Schreibsysteme und Romanisierung

Sprachen wie Japanisch, Chinesisch, Koreanisch, Arabisch oder Russisch benötigen Zusatzinformationen:

- Originalschrift,
- Romanisierung,
- Aussprache,
- ggf. Furigana/Ruby-Text,
- ggf. IPA,
- Transkription.

Ein Modell könnte später ergänzen:

```text
lexical_entry
  canonical_text: 学習
  romanized_text: gakushū
  pronunciation_hint: ...
  script_code: Jpan
```

Für V1 sollte zumindest vermieden werden, dass das Datenmodell nur lateinische Schrift annimmt.

## 7. Rechts-nach-links-Sprachen

Arabisch, Hebräisch und andere Sprachen benötigen RTL-Unterstützung. Das betrifft:

- Textanzeige,
- Auswahlbereiche,
- Markierungen,
- Cursorpositionen,
- gemischte Texte,
- Export.

V1 kann RTL-Sprachen als „nicht vollständig getestet“ markieren. Aber das Datenmodell sollte `direction` enthalten, damit spätere Unterstützung möglich bleibt.

## 8. Tokenisierung

Englisch und Deutsch können grob nach Leerzeichen segmentiert werden. Für viele Sprachen reicht das nicht:

| Sprache | Problem |
|---|---|
| Japanisch | keine Leerzeichen zwischen Wörtern |
| Chinesisch | Segmentierung nötig |
| Thai | besondere Segmentierung |
| Deutsch | Komposita |
| Arabisch | Klitika und Schriftvarianten |
| Finnisch/Türkisch | starke Agglutination |

Für V1 sollte die App einfache manuelle Markierung unterstützen. Automatische Tokenisierung kann später ergänzt werden.

## 9. Mehrsprachige Bedeutungen

Eine Bedeutung ist nicht einfach eine Übersetzung. Beispiel:

```text
retention
  Sense 1: Gedächtnis / Behalten
  Sense 2: Mitarbeiterbindung
  Sense 3: Stoffrückhaltung
```

Jeder Sense kann Übersetzungen in mehreren Erklärungssprachen haben:

```text
Sense: retention as memory retention
  German: Behalten, Erinnerungsleistung
  French: rétention mnésique
  English explanation: ability to keep information in memory
```

Damit wird die App langfristig fachsprachlich belastbar.

## 10. Lernrichtungen

Eine Karte kann unterschiedliche Richtungen haben:

- Zielsprache → Bedeutung,
- Bedeutung → Zielsprache,
- Zielsprache → Basissprache,
- Basissprache → Zielsprache,
- Definition → Begriff,
- Begriff → Definition,
- Satz → Lücke,
- Audio → Text,
- Text → Aussprache.

Deshalb sollte `card_type` und ggf. später `prompt_language_id` / `answer_language_id` ergänzt werden.

Für V1 kann dies im Kartentyp und Textfeld vereinfacht werden. Später sollte eine strengere Modellierung erfolgen.

## 11. Mehrere Sprachen gleichzeitig lernen

Ein Nutzer kann mehrere Sprachen parallel lernen. Konsequenzen:

- Review-Queue muss nach Lernprofil filterbar sein.
- Dashboard muss Gesamt- und Profilfortschritt zeigen.
- Tags können profilübergreifend oder profilbezogen sein.
- Inhalte dürfen nicht versehentlich in falsche Profile importiert werden.
- SRS-Zustände dürfen nicht über Sprachen vermischt werden.

## 12. Empfehlungen für V1

Für V1 sollte umgesetzt werden:

- `languages`-Tabelle mit BCP-47-Code.
- `learning_profiles` mit Basis-, Ziel- und Erklärungssprache.
- Content Items mit Content-Sprache.
- Lernobjekte und Review States pro Lernprofil.
- Unicode durchgängig.
- Keine Tabellen mit festen Sprachspalten.
- Manuelle Markierung statt komplexer Tokenisierung.
- Export mit Sprachmetadaten.

Nicht zwingend in V1:

- automatische Morphologie,
- CJK-Tokenizer,
- IPA,
- Aussprachebewertung,
- automatische CEFR-Bewertung,
- Mehrnutzerbetrieb,
- perfekte RTL-Unterstützung.

## 13. Zentrale Regel

Die wichtigste Regel lautet:

> Sprachen sind Daten und Konfiguration, keine fest eingebauten Spalten, UI-Texte oder Annahmen im Code.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 032_Migrationen_und_Schemaversionierung.md -->

# Migrationen und Schemaversionierung

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Die App wird sich entwickeln. Gerade die Datenbank wird in den ersten Versionen häufig angepasst werden. Deshalb muss von Anfang an dokumentiert werden, wie Schemaänderungen vorgenommen werden.

Ohne Migrationsstrategie entsteht schnell ein gefährlicher Zustand:

- Testdaten funktionieren,
- echte Nutzerdaten gehen bei Updates verloren,
- Tabellen werden manuell verändert,
- Entwickler wissen nicht mehr, welche Version aktiv ist,
- Backups sind nicht kompatibel.

## 2. Grundprinzip

Jede Änderung an der Datenbankstruktur erfolgt über eine nummerierte Migration. Die App prüft beim Start die aktuelle Schema-Version und führt notwendige Migrationen in Reihenfolge aus.

## 3. Schema-Version

Die aktuelle Version wird in `app_metadata` gespeichert:

```sql
INSERT INTO app_metadata (key, value)
VALUES ('schema_version', '1');
```

## 4. Migrationsdateien

Empfohlene Struktur:

```text
src/Sasd.LanguageLearning.Infrastructure/Database/Migrations/
  001_InitialSchema.sql
  002_AddLexicalEntries.sql
  003_AddReviewLogs.sql
  004_AddFtsSearch.sql
```

Zusätzlich kann eine C#-Migrationsklasse verwendet werden, falls komplexe Datenumformungen nötig sind.

## 5. Migrationsregeln

### Regel 1: Migrationen sind unveränderlich

Eine bereits ausgeführte Migration darf nicht nachträglich geändert werden. Wenn etwas falsch war, wird eine neue Migration erstellt.

### Regel 2: Vor Migration Backup erstellen

Bei produktiven Nutzerdaten sollte vor jeder Schemaänderung ein Backup der Datenbank erstellt werden.

### Regel 3: Migrationen müssen getestet werden

Tests sollten mindestens prüfen:

- neue leere Datenbank wird korrekt erstellt,
- ältere Beispiel-Datenbank wird korrekt migriert,
- Daten bleiben erhalten,
- App erkennt ungültige Schema-Versionen.

### Regel 4: Keine stillen Datenverluste

Spalten dürfen nicht einfach entfernt werden, ohne Daten vorher zu sichern oder zu transformieren.

### Regel 5: Migrationen müssen idempotent gedacht werden

Eine Migration sollte nicht mehrfach ausgeführt werden. Das Migrationssystem muss zuverlässig speichern, welche Version erreicht wurde.

## 6. Migrationslog

Zusätzlich zur `schema_version` kann eine Tabelle `schema_migrations` geführt werden:

```sql
CREATE TABLE schema_migrations (
    version INTEGER PRIMARY KEY,
    name TEXT NOT NULL,
    applied_at TEXT NOT NULL,
    checksum TEXT
);
```

Das erlaubt bessere Diagnose bei Problemen.

## 7. Backup-Strategie vor Migration

Vor Migration:

1. Datenbank schließen bzw. Schreibzugriffe stoppen.
2. Datei kopieren nach:
   ```text
   backups/pre-migration/YYYY-MM-DDTHHMMSS_language-learning.sqlite
   ```
3. Migration ausführen.
4. Integritätsprüfung ausführen.
5. Bei Fehler: Datenbank aus Backup wiederherstellen oder Nutzer informieren.

## 8. SQLite-spezifische Hinweise

SQLite unterstützt viele `ALTER TABLE`-Operationen inzwischen besser als früher, dennoch bleiben manche Änderungen aufwendiger.

Typische sichere Änderungen:

- neue Tabelle anlegen,
- neue Spalte hinzufügen,
- Index hinzufügen.

Vorsicht bei:

- Spalte umbenennen,
- Spalte entfernen,
- Constraints ändern,
- Datentypsemantik ändern,
- große Datenumformungen.

## 9. Versionierte Testdatenbanken

Für Tests sollten Beispiel-Datenbanken gepflegt werden:

```text
tests/TestData/Databases/
  schema_v1_empty.sqlite
  schema_v1_with_sample_data.sqlite
  schema_v2_with_reviews.sqlite
```

Damit kann geprüft werden, ob Migrationen reale Daten nicht beschädigen.

## 10. Semantische Versionierung der App

Die App-Version und die Datenbankversion sind nicht identisch.

Beispiel:

```text
App Version: 0.3.0
Database Schema: 4
```

Eine App-Version kann mehrere Migrationen enthalten.

## 11. Empfohlene Migrationsphasen

| Schema | Inhalt |
|---:|---|
| 1 | Basis: Sprachen, Lernprofile, Inhalte, Segmente |
| 2 | Annotationen, Tags |
| 3 | Lernobjekte, Review Cards, Review States |
| 4 | Review Logs, Sessions, Journal |
| 5 | Lexical Entries, Senses, Translations |
| 6 | Full-Text Search |
| 7 | Audio-/Aussprachemetadaten |
| 8 | KI-Adapter-Metadaten |

## 12. Akzeptanzkriterien

Eine Migration gilt als akzeptiert, wenn:

- sie auf einer leeren Datenbank erfolgreich läuft,
- sie auf einer alten Datenbank mit Beispieldaten erfolgreich läuft,
- alle bestehenden Daten erhalten bleiben,
- die neue Schema-Version korrekt gespeichert wird,
- ein Test fehlschlägt, falls eine Migration ausgelassen wurde,
- vor riskanten Migrationen ein Backup erstellt wird.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 040_Lernwissenschaftliches_Modell.md -->

# Lernwissenschaftliches Modell

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Die App soll wissenschaftliches Lernen nicht nur behaupten, sondern funktional unterstützen. Das bedeutet: Lernmethoden werden im Produkt sichtbar und technisch umgesetzt.

Für V1 sind besonders relevant:

- Spaced Repetition,
- Retrieval Practice,
- Interleaving,
- Elaborative Encoding,
- Dual Coding,
- Metakognition,
- Selbstregulation,
- Lernen mit echten Kontexten,
- kompetenzorientierte Reflexion.

## 2. Spaced Repetition

Spaced Repetition bedeutet, dass Wiederholungen über die Zeit verteilt werden. Die App plant Karten so, dass schwierige Karten häufiger und leichte Karten seltener erscheinen.

Technische Umsetzung:

- jede Review Card hat einen Review State,
- der Review State enthält `due_at`, `interval_days`, `ease_factor`,
- Nutzer bewertet Antworten mit `again`, `hard`, `good`, `easy`,
- Scheduler berechnet nächste Fälligkeit.

V1 sollte nicht versuchen, perfekt zu sein. Wichtig ist eine verständliche, stabile und testbare Wiederholungsplanung.

## 3. Retrieval Practice

Retrieval Practice bedeutet, Informationen aktiv aus dem Gedächtnis abzurufen, statt sie nur erneut zu lesen. Deshalb sollte die App nicht nur Listen anzeigen, sondern Abfragen erzeugen.

Beispiele:

- Was bedeutet `retention` im Kontext dieses Satzes?
- Ergänze den fehlenden Begriff.
- Formuliere den Satz in der Zielsprache.
- Welche Definition passt zu diesem Fachbegriff?
- Erkläre den Begriff in eigenen Worten.

## 4. Interleaving

Interleaving bedeutet, verschiedene Aufgaben- oder Themenarten zu mischen. Das kann langfristig zu stabilerem Lernen führen als blockweises Pauken.

Umsetzungsideen:

- Review-Sessions mischen Vokabeln, Sätze, Grammatik und Begriffe.
- Nutzer kann dennoch filtern, wenn gezieltes Üben nötig ist.
- Statistiken zeigen, welche Kompetenzbereiche zu kurz kommen.

## 5. Elaborative Encoding

Elaborative Encoding bedeutet, neue Information mit Bedeutung, Beispielen und Vorwissen zu verknüpfen.

Umsetzung:

- Lernobjekte können Kontext, Definition, Beispiel und Notiz enthalten.
- Nutzer kann eigene Merksätze ergänzen.
- Fachbegriffe werden mit Quellenstellen verknüpft.
- Die App erzeugt nicht nur Wortpaare, sondern kontextreiche Karten.

## 6. Dual Coding

Dual Coding kombiniert sprachliche und visuelle Informationen. Für V1 ist das nur begrenzt nötig, aber vorbereitet werden sollte:

- Bilder zu Lernobjekten,
- Diagramme aus wissenschaftlichen Texten,
- Hervorhebungen im Reader,
- später Audio und Aussprache.

## 7. Metakognition

Metakognition ist ein Kernbestandteil des „Scientific“-Anspruchs. Der Nutzer soll über sein Lernen nachdenken können.

Funktionen:

- Lernjournal,
- Reflexionsfragen nach Sessions,
- Markierung „unsicher“,
- Notizen zu Strategien,
- Statistik schwieriger Karten,
- Hinweise auf Überlastung oder einseitiges Lernen.

Beispiel-Fragen nach einer Session:

- Was war heute schwierig?
- Welche Begriffe muss ich in echtem Kontext wiedersehen?
- Habe ich nur erkannt oder auch aktiv produziert?
- Welche Lernstrategie hat geholfen?
- Welche Textquelle war besonders nützlich?

## 8. Lernen mit echten Kontexten

Die App sollte nicht primär künstliche Beispielsätze verwenden. Der Scientific Reader ermöglicht Lernen aus echten Texten:

- Artikel,
- Fachtexte,
- Dokumentationen,
- Abstracts,
- technische Blogposts,
- Kursmaterial,
- Transkripte.

Vorteil:

- Wörter erscheinen im echten Kontext.
- Fachsprache wird realistisch gelernt.
- Lesekompetenz wächst mit.
- Annotationen bleiben an Quellen gebunden.

## 9. Kompetenzbereiche

Die App sollte Lernobjekte Kompetenzbereichen zuordnen:

| Bereich | Bedeutung |
|---|---|
| Reading | Lesen und Textverständnis |
| Listening | Hörverständnis |
| Speaking | Sprechen und Aussprache |
| Writing | Schreiben und Formulieren |
| Vocabulary | Wortschatz |
| Grammar | Grammatikmuster |
| Academic Language | Wissenschafts- und Fachsprache |
| Metacognition | Lernreflexion und Strategien |

V1 kann mit Reading, Vocabulary, Grammar und Metacognition beginnen.

## 10. Wissenschaftliche Lernmodi

### 10.1 Reader Mode

Der Nutzer liest einen Text und markiert relevante Stellen.

### 10.2 Extraction Mode

Aus Markierungen werden Lernobjekte erzeugt.

### 10.3 Review Mode

Lernobjekte werden aktiv abgefragt.

### 10.4 Reflection Mode

Der Nutzer dokumentiert Schwierigkeiten und Strategien.

### 10.5 Analysis Mode

Die App zeigt Lernstatistiken und offene Schwachstellen.

## 11. Akzeptanzkriterien für „Scientific“

Die App erfüllt den Scientific-Anspruch in V1, wenn:

- Lernkarten aus echten Kontexten entstehen können,
- Wiederholungen zeitlich geplant werden,
- aktive Abfragen statt nur passivem Lesen stattfinden,
- Lernobjekte mit Quellenstellen verbunden sind,
- Nutzer eigene Reflexionsnotizen speichern kann,
- Fortschritt und Schwierigkeiten sichtbar werden,
- die App mehrere Kompetenzbereiche kennt,
- die Architektur spätere Forschung/Analyse nicht blockiert.

## 12. Nicht-Ziele für V1

Nicht erforderlich für V1:

- empirischer Wirksamkeitsnachweis,
- adaptive KI-Lernpfade,
- automatische CEFR-Einstufung,
- medizinisch/neuropsychologisch exakte Lernmodellierung,
- perfekte Aussprachebewertung,
- Zertifikatsprüfung.

Die App soll evidenzbasierte Lernprinzipien pragmatisch unterstützen, ohne wissenschaftliche Übertreibung.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 050_Content_Import_Annotationen.md -->

# Content Import und Annotationen

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Die App soll Sprache aus echten Quellen lernbar machen. Deshalb ist der Import von Inhalten und die Annotation im Reader ein zentraler Bestandteil.

Für V1 sollte der Fokus auf stabilen, einfachen Importwegen liegen:

- manueller Text,
- `.txt`-Dateien,
- kopierte Artikeltexte,
- einfache Metadaten.

Spätere Versionen können HTML, RSS, PDF, EPUB, Audio-/Video-Transkripte und Webseiten ergänzen.

## 2. Content-Pipeline

Empfohlener Ablauf:

```text
Quelle auswählen
  -> Rohinhalt lesen
  -> Metadaten erfassen
  -> Sprache/Lernprofil zuordnen
  -> Text normalisieren
  -> Segmente erzeugen
  -> Content Item speichern
  -> Reader öffnen
```

## 3. Importtypen

### 3.1 Manueller Text

Der Nutzer fügt Text in ein Dialogfenster ein. Pflichtfelder:

- Titel,
- Zielsprache,
- Lernprofil,
- Text.

Optionale Felder:

- Quelle,
- Autor,
- URL,
- Tags,
- Notiz,
- Schwierigkeit.

### 3.2 Textdatei

Die App importiert `.txt`-Dateien. Wichtig:

- Encoding erkennen oder UTF-8 voraussetzen,
- Zeilenumbrüche sinnvoll behandeln,
- leere Zeilen als Absatzgrenzen verwenden,
- Originaldateiname als Quelle speichern.

### 3.3 HTML / Webartikel später

Für spätere Versionen:

- HTML bereinigen,
- Hauptinhalt extrahieren,
- Werbung/Navigation entfernen,
- Quelle und URL speichern,
- Lizenzhinweise beachten.

### 3.4 PDF später

PDF ist schwierig, weil Textfluss, Silbentrennung, Spalten und Fußnoten Probleme verursachen. PDF sollte nicht in V1 erzwungen werden.

### 3.5 RSS später

RSS passt gut zur SASD-Wissensarbeitsidee. RSS-Artikel können automatisch in die Bibliothek übernommen werden. Für V1 sollte nur vorbereitet werden, dass `source_type = rss_article` möglich ist.

## 4. Segmentierung

### 4.1 V1-Ansatz

Für V1 genügt:

- Titel als Segment,
- Absätze als Segmente,
- optional einfache Satztrennung.

Die Satztrennung sollte nicht zu komplex starten, weil Abkürzungen, Fachbegriffe und Zitate schnell Fehler erzeugen.

### 4.2 Spätere Segmentierung

Später:

- sprachspezifische Satztrennung,
- Tokenisierung,
- Lemma-Erkennung,
- CJK-Segmentierung,
- Markierung von Zitaten, Tabellen, Codeblöcken.

## 5. Annotationstypen

Empfohlene Annotationstypen:

| Typ | Bedeutung |
|---|---|
| `unknown_word` | unbekanntes Wort |
| `important_term` | wichtiger Fachbegriff |
| `phrase` | Ausdruck oder Kollokation |
| `grammar` | Grammatikstruktur |
| `definition` | Definition im Text |
| `question` | offene Verständnisfrage |
| `summary` | Zusammenfassung |
| `metacognition` | Reflexion über Lernprozess |
| `pronunciation` | Aussprachehinweis |
| `writing_style` | Formulierung für eigenes Schreiben |

## 6. Annotationen als Arbeitsnotizen

Eine Annotation sollte nicht automatisch eine Karte erzeugen. Der Nutzer kann entscheiden:

- nur markieren,
- Notiz schreiben,
- Übersetzung ergänzen,
- später lernen,
- sofort Lernobjekt erzeugen,
- als verstanden markieren.

Das verhindert Review-Überlastung.

## 7. Stabilität von Annotationen

Annotationen speichern:

- `content_item_id`,
- `text_segment_id`,
- `selected_text`,
- `char_start`,
- `char_end`.

Wenn der Text nach Import nicht verändert wird, sind Annotationen stabil. Für V1 sollte deshalb gelten:

> Importierte Texte sind Momentaufnahmen und werden nicht still im Hintergrund verändert.

Wenn später editierbare Texte unterstützt werden, benötigt die App eine aufwendigere Span-Reparatur.

## 8. Erzeugung von Lernobjekten

Aus einer Annotation kann ein Lernobjekt entstehen. Beispiel:

Annotation:

```text
Textstelle: "long-term retention"
Typ: important_term
Notiz: wichtig für Lernwissenschaft
```

Lernobjekt:

```text
Typ: technical_term
Titel: long-term retention
Kontext: Satz aus Quelle
Erklärung: langfristiges Behalten von Informationen
Kompetenzbereich: vocabulary
```

Review Cards:

- Erkennen: Was bedeutet `long-term retention`?
- Produzieren: Wie sagt man „langfristiges Behalten“ im Englischen?
- Lückentext: Research shows that ... improves long-term ______.
- Definition: Welcher Begriff beschreibt langfristiges Behalten?

## 9. Quellenarbeit

Jedes Lernobjekt sollte nach Möglichkeit eine Quelle behalten:

- Content Item,
- Segment,
- Textstelle,
- Importdatum,
- Original-URL,
- ggf. Autor.

Das ist wichtig für wissenschaftliches Arbeiten, Nachvollziehbarkeit und spätere Wiederholung im Kontext.

## 10. Rechtliche Vorsicht

Die App sollte dem Nutzer erlauben, eigene Texte und rechtmäßig zugängliche Inhalte lokal zu verwalten. Sie sollte aber nicht so tun, als dürfe sie beliebige Webseiteninhalte weiterverteilen.

Für V1:

- lokale Nutzung,
- keine automatische Veröffentlichung,
- Export nur Nutzerdaten,
- Quellenhinweise speichern.

## 11. Akzeptanzkriterien V1

V1 erfüllt den Import-/Annotationskern, wenn:

- Nutzer einen Text manuell importieren kann,
- Lernprofil und Sprache zugeordnet werden,
- Text in Segmente zerlegt wird,
- Reader den Text anzeigt,
- Nutzer Textstellen markieren kann,
- Annotationen gespeichert und wieder geladen werden,
- Annotationen Notizen enthalten können,
- aus Annotationen Lernobjekte erzeugt werden können,
- Lernobjekte Kontext und Quelle behalten.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 060_SRS_Review_Design.md -->

# SRS- und Review-Design

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Das Review-System ist der Motor der Lernapp. Es soll aktive Erinnerung fördern, Wiederholungen planen und langfristig Wissen stabilisieren.

Für V1 soll das System bewusst einfach, transparent und testbar sein. Es muss nicht den modernsten Algorithmus perfekt nachbilden. Es muss zuverlässig sein.

## 2. Grundbegriffe

### 2.1 Learning Object

Der Lerngegenstand, z. B. ein Fachbegriff oder Satzmuster.

### 2.2 Review Card

Eine konkrete Abfrageform aus einem Learning Object.

### 2.3 Review State

Der individuelle Lernstand einer Review Card.

### 2.4 Review Log

Ein historischer Eintrag über eine beantwortete Karte.

## 3. Kartentypen

### 3.1 Recognition Card

Der Nutzer sieht den Begriff in der Zielsprache und muss Bedeutung oder Erklärung erkennen.

Beispiel:

```text
Front: retention
Back: Behalten, Erinnerungsleistung, langfristiges Speichern von Informationen
```

### 3.2 Production Card

Der Nutzer sieht Bedeutung oder Definition und muss den Zielbegriff produzieren.

```text
Front: langfristiges Behalten von Informationen
Back: retention
```

### 3.3 Cloze Card

Ein Satz enthält eine Lücke.

```text
Research shows that spaced repetition improves long-term ____.
Back: retention
```

### 3.4 Definition-to-Term Card

Besonders nützlich für Fachsprache.

```text
Front: The process of monitoring and regulating one’s own learning.
Back: metacognition
```

### 3.5 Grammar Pattern Card

Fokus auf Struktur statt Einzelwort.

```text
Front: Explain the pattern "not only ... but also ..."
Back: Used to connect two emphasized elements.
```

## 4. Bewertungsskala

Empfohlene V1-Skala:

| Rating | Bedeutung |
|---|---|
| `again` | falsch oder nicht gewusst |
| `hard` | gewusst, aber unsicher/langsam |
| `good` | korrekt und normal |
| `easy` | sehr sicher |

Diese Skala ist einfach genug für den Nutzer und reicht für robuste Planung.

## 5. Einfacher V1-Scheduler

Ein pragmatischer V1-Algorithmus:

### Neue Karte

```text
due_at = now
interval_days = 0
ease_factor = 2.5
repetition_count = 0
```

### Bei `again`

```text
interval_days = 0.1   // später am selben Tag oder nächste Kurzsession
ease_factor = max(1.3, ease_factor - 0.2)
lapse_count += 1
```

### Bei `hard`

```text
interval_days = max(1, interval_days * 1.2)
ease_factor = max(1.3, ease_factor - 0.1)
```

### Bei `good`

```text
if repetition_count == 0: interval_days = 1
else if repetition_count == 1: interval_days = 3
else interval_days = interval_days * ease_factor
```

### Bei `easy`

```text
if repetition_count == 0: interval_days = 3
else interval_days = interval_days * (ease_factor + 0.3)
ease_factor += 0.05
```

Die konkreten Werte können später angepasst werden. Wichtig ist, dass das Verhalten in Tests festgelegt wird.

## 6. Review-Queue

Die Review-Queue zeigt Karten, deren `due_at <= now` ist.

Sortierung:

1. überfällige Karten zuerst,
2. ältere Fälligkeit vor neuer Fälligkeit,
3. optional schwierige Karten bevorzugen,
4. neue Karten begrenzen.

## 7. Tageslimit

Ohne Begrenzung kann SRS überwältigend werden. V1 sollte Einstellungen bieten:

- maximale neue Karten pro Tag,
- maximale Reviews pro Session,
- optional maximale Dauer pro Session.

## 8. Lernmodus und Sitzungen

Eine Review-Session enthält:

- Lernprofil,
- Startzeit,
- Ende,
- Anzahl Karten,
- Anzahl `again`, `hard`, `good`, `easy`,
- Notizen,
- optionale Reflexion.

## 9. Kontextanzeige

Scientific Learning profitiert davon, dass Karten nicht isoliert bleiben. Review-Karten sollten optional Kontext anzeigen:

- Originalsatz,
- Quelle,
- Annotation,
- Notiz,
- Erklärung.

Der Nutzer sollte aber zuerst aktiv antworten, bevor der Kontext vollständig sichtbar wird.

## 10. Umgang mit schwierigen Karten

Karten mit vielen Fehlschlägen sollten markiert werden:

- „schwierige Karte“,
- Vorschlag: in Kontext ansehen,
- Karte bearbeiten,
- bessere Erklärung ergänzen,
- in kleinere Karten aufteilen.

## 11. Leech-Konzept später

Wenn eine Karte sehr oft falsch beantwortet wird, wird sie zum „Leech“. Für V1 kann das als Auswertung vorbereitet werden:

```text
lapse_count >= 5
```

Dann kann die App empfehlen:

- Karte überarbeiten,
- Kontext erneut lesen,
- alternative Lernkarte erstellen,
- Karte pausieren.

## 12. Review-Logs

Jede Antwort wird gespeichert. Das ist wichtig für:

- Statistiken,
- Debugging des Schedulers,
- spätere Optimierung,
- Lernhistorie,
- wissenschaftliche Analyse.

## 13. Tests

Der Scheduler muss sehr gut getestet werden:

- neue Karte wird fällig,
- `again` setzt kurzes Intervall,
- `good` erhöht Intervall,
- `easy` erhöht Ease,
- `hard` reduziert Ease,
- keine negativen Intervalle,
- Fälligkeitsdatum liegt in der Zukunft,
- Review Log wird geschrieben,
- Queue enthält nur fällige aktive Karten.

## 14. Akzeptanzkriterien

V1 ist ausreichend, wenn:

- Karten erzeugt werden können,
- fällige Karten angezeigt werden,
- Antworten bewertet werden können,
- Fälligkeitsdatum berechnet wird,
- Review State aktualisiert wird,
- Review Log gespeichert wird,
- Nutzer Fortschritt sieht,
- Karten bearbeitet oder archiviert werden können.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 070_UI_UX_Informationsarchitektur.md -->

# UI/UX und Informationsarchitektur

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Die Oberfläche soll professionell, ruhig und produktiv wirken. Sie soll nicht wie ein Mobile Game aussehen, sondern wie ein Werkzeug für ernsthaftes Lernen, Lesen und Wissensarbeit.

Der Screenshot-Entwurf zeigt bereits eine sinnvolle Richtung:

- dunkle Shell,
- linker Navigationsbereich,
- zentraler Reader,
- rechter Kontextbereich,
- untere Analyse-/Hilfepanels,
- klare Module.

## 2. Hauptbereiche

### 2.1 Dashboard / Lernübersicht

Zweck:

- Tagesstand anzeigen,
- fällige Reviews,
- Lesefortschritt,
- aktive Lernprofile,
- aktuelle Inhalte,
- schwierige Karten,
- Lernserie.

Elemente:

- Gesamtfortschritt,
- heute fällig,
- neue Lernobjekte,
- zuletzt gelesene Texte,
- Lernjournal-Kurznotiz,
- Startbuttons: Lesen, Review, Import.

### 2.2 Bibliothek

Die Bibliothek verwaltet Inhalte:

- alle Inhalte,
- nach Lernprofil,
- nach Sprache,
- nach Quelle,
- nach Tags,
- archivierte Inhalte,
- Importdatum.

Funktionen:

- Inhalt öffnen,
- importieren,
- archivieren,
- Tags ändern,
- Quelle bearbeiten,
- Export.

### 2.3 Scientific Reader

Zentraler Arbeitsbereich:

- Textanzeige,
- Markieren,
- Annotation hinzufügen,
- Übersetzung/Erklärung anzeigen,
- Lernobjekt erzeugen,
- Kontextnotizen,
- Lesefortschritt.

Panels:

- rechter Seitenbereich: Annotationen und Wörter,
- unten: Übersetzung, Grammatik, Kontext, Lernobjekte,
- Toolbar: Import, Suche, Darstellung, Lesemodus.

### 2.4 Review

Review-Modus:

- Karte anzeigen,
- Antwort mental oder schriftlich geben,
- Lösung zeigen,
- Bewertung wählen,
- Kontext anzeigen,
- Karte bearbeiten,
- „zu schwierig“ markieren.

Wichtig: Review muss schnell und ablenkungsarm sein.

### 2.5 Lernobjekte / Karteneditor

Editor für:

- Lernobjekt,
- Kartentypen,
- Front/Back,
- Kontext,
- Erklärung,
- Tags,
- Kompetenzbereich,
- Schwierigkeit,
- Archivierung.

### 2.6 Lernjournal

Metakognitive Reflexion:

- Tagesnotizen,
- Session-Notizen,
- Strategien,
- Schwierigkeiten,
- offene Fragen,
- Textquellen,
- fachliche Erkenntnisse.

### 2.7 Statistik

Keine reine Spielstatistik. Sinnvolle Auswertung:

- fällige Reviews,
- Erfolgsquote,
- schwierige Begriffe,
- aktive Profile,
- Lernzeit,
- Karten nach Kompetenzbereich,
- Inhalte nach Sprache,
- Entwicklung über Zeit.

### 2.8 Einstellungen

Einstellungen:

- Lernprofile,
- Sprachen,
- Review-Limits,
- Backup-Pfad,
- Exportformat,
- Datenschutz/Logging,
- Darstellung,
- später KI-/Importadapter.

## 3. Navigation

Empfohlene Hauptnavigation:

```text
Dashboard
Bibliothek
Reader
Review
Lernobjekte
Journal
Statistiken
Einstellungen
```

Alternativ können Bibliothek und Reader stärker verschmelzen, damit ein geöffneter Inhalt immer im Reader erscheint.

## 4. Wichtige Workflows

### 4.1 Neuen Text importieren

```text
Bibliothek -> Neuer Inhalt -> Text einfügen -> Lernprofil wählen -> Speichern -> Im Reader öffnen
```

### 4.2 Wort markieren und lernen

```text
Textstelle markieren -> Annotationstyp wählen -> Notiz/Übersetzung ergänzen -> Lernobjekt erzeugen -> Kartentyp wählen -> Speichern
```

### 4.3 Review durchführen

```text
Review starten -> Karte sehen -> Antwort überlegen -> Lösung anzeigen -> bewerten -> nächste Karte
```

### 4.4 Schwierige Karte verbessern

```text
Karte falsch -> Kontext anzeigen -> Karte bearbeiten -> Erklärung ergänzen -> ggf. Karte aufteilen
```

### 4.5 Lernreflexion

```text
Session beenden -> kurze Reflexionsfrage -> Journal speichern -> Dashboard aktualisieren
```

## 5. UI-Prinzipien

### 5.1 Ruhig statt verspielt

Keine übertriebene Gamification. Motivation durch Fortschritt, Klarheit und Nutzen.

### 5.2 Kontext statt isolierte Vokabel

Der Nutzer soll jederzeit zurück zur Quelle gelangen.

### 5.3 Wenige Hauptaktionen

Auf einer Ansicht sollten nicht zu viele gleich wichtige Buttons erscheinen. Häufige Aktionen:

- markieren,
- Lernobjekt erzeugen,
- Review starten,
- Notiz schreiben.

### 5.4 Transparente Lernlogik

Der Nutzer sollte verstehen:

- warum eine Karte fällig ist,
- wann sie wiederkommt,
- warum sie als schwierig gilt.

### 5.5 Tastaturfreundlichkeit

Für Power-User sollte die App Tastaturkürzel unterstützen:

- Review bewerten,
- Annotation erstellen,
- Suche,
- nächster Abschnitt,
- Lernobjekt speichern.

## 6. Accessibility

Zu berücksichtigen:

- hohe Kontraste,
- skalierbare Schrift,
- Tastaturbedienung,
- Screenreader-Grundlagen,
- nicht nur farbige Markierungen, sondern auch Symbole/Labels,
- Unterstützung langer Texte ohne Überforderung.

## 7. Dark/Light Mode

V1 kann mit einem Theme starten. Da der SASD-Stil oft Dunkelblau/Petrol verwendet, ist ein dunkles professionelles Theme naheliegend. Trotzdem sollte das UI technisch so gebaut werden, dass später ein Light Mode möglich ist.

## 8. Akzeptanzkriterien

V1-UI ist ausreichend, wenn:

- ein Nutzer ein Lernprofil anlegen kann,
- Text importieren kann,
- Text im Reader lesen kann,
- Annotationen erstellen kann,
- Lernobjekte/Karten erzeugen kann,
- Reviews durchführen kann,
- Lernfortschritt sehen kann,
- Daten exportieren oder sichern kann.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 080_Datenschutz_Sicherheit_Backup.md -->

# Datenschutz, Sicherheit und Backup

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Die App arbeitet lokal mit Lern- und möglicherweise sensiblen Inhalten. Texte können private Notizen, berufliche Dokumente, Forschungsnotizen oder urheberrechtlich geschützte Inhalte enthalten. Deshalb muss Datenschutz von Anfang an mitgedacht werden.

## 2. Datenschutzprinzipien

### 2.1 Local First

V1 speichert Daten lokal. Es gibt keine Cloud-Pflicht.

### 2.2 Keine Telemetrie

V1 sollte keine Nutzungsdaten an externe Dienste senden.

### 2.3 Explizite externe Dienste

Falls später KI, Übersetzung, TTS oder Wörterbücher angebunden werden, muss klar angezeigt werden:

- welche Daten gesendet werden,
- an welchen Anbieter,
- zu welchem Zweck,
- ob der Nutzer zustimmt.

### 2.4 Datenhoheit

Der Nutzer soll Daten exportieren und sichern können.

## 3. Sensible Daten

Mögliche sensible Daten:

- private Lernnotizen,
- berufliche Texte,
- wissenschaftliche Entwürfe,
- Gesundheits- oder Rechtsinhalte,
- Zugangsdaten in versehentlich importierten Texten,
- persönliche Reflexionsnotizen.

## 4. Logging

Logging ist wichtig, darf aber keine sensiblen Inhalte speichern.

Nicht loggen:

- vollständige importierte Texte,
- markierte Textstellen,
- persönliche Notizen,
- Antworten in Reviews,
- Quell-URLs mit Tokens,
- API-Schlüssel.

Loggen erlaubt:

- Start/Ende der App,
- technische Fehler ohne Inhaltsdaten,
- Migration gestartet/abgeschlossen,
- Backup erstellt,
- Import erfolgreich mit Content-ID, aber nicht Inhalt.

## 5. Backups

### 5.1 Manuelles Backup

Der Nutzer kann ein Backup erzeugen:

```text
Backup -> Zielordner wählen -> Datenbank kopieren -> optional Exportmetadaten
```

### 5.2 Automatisches Backup

Empfehlung für spätere V1.x:

- tägliches Backup beim ersten Start,
- Backup vor Migration,
- maximal N Backups behalten,
- Backup-Ordner konfigurierbar.

### 5.3 Backup-Format

Für V1:

- SQLite-Datei kopieren,
- optional ZIP mit Datenbank und Metadaten.

Später:

- verschlüsseltes Backup,
- selektiver Export,
- Markdown-/JSON-Export.

## 6. Verschlüsselung

Für V1 kann Verschlüsselung zurückgestellt werden, wenn die App klar lokal bleibt. Dennoch sollte dokumentiert werden:

- SQLite-Datei liegt unverschlüsselt im Benutzerprofil,
- Nutzer muss Betriebssystemschutz verwenden,
- spätere Verschlüsselung ist möglich.

Für spätere Versionen:

- SQLCipher prüfen,
- Passwort-/Key-Management,
- Recovery-Konzept,
- Risiken bei vergessenem Passwort.

## 7. Export

Exportformate:

- Markdown für Inhalte und Notizen,
- CSV für Vokabeln/Lernobjekte,
- JSON für vollständigere Datensicherung,
- später Anki-kompatibler Export.

Export sollte klar trennen:

- eigene Daten,
- importierte Fremdinhalte,
- Metadaten,
- Review-Historie.

## 8. Rechte an Inhalten

Die App sollte Inhalte lokal verwalten. Dennoch sollte sie keine Rechtsberatung ersetzen. Wichtig ist:

- Quellen speichern,
- keine automatische Veröffentlichung,
- Exporthinweise,
- Nutzerdaten und Fremdinhalte unterscheiden.

## 9. Secret-Scanning

Da Nutzer technische Texte importieren könnten, können versehentlich API-Keys in Texten landen. Die App könnte später warnen, wenn ein Import typische Secrets enthält:

- `api_key`,
- `token`,
- `password`,
- `BEGIN PRIVATE KEY`,
- Cloud Access Keys.

Für V1 genügt ein dokumentierter späterer Punkt.

## 10. Sicherheitsanforderungen V1

- Keine Datenübertragung ohne Nutzeraktion.
- Keine sensiblen Inhalte im Log.
- Backup vor Migration.
- Fehlerdialoge ohne komplette Inhalte.
- Datenbank im Benutzerprofil.
- Export nur durch Nutzeraktion.
- Optionaler Hinweis bei Import großer oder sensibler Inhalte.

## 11. Akzeptanzkriterien

Datenschutz/Sicherheit gilt in V1 als ausreichend, wenn:

- die App vollständig offline nutzbar ist,
- keine Telemetrie eingebaut ist,
- Logs keine importierten Texte enthalten,
- Nutzer manuell Backup erstellen kann,
- Migrationen vor riskanten Änderungen sichern,
- Datenbankpfad dokumentiert ist,
- externe Dienste nicht heimlich verwendet werden.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 090_Teststrategie_Qualitaet.md -->

# Teststrategie und Qualitätssicherung

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Die App soll zuverlässig sein, weil sie langfristige Lernhistorie und persönliche Inhalte speichert. Tests sind besonders wichtig für:

- Datenbankmigrationen,
- SRS-Scheduler,
- Import/Segmentierung,
- Annotationen,
- Export/Backup,
- Mehrsprachigkeit.

## 2. Testpyramide

Empfohlene Struktur:

```text
Viele Unit-Tests
Einige Integrationstests
Gezielte UI-/Smoke-Tests
Manuelle Explorations-Tests
```

## 3. Unit-Tests

### 3.1 Domain-Tests

Zu testen:

- Sprachcodes validieren,
- Lernprofil-Regeln,
- Review-Bewertung,
- Intervallberechnung,
- Archivierungslogik,
- Kartentypen,
- Annotation-Spannen.

### 3.2 Application-Tests

Zu testen:

- Text importieren,
- Annotation erstellen,
- Lernobjekt aus Annotation erzeugen,
- Karte erzeugen,
- Review durchführen,
- Journal speichern,
- Dashboarddaten berechnen.

### 3.3 Scheduler-Tests

Sehr wichtig:

- neue Karte ist fällig,
- `again` erzeugt kurzes Intervall,
- `good` erzeugt längeres Intervall,
- `easy` erhöht Ease,
- `hard` reduziert Ease,
- keine negativen Werte,
- Review Log entsteht immer,
- archivierte Karten erscheinen nicht.

## 4. Integrationstests

Integrationstests verwenden eine echte SQLite-Testdatenbank.

Zu testen:

- Schema erstellen,
- Daten speichern und laden,
- Foreign Keys aktiv,
- Transaktionen,
- Indizes,
- Migrationen,
- Backup/Restore,
- Unicode-Texte.

## 5. Mehrsprachigkeitstests

Testdaten sollten enthalten:

| Sprache | Testzweck |
|---|---|
| Deutsch | Umlaute, Komposita |
| Englisch | Standardfall |
| Französisch | Akzente |
| Spanisch | Sonderzeichen |
| Japanisch | Unicode ohne Leerzeichen |
| Arabisch | RTL-Vorbereitung |
| Chinesisch | CJK-Zeichen |

Beispieltexte:

- `Übergrößenträger lernen regelmäßig.`
- `The testing effect improves retention.`
- `L’apprentissage distribué améliore la rétention.`
- `学習は継続が重要です。`
- `التعلم يحتاج إلى تكرار.`

## 6. Importtests

Zu prüfen:

- leerer Text wird abgelehnt,
- sehr langer Text wird verarbeitet,
- UTF-8 bleibt erhalten,
- Zeilenumbrüche bleiben sinnvoll,
- Segmente werden erzeugt,
- Titel wird gespeichert,
- Lernprofil wird zugeordnet.

## 7. Annotationstests

Zu prüfen:

- Markierung mit Start/Ende wird gespeichert,
- Notiz bleibt erhalten,
- Annotation lädt nach Neustart,
- Annotation kann archiviert werden,
- Lernobjekt aus Annotation behält Kontext,
- ungültige Spans werden abgefangen.

## 8. Datenbankmigrationstests

Pflicht für jede Migration:

- Migration von leerer DB,
- Migration von Beispiel-DB,
- Migration mehrfach verhindert,
- Schema-Version korrekt,
- Daten bleiben erhalten,
- Fehlerfall erzeugt verständlichen Fehler.

## 9. UI-Smoke-Tests

Automatisierte UI-Tests können später aufwendig sein. Für V1 genügt eine manuelle Checkliste:

- App startet,
- Lernprofil anlegen,
- Text importieren,
- Reader öffnen,
- Text markieren,
- Lernobjekt erzeugen,
- Review durchführen,
- Journal öffnen,
- Backup erstellen,
- App schließen und neu starten,
- Daten sind noch vorhanden.

## 10. Qualitätsregeln für Code

- Keine Geschäftslogik in UI-Eventhandlern.
- Services klein halten.
- Repositories nur für Datenzugriff.
- XML-Kommentare für wichtige öffentliche Klassen.
- Keine stillen Fehler.
- Keine vollständigen Inhalte im Log.
- Tests für jede neue Fachregel.
- Migrationen versionieren.

## 11. Definition of Done

Ein Feature gilt als fertig, wenn:

- Code kompiliert ohne Warnungen,
- relevante Tests bestehen,
- Datenbankänderungen migriert sind,
- Dokumentation angepasst wurde,
- manuelle Smoke-Tests erfolgreich waren,
- keine sensiblen Daten geloggt werden,
- UI-Fehlerfälle verständlich behandelt werden.

## 12. Empfohlene Testprojekte

```text
tests/
  Sasd.LanguageLearning.Domain.Tests/
  Sasd.LanguageLearning.Application.Tests/
  Sasd.LanguageLearning.Infrastructure.Tests/
```

Optional später:

```text
  Sasd.LanguageLearning.App.SmokeTests/
```

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 100_Roadmap_Meilensteine.md -->

# Roadmap und Meilensteine

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Dieses Dokument schlägt eine realistische Umsetzungsreihenfolge vor. Die Roadmap versucht, früh einen nutzbaren Kern zu erreichen, ohne zu schnell in KI, Audio, Community oder Cloud abzudriften.

## 2. Leitlinie

Der erste stabile Produktkern sollte sein:

> Lesen echter Texte, markieren, Lernobjekte erzeugen, aktiv wiederholen, Fortschritt reflektieren.

Erst danach kommen Komfort, Importvielfalt, KI und Audio.

## 3. Milestone 0 – Projektgrundlage

Ziele:

- Repository anlegen,
- Solution-Struktur erstellen,
- Projekte für App, Domain, Application, Infrastructure, Tests,
- Logging minimal,
- Dokumentationsstruktur,
- Build/Test-Pipeline lokal.

Ergebnis:

- App startet mit leerer Shell.
- Tests laufen.
- Dokumente liegen im `docs/`-Ordner.

## 4. Milestone 1 – App Shell und Lernprofile

Ziele:

- WPF-Shell,
- Navigation,
- Einstellungen,
- Sprachenverwaltung,
- Lernprofile,
- lokale SQLite-Datenbank,
- erste Migrationen.

Funktionen:

- Sprache anlegen/aktivieren,
- Lernprofil anlegen,
- Standardprofil wählen,
- Dashboard zeigt Profil.

## 5. Milestone 2 – Bibliothek und Textimport

Ziele:

- Content Items,
- manueller Textimport,
- Textdatei-Import,
- Segmentierung,
- Bibliotheksansicht.

Funktionen:

- Text importieren,
- Quelle/Tags speichern,
- Text öffnen,
- Inhalte archivieren.

## 6. Milestone 3 – Scientific Reader und Annotationen

Ziele:

- Reader-Ansicht,
- Textsegmente anzeigen,
- Textstellen markieren,
- Annotationen speichern,
- Notizen und Annotationstypen.

Funktionen:

- Markierung erstellen,
- Markierung wieder anzeigen,
- Annotation bearbeiten/archivieren,
- rechte Seitenleiste mit Annotationen.

## 7. Milestone 4 – Lernobjekte und Karten

Ziele:

- Learning Objects,
- Review Cards,
- Karteneditor,
- Erzeugung aus Annotationen.

Funktionen:

- Lernobjekt aus Markierung erzeugen,
- Kartentyp wählen,
- Front/Back bearbeiten,
- Kontext übernehmen,
- Karte aktivieren/deaktivieren.

## 8. Milestone 5 – SRS Review V1

Ziele:

- Review States,
- Review Logs,
- Scheduler,
- Review-UI.

Funktionen:

- fällige Karten anzeigen,
- Antwort aufdecken,
- `again/hard/good/easy`,
- nächste Fälligkeit berechnen,
- Review-Historie speichern.

## 9. Milestone 6 – Lernjournal und einfache Statistik

Ziele:

- Lernjournal,
- Session Tracking,
- Dashboard-Statistik.

Funktionen:

- Session speichern,
- Reflexionsnotiz schreiben,
- fällige Karten anzeigen,
- Review-Verlauf,
- schwierige Karten.

## 10. Milestone 7 – Export und Backup

Ziele:

- manuelles Backup,
- Markdown-Export,
- CSV-Export für Lernobjekte,
- JSON-Export optional.

Funktionen:

- Datenbank sichern,
- Content mit Annotationen exportieren,
- Lernobjekte exportieren,
- Backup-Pfad wählen.

## 11. Milestone 8 – Lexical Model Ausbau

Ziele:

- Lexical Entries,
- Word Forms,
- Senses,
- Translations.

Funktionen:

- mehrere Bedeutungen,
- Fachdomänen,
- Übersetzungen in verschiedene Sprachen,
- Verknüpfung Annotation ↔ Lexical Entry.

## 12. Milestone 9 – Suche und FTS

Ziele:

- Suche über Inhalte,
- Suche über Annotationen,
- Suche über Lernobjekte,
- optional SQLite FTS5.

Funktionen:

- Volltextsuche,
- Filter nach Sprache/Profil/Tag,
- schwierige Begriffe finden.

## 13. Milestone 10 – Importadapter

Ziele:

- HTML-Import,
- RSS-Import,
- PDF-Textimport experimentell,
- Importprotokoll.

Funktionen:

- RSS-Feed abonnieren,
- Artikel importieren,
- HTML bereinigen,
- PDF-Text extrahieren mit Warnhinweisen.

## 14. Milestone 11 – KI-Adapter optional

Ziele:

- KI-Erklärungen,
- Übersetzungsvorschläge,
- Grammatikhinweise,
- Datenschutzdialog.

Wichtig:

- KI nie als Pflicht für Kernfunktionen.
- Keine automatische Datenübertragung ohne Nutzeraktion.

## 15. Milestone 12 – Audio und Aussprache optional

Ziele:

- Audio zu Karten,
- TTS,
- Aufnahme,
- Shadowing,
- später Aussprachefeedback.

## 16. Was bewusst spät kommt

Spät oder gar nicht in der ersten Produktlinie:

- Community,
- Lehrer-Marktplatz,
- Mobile-App,
- Cloud-Sync,
- Zertifikate,
- KI-Avatar,
- VR/AR,
- Wettbewerbs-Gamification.

Diese Themen können attraktiv sein, würden aber den Kern stark verwässern.

## 17. Empfohlener nächster Schritt

Nach diesem Dokumentationspaket wäre der nächste sinnvolle Schritt:

1. Repository anlegen.
2. `docs/`-Struktur übernehmen.
3. Milestone 0 codieren.
4. Initiales SQLite-Schema für Sprachen, Lernprofile und Content Items erstellen.
5. App Shell mit Navigation entwickeln.

## 18. Risikoarme Umsetzung

Jeder Meilenstein sollte:

- klein genug für einen stabilen Commit sein,
- Build und Tests bestehen,
- dokumentiert werden,
- keine Datenverluste riskieren,
- nur wenige neue Konzepte gleichzeitig einführen.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: 110_Offene_Fragen_und_Decision_Log.md -->

# Offene Fragen und Decision Log

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Dieses Dokument hält offene Fragen und Architekturentscheidungen fest. Gerade bei einem langfristigen SASD-Projekt ist es wichtig, Entscheidungen später nachvollziehen zu können.

## 2. Vorläufige Entscheidungen

### ADR-001: Lokale Desktop-App als Startpunkt

**Entscheidung:** V1 startet als lokale Desktop-App.

**Begründung:** Datenschutz, geringe Betriebskomplexität, gute Passung zu SASD-Desktopprojekten, schnelle Entwicklung mit C#/.NET.

**Konsequenz:** Keine mobile App und keine Cloud-Synchronisation in V1.

### ADR-002: SQLite als erste Datenbank

**Entscheidung:** SQLite wird für V1 verwendet.

**Begründung:** Sehr gut für lokale Anwendungen, einfach zu sichern, keine Serverinstallation, robust.

**Konsequenz:** Mehrnutzerbetrieb und zentrale Synchronisation werden später getrennt betrachtet.

### ADR-003: Sprachen als Datenmodell, nicht als Spalten

**Entscheidung:** Sprachen werden über `languages` und `learning_profiles` modelliert.

**Begründung:** Verhindert Deutsch/Englisch-Sackgasse.

**Konsequenz:** Datenmodell ist etwas komplexer, aber langfristig tragfähig.

### ADR-004: Trennung von Annotation, Lernobjekt und Karte

**Entscheidung:** Annotationen sind nicht automatisch Karten. Learning Objects und Review Cards sind eigene Konzepte.

**Begründung:** Wissenschaftliches Lesen erzeugt viele Markierungen, aber nicht alles soll wiederholt werden.

**Konsequenz:** Mehr Tabellen, aber bessere Kontrolle.

### ADR-005: KI nur als Adapter

**Entscheidung:** KI-Funktionen werden nicht in den Kern eingebaut.

**Begründung:** Datenschutz, Kosten, Stabilität, Austauschbarkeit.

**Konsequenz:** KI kann später ergänzt werden, aber die App bleibt offline nutzbar.

## 3. Offene fachliche Fragen

| Frage | Relevanz | Vorschlag |
|---|---|---|
| Soll V1 nur eine Nutzerperson unterstützen? | Hoch | Ja, V1 local single user |
| Sollen Lernprofile mehrere Zielsprachen gleichzeitig enthalten? | Mittel | Nein, ein Ziel pro Profil |
| Soll ein Content Item mehreren Profilen gehören können? | Mittel | V1 nein, später möglich |
| Sollen Karten automatisch aus Annotationen entstehen? | Hoch | Nein, Nutzer entscheidet |
| Soll CEFR in V1 modelliert werden? | Mittel | Nur als optionales Label |
| Soll Grammatik eigenes Modell erhalten? | Hoch langfristig | V1 als Lernobjekttyp |
| Soll Audio in V1 enthalten sein? | Mittel | Nein, vorbereiten |
| Soll KI in V1 enthalten sein? | Mittel | Nein, später Adapter |
| Soll das System Anki exportieren können? | Mittel | Später sinnvoll |
| Soll es einen Import aus Anki geben? | Niedrig bis mittel | Später prüfen |

## 4. Offene technische Fragen

| Frage | Relevanz | Vorschlag |
|---|---|---|
| WPF oder WinForms? | Hoch | WPF wegen Reader/UI-Komplexität |
| ORM oder direkter SQL-Zugriff? | Hoch | Für V1 Dapper oder eigener leichter Repository-Zugriff prüfen |
| SQLCipher für Verschlüsselung? | Mittel | Später prüfen |
| FTS5 sofort? | Mittel | Nicht in Milestone 1, aber früh vorbereiten |
| UUID-Format? | Mittel | Text-UUID v4 |
| Zeitformat? | Hoch | UTC ISO-8601 |
| Migrationstool? | Hoch | eigener einfacher MigrationRunner oder FluentMigrator prüfen |
| Vollständige MVVM-Struktur? | Hoch | Ja, aber pragmatisch |
| Lokalisierung der UI? | Mittel | Deutsch zuerst, englische Ressourcen vorbereiten |

## 5. Risiken

### Risiko 1: Datenmodell wird zu komplex

Gegenmaßnahme:

- V1 klein halten,
- Tabellen modular einführen,
- aber Architektur nicht falsch vereinfachen.

### Risiko 2: App wird zu wissenschaftlich und schwer bedienbar

Gegenmaßnahme:

- einfache Standardflows,
- fortgeschrittene Felder optional,
- ruhige UI,
- gute Defaults.

### Risiko 3: Review-System wird zu früh überoptimiert

Gegenmaßnahme:

- einfacher Scheduler,
- gute Tests,
- spätere Erweiterung ermöglichen.

### Risiko 4: Importformate verschlingen Entwicklungszeit

Gegenmaßnahme:

- V1 nur manueller Text und `.txt`,
- HTML/RSS/PDF später.

### Risiko 5: KI zieht Datenschutzprobleme hinein

Gegenmaßnahme:

- KI nicht in V1,
- später explizite Adapter und Zustimmung.

## 6. Entscheidungen, die vor Coding geklärt werden sollten

Vor Milestone 0/1 sollten entschieden werden:

1. Projektname und Repository-Name.
2. WPF vs. WinForms endgültig.
3. .NET-Version.
4. SQLite-Zugriffsstrategie.
5. Namensschema für Projekte und Namespaces.
6. Minimaler V1-Scope.
7. Speicherort der lokalen Datenbank.
8. Logging-Bibliothek und Logpfad.
9. Dokumentationsstruktur im Repository.
10. Ob erste Version Deutsch oder Englisch als UI-Sprache nutzt.

## 7. Empfehlung

Für den Start empfehle ich:

```text
Projektname: SASD Scientific Language Learning
Repository: SASD-Scientific-Language-Learning
UI: WPF
Runtime: .NET 8 oder .NET 9 LTS/aktueller Stand nach lokaler Umgebung
DB: SQLite
Architektur: Domain/Application/Infrastructure/App
V1-Scope: Lernprofile, Textimport, Reader, Annotationen, Lernobjekte, SRS, Journal, Backup
```

## 8. Decision-Log-Vorlage

Neue Entscheidungen sollten so dokumentiert werden:

```text
### ADR-XXX: Titel

Status: Proposed / Accepted / Superseded
Datum: YYYY-MM-DD

Kontext:
...

Entscheidung:
...

Begründung:
...

Konsequenzen:
...

Alternativen:
...
```

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |


---

<!-- Datei: README.md -->

# SASD Scientific Language Learning App – Ergänzendes Dokumentationspaket v0.1

**Datum:** 2026-05-27

Dieses ZIP enthält ergänzende Markdown-Dokumente zum Lastenheft und Pflichtenheft der SASD Scientific Language Learning App.

Der Schwerpunkt liegt auf sauberer Architektur, Datenbankdesign, Mehrsprachigkeit, Lernwissenschaft, SRS, Import/Annotation, Datenschutz, Tests und Roadmap.

## Enthaltene Dokumente

| Datei | Inhalt |
|---|---|
| `000_Dokumentationslandkarte.md` | Übersicht über sinnvolle weitere Projektdokumente |
| `010_Architekturuebersicht.md` | Schichten, Module, Abhängigkeiten, Projektstruktur |
| `020_Domaenenmodell.md` | Fachliches Modell: Sprachen, Texte, Annotationen, Lernobjekte, Karten |
| `030_Datenbankdesign_SQLite.md` | Relationales SQLite-Datenmodell für V1 und Erweiterungen |
| `031_Mehrsprachigkeitsmodell.md` | Modell für beliebige Sprachen, Sprachpaare, Schriften, Lernprofile |
| `032_Migrationen_und_Schemaversionierung.md` | Migrationsstrategie und Schema-Versionierung |
| `040_Lernwissenschaftliches_Modell.md` | Spaced Repetition, Retrieval Practice, Metakognition, Interleaving |
| `050_Content_Import_Annotationen.md` | Importpipeline, Segmentierung, Annotationstypen, Quellenarbeit |
| `060_SRS_Review_Design.md` | Review-Karten, Scheduler, Review Logs, Queue |
| `070_UI_UX_Informationsarchitektur.md` | Hauptbereiche, Workflows, UI-Prinzipien |
| `080_Datenschutz_Sicherheit_Backup.md` | Local-first, Logging, Backup, Export, Datenschutz |
| `090_Teststrategie_Qualitaet.md` | Unit-, Integrations-, Migrations-, Mehrsprachigkeitstests |
| `100_Roadmap_Meilensteine.md` | Realistische technische Meilensteine |
| `110_Offene_Fragen_und_Decision_Log.md` | Offene Fragen, ADRs, Risiken |

## Empfohlene Verwendung

Diese Dokumente können direkt in einen Repository-Ordner `docs/` übernommen werden. Sie sind als Arbeitsgrundlage gedacht und sollten im Verlauf der Entwicklung versioniert und verfeinert werden.



---

