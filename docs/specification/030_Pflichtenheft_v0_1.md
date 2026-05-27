# SASD Scientific Language Learning App – Pflichtenheft v0.1

**Dokumentstand:** 2026-05-27  
**Status:** Technische Arbeitsfassung / Pflichtenheft zur Umsetzungsvorbereitung  
**Autor:** ChatGPT für SASD-GmbH / Robin Goerlach  
**Projekt-Arbeitstitel:** SASD Scientific Language Learning App  
**Mögliche Produktnamen:** SASD Language Lab, SASD Linguistic Research Lab, SASD Scientific Language Workbench  
**Bezugsdokumente:**

- `SASD_Sprachlernapps_Featureanalyse.md`
- `SASD_Scientific_Language_Learning_App_Lastenheft_v0_1.md`

---

## 1. Zweck dieses Dokuments

Dieses Pflichtenheft beschreibt, **wie** die im Lastenheft beschriebene SASD Scientific Language Learning App technisch und fachlich umgesetzt werden soll. Während das Lastenheft die Wünsche, Ziele und Anforderungen aus Nutzersicht beschreibt, konkretisiert dieses Pflichtenheft die geplante Lösung aus Sicht der Entwicklung.

Das Dokument ist bewusst ausführlich. Bei einer Lernanwendung können spätere Architekturfehler teuer werden, weil Lernverläufe, Wiederholungsdaten, Annotationen, Quellen, persönliche Lernnotizen, Audioaufnahmen und Fortschrittsmetriken über lange Zeit wachsen. Deshalb werden bereits in dieser frühen Fassung Datenmodell, Architektur, Modulgrenzen, Erweiterbarkeit, Datenschutz, Testbarkeit und spätere Ausbaustufen berücksichtigt.

Dieses Pflichtenheft soll als Grundlage dienen für:

- die erste Repository-Struktur,
- die technische Architekturentscheidung,
- die Aufteilung in Entwicklungsphasen,
- die spätere Umsetzung in C#/.NET,
- die Ableitung von Issues, Meilensteinen und Tests,
- die saubere Trennung zwischen Kernlogik, UI, Persistenz und späteren KI-/Cloud-/Audio-Adaptern,
- die Nachvollziehbarkeit gegenüber dem Lastenheft.

---

## 2. Zielbild der Anwendung

Die SASD Scientific Language Learning App soll keine reine Vokabel-App, kein Duolingo-Klon und keine einfache Karteikartenverwaltung werden. Sie soll eine **lokale, wissenschaftlich begründete Sprachlern-Workbench** sein.

Die Anwendung verbindet:

- echte Texte und Quellen,
- Annotationen und Notizen,
- Lernobjekte aus Wörtern, Sätzen, Phrasen, Grammatikmustern und Textstellen,
- Spaced Repetition,
- Retrieval Practice,
- Metakognition und Lernjournal,
- fachsprachliche Arbeit,
- Lernanalyse,
- optional später Aussprachetraining, Audio, KI-Dialoge und externe Inhalte.

Der Kern der Anwendung ist nicht Gamification, sondern **nachvollziehbarer Kompetenzaufbau**. Nutzer sollen sehen können, was sie gelesen, verstanden, gelernt, wiederholt, aktiv erinnert, angewendet und reflektiert haben.

---

## 3. Grundannahmen für Version 1

### 3.1 Technische Grundannahmen

Für die erste umsetzbare Produktlinie wird folgende technische Basis festgelegt:

| Bereich | Entscheidung für V1 |
|---|---|
| Plattform | Windows Desktop |
| Sprache | C# |
| Framework | .NET 8 oder neuer, bevorzugt .NET 8 LTS als stabile Basis |
| UI | WPF, weil Reader-, Split-View-, Annotation- und Dashboard-Oberflächen damit sauberer abbildbar sind als mit klassischem WinForms |
| Persistenz | SQLite lokal |
| Datenzugriff | Repository-Schicht, keine direkte UI-Datenbanklogik |
| Architektur | Schichtenarchitektur mit Domain, Application, Infrastructure und App/UI |
| Tests | xUnit für Domain- und Application-Tests |
| Dokumentation | Markdown im Repository, XML-Kommentare im Code |
| Cloud | Nicht Bestandteil von V1 |
| KI | Für V1 optional vorbereitet, aber nicht als Pflichtbestandteil des Kernsystems |
| Mobile App | Nicht Bestandteil von V1 |

Diese Entscheidung ist bewusst konservativ. Die App soll zunächst **lokal, robust, nachvollziehbar und wartbar** sein. Komplexe Funktionen wie Cloud-Synchronisation, mobile Apps, Community, Lehrer-Marktplätze oder KI-Konversationen werden architektonisch vorbereitet, aber nicht in den Kern gemischt.

### 3.2 Fachliche Grundannahmen

Die App wird zunächst für selbstlernende Erwachsene und fachlich orientierte Lernende entwickelt. Der erste Produktkern soll aber auch Schülern und Studierenden nutzen können.

V1 fokussiert auf:

- Lernprojekte,
- Sprachen und Lernziele,
- lokale Texte,
- Annotationen,
- Lernobjekte,
- Wiederholung,
- aktiven Abruf,
- Lernjournal,
- einfache Fortschrittsanalyse,
- Export und Backup.

Nicht im ersten Kern enthalten sind:

- komplexe KI-Tutoren,
- automatische Spracherkennung,
- Lehrer-Marktplatz,
- Community,
- mobile Synchronisation,
- vollautomatische PDF-Strukturanalyse,
- vollständige CEFR-Zertifizierungslogik,
- automatische rechtssichere Nutzung urheberrechtlich geschützter Medien.

---

## 4. Wissenschaftliche Leitprinzipien als technische Produktregeln

Das „Scientific“ im Produktnamen soll sich in konkreten Systemfunktionen zeigen. Die Anwendung soll deshalb nicht nur Fachwortschatz speichern, sondern wissenschaftlich begründete Lernweisen technisch unterstützen.

### 4.1 Spaced Repetition als Systemfunktion

Die Anwendung implementiert eine lokale Wiederholungsplanung. Jedes geeignete Lernobjekt kann fällig werden. Die Fälligkeit hängt von Lernstatus, letzter Wiederholung, Nutzerbewertung und Übungsart ab.

Umgesetzt wird zunächst kein hochkomplexer proprietärer Algorithmus, sondern ein nachvollziehbarer, testbarer SRS-Kern. Dieser kann später durch Varianten wie SM-2-ähnliche Algorithmen, FSRS-ähnliche Modelle oder eigene SASD-Algorithmen ersetzt werden.

Technische Anforderungen:

- Jedes wiederholbare Lernobjekt besitzt einen Review-Zustand.
- Der Review-Zustand enthält mindestens: aktuelles Intervall, nächste Fälligkeit, Leichtigkeits-/Schwierigkeitswert, Anzahl erfolgreicher Wiederholungen, Anzahl Fehlversuche, letzter Review-Zeitpunkt.
- Die Wiederholungslogik liegt in der Application-Schicht oder in einem klar abgegrenzten Domain-Service, nicht in der UI.
- Der Algorithmus ist über ein Interface austauschbar.
- Jede Wiederholung wird als ReviewAttempt protokolliert.
- Die App unterscheidet langfristig zwischen Wiedererkennen, aktivem Abruf, Schreiben, Hörverstehen und Aussprache.

### 4.2 Retrieval Practice als Übungsprinzip

Die Anwendung soll nicht nur „anzeigen und abhaken“, sondern aktives Erinnern fördern. Lernobjekte müssen daher in unterschiedlichen Abfrageformen verwendet werden können.

Umsetzbare Übungsarten:

- Fremdsprache → Muttersprache,
- Muttersprache → Fremdsprache,
- Lückentext / Cloze,
- Satzrekonstruktion,
- freie Antwort,
- Kontextfrage,
- Diktat später,
- Shadowing später,
- kurze Schreibaufgabe später.

V1 beginnt mit textbasierten Übungen. Audio- und Ausspracheübungen werden vorbereitet, aber nicht als Pflichtbestandteil der ersten technischen Umsetzung behandelt.

### 4.3 Interleaving und gemischte Wiederholung

Die App soll nicht ausschließlich blockweise nach Kategorien wiederholen. Für langfristiges Lernen ist es sinnvoll, unterschiedliche Inhalte, Themen, Schwierigkeitsgrade und Übungsformen zu mischen.

Technisch wird dafür ein ReviewSelector vorgesehen, der fällige Lernobjekte aus verschiedenen Quellen zusammenstellen kann:

- nach Projekt,
- nach Sprache,
- nach Fälligkeit,
- nach Schwäche,
- nach Übungsart,
- nach Themengebiet,
- nach Quelle,
- als bewusst gemischte Session.

### 4.4 Metakognition und Lernjournal

Die App soll den Nutzer unterstützen, über das eigene Lernen nachzudenken. Deshalb wird ein Lernjournal nicht als Nebenfunktion, sondern als eigenes Modul vorgesehen.

Das Journal speichert:

- Lernziele,
- tägliche oder wöchentliche Reflexionen,
- schwierige Themen,
- beobachtete Lernstrategien,
- Selbsteinschätzungen,
- Frustrationspunkte,
- Erfolgserlebnisse,
- nächste Lernabsichten.

Die App darf keine psychologische Beratung ersetzen. Sie soll aber helfen, Lernprozesse sichtbar zu machen.

### 4.5 Arbeit mit echten Quellen

Die App soll reale Texte unterstützen. Ein Text wird nicht nur als beliebiger String gespeichert, sondern als SourceDocument mit Quelle, Sprache, Metadaten, Segmenten und Annotationen.

V1 unterstützt zunächst manuell eingefügte Texte oder lokale Text-/Markdown-Dateien. Später sollen HTML, PDF, EPUB, RSS, YouTube-Transkripte, Podcast-Transkripte oder wissenschaftliche Abstracts dazukommen.

### 4.6 Sprachkompetenz statt Punktesammeln

Gamification darf nur unterstützend eingesetzt werden. Die App soll keine künstliche Belohnungsmaschine werden.

Erlaubt und sinnvoll:

- Lernserien als sanfte Motivation,
- Fortschritt nach Kompetenzbereichen,
- sichtbare Wiederholungsstabilität,
- abgeschlossene Reader-Sessions,
- erzeugte und gemeisterte Lernobjekte,
- persönliche Zielerreichung.

Zu vermeiden:

- manipulative Streak-Mechaniken,
- übermäßige Animationen,
- Fortschrittsillusion ohne Kompetenzbezug,
- Paywall-Druck,
- künstliche Leben-/Herz-Systeme.

---

## 5. Systemabgrenzung

### 5.1 Bestandteil von V1

V1 umfasst:

- lokale Desktop-Anwendung,
- Projektverwaltung,
- Sprachprofilverwaltung,
- Import einfacher Texte,
- Reader-Ansicht,
- manuelle Annotationen,
- Erstellung von Lernobjekten,
- Wiederholungsplanung,
- textbasierte Übungssessions,
- Lernjournal,
- einfache Analyseansicht,
- lokaler SQLite-Speicher,
- Backup und Export,
- Basisdokumentation,
- automatisierte Tests für Kernlogik.

### 5.2 Nicht Bestandteil von V1

Nicht Bestandteil von V1 sind:

- Cloud-Synchronisierung,
- mobile App,
- Mehrbenutzerbetrieb,
- Mandantenfähigkeit,
- Lehrer-/Schüler-Verwaltung,
- Community-Funktionen,
- Live-Chat mit Menschen,
- Video-Streaming,
- automatische Urheberrechtsprüfung,
- vollautomatische KI-Auswertung,
- automatische Aussprachebewertung,
- Spracherkennung als Pflichtfunktion,
- Zahlungsmodell,
- App-Store-Veröffentlichung.

### 5.3 Vorzubereiten, aber nicht umzusetzen

Folgende Aspekte sollen architektonisch vorbereitet werden:

- KI-Analyseadapter,
- TTS/STT-Adapter,
- Importadapter für weitere Formate,
- Exportadapter,
- spätere Cloud-Synchronisation,
- spätere mobile Companion-App,
- spätere CEFR-orientierte Kompetenzmatrix,
- spätere Kurs-/Lektionsstruktur,
- spätere Lehrer-/Coach-Integration.

---

## 6. Zielarchitektur

### 6.1 Architekturstil

Die Anwendung folgt einer klaren Schichtenarchitektur mit fachlichem Kern. UI, Persistenz, Dateisystem, externe Dienste und spätere KI-Adapter dürfen nicht direkt in der Fachlogik verankert werden.

Vorgesehene Hauptschichten:

1. **Domain**  
   Enthält zentrale Fachobjekte, Wertobjekte, Regeln und einfache Domain-Services.

2. **Application**  
   Enthält Use Cases, Orchestrierung, Services, Schnittstellen zu Repositories und Anwendungslogik.

3. **Infrastructure**  
   Enthält SQLite-Repositories, Dateiimport, Export, Logging-Implementierung, lokale Dateisystemzugriffe und spätere Adapter.

4. **App/UI**  
   Enthält WPF-Oberfläche, ViewModels, Dialoge, Navigation und UI-spezifische Logik.

5. **Tests**  
   Enthält automatisierte Tests für Domain, Application und später Infrastructure.

### 6.2 Grundregel der Abhängigkeiten

Die Abhängigkeiten laufen nur nach innen:

```text
App/UI  ---> Application ---> Domain
   \             |
    \            v
     ------> Infrastructure
```

Genauer:

- Domain kennt keine andere Schicht.
- Application kennt Domain und definiert Interfaces für Repositories und externe Dienste.
- Infrastructure implementiert Interfaces aus Application.
- App/UI nutzt Application-Services und ViewModels.
- UI greift nicht direkt auf SQLite zu.
- Domain enthält keine WPF-, SQLite-, JSON- oder Dateisystem-Abhängigkeiten.

### 6.3 Vorgeschlagene Solution-Struktur

```text
SASD-Scientific-Language-Learning-App/
├── SASD.ScientificLanguageLearning.sln
├── README.md
├── LICENSE
├── docs/
│   ├── 000_Project_Overview.md
│   ├── 010_Lastenheft.md
│   ├── 020_Pflichtenheft.md
│   ├── 030_Architecture.md
│   ├── 040_Data_Model.md
│   ├── 050_UI_Concept.md
│   ├── 060_Test_Strategy.md
│   ├── 070_Roadmap.md
│   ├── 080_Risks_And_Open_Decisions.md
│   └── adr/
│       ├── ADR-0001-Use-WPF-And-DotNet.md
│       ├── ADR-0002-Use-SQLite-Local-First.md
│       └── ADR-0003-Layered-Architecture.md
├── src/
│   ├── Sasd.LanguageLearning.Domain/
│   ├── Sasd.LanguageLearning.Application/
│   ├── Sasd.LanguageLearning.Infrastructure/
│   └── Sasd.LanguageLearning.App.Wpf/
├── tests/
│   ├── Sasd.LanguageLearning.Domain.Tests/
│   ├── Sasd.LanguageLearning.Application.Tests/
│   └── Sasd.LanguageLearning.Infrastructure.Tests/
└── samples/
    ├── texts/
    └── import/
```

### 6.4 Projektverantwortlichkeiten

#### 6.4.1 `Sasd.LanguageLearning.Domain`

Enthält:

- Entities,
- Value Objects,
- Enums,
- Domain-Events optional später,
- Validierungsregeln,
- fachliche Berechnungen ohne technische Abhängigkeit.

Beispiele:

- `LanguageProfile`
- `LearningProject`
- `SourceDocument`
- `TextSegment`
- `Annotation`
- `LearningItem`
- `ReviewState`
- `ReviewAttempt`
- `LearningJournalEntry`
- `SkillArea`
- `LearningGoal`

#### 6.4.2 `Sasd.LanguageLearning.Application`

Enthält:

- Use-Case-Services,
- DTOs,
- Query- und Command-Modelle,
- Repository-Interfaces,
- SRS-Service,
- Review-Session-Service,
- Reader-Service,
- Learning-Item-Service,
- Journal-Service,
- Analytics-Service,
- Import-/Export-Abstraktionen.

Beispiele:

- `LearningProjectService`
- `SourceDocumentService`
- `AnnotationService`
- `LearningItemService`
- `ReviewSessionService`
- `SpacedRepetitionService`
- `LearningJournalService`
- `LearningAnalyticsService`

#### 6.4.3 `Sasd.LanguageLearning.Infrastructure`

Enthält:

- SQLite-Datenbankinitialisierung,
- Migrationen,
- Repository-Implementierungen,
- lokale Dateiablage,
- Markdown-/Text-Import,
- Export,
- Backup,
- Logging-Adapter,
- spätere KI-/Audio-/Import-Adapter.

Beispiele:

- `SqliteLearningProjectRepository`
- `SqliteSourceDocumentRepository`
- `SqliteLearningItemRepository`
- `SqliteReviewRepository`
- `LocalBackupService`
- `MarkdownExportService`
- `PlainTextImportService`

#### 6.4.4 `Sasd.LanguageLearning.App.Wpf`

Enthält:

- WPF Main Window,
- Views,
- ViewModels,
- Dialoge,
- Commands,
- Navigation,
- UI-spezifische Formatierung,
- Dependency Injection Wiring,
- Benutzerinteraktion.

Beispiele:

- `MainWindow`
- `DashboardView`
- `ProjectsView`
- `ReaderView`
- `LearningItemsView`
- `ReviewSessionView`
- `JournalView`
- `AnalyticsView`
- `SettingsView`

---

## 7. Zentrale Fachdomäne

### 7.1 Fachliche Hauptobjekte

Die Anwendung arbeitet mit folgenden zentralen Konzepten:

| Konzept | Beschreibung |
|---|---|
| LearningProject | Ein Lernprojekt, z. B. „Englisch für Linux Administration“ oder „Französisch B1“ |
| LanguageProfile | Sprachkombination, Niveau, Zielkompetenzen und Präferenzen |
| SourceDocument | Ein importierter oder eingegebener Text mit Quelle und Metadaten |
| TextSegment | Zerlegter Abschnitt eines Dokuments, z. B. Absatz oder Satz |
| Annotation | Markierung, Notiz, Übersetzung, Erklärung oder fachliche Anmerkung zu einem Segment oder Textbereich |
| LearningItem | Wiederholbares Lernobjekt: Wort, Phrase, Satz, Cloze, Grammatikmuster, Fachbegriff, Ausspracheeinheit |
| ReviewState | Aktueller Wiederholungszustand eines Lernobjekts |
| ReviewAttempt | Einzelner Wiederholungsversuch mit Ergebnis und Kontext |
| LearningSession | Lerneinheit, z. B. Lesen, Wiederholen, Schreiben oder Journal |
| JournalEntry | Reflexion oder Lernnotiz |
| SkillEvent | Protokolliertes Ereignis für Kompetenzentwicklung |
| LearningGoal | Ziel, das der Nutzer verfolgt |

### 7.2 LearningProject

Ein Lernprojekt bündelt Inhalte und Ziele. Es soll nicht nur „Englisch“ geben, sondern konkrete Lernkontexte.

Beispiele:

- Englisch allgemein A2–B1,
- Business English,
- Scientific English,
- English for Linux Administration,
- Französisch Reisevorbereitung,
- Spanisch Fachliteratur Medizin,
- Lateinische Begriffe in Biologie,
- Deutsch als Fremdsprache für technische Dokumentation.

Pflichtfelder:

- Id,
- Name,
- Beschreibung,
- Quellsprache,
- Zielsprache / Muttersprache,
- Zielniveau optional,
- Aktiv/Inaktiv,
- Erstellt am,
- Geändert am.

Sinnvolle optionale Felder:

- fachlicher Kontext,
- Zieltermin,
- Wochenziel,
- bevorzugte Übungsarten,
- Notizen,
- Archivierungsstatus.

### 7.3 LanguageProfile

Das LanguageProfile beschreibt die Spracheinstellung und Lernpräferenz eines Nutzers oder Projekts.

Felder:

- Sprache, die gelernt wird,
- bekannte Ausgangssprache,
- gewünschtes Niveau,
- aktuelle Selbsteinschätzung,
- bevorzugte Kompetenzbereiche,
- Schriftsystem,
- Transkriptionsbedarf,
- Aussprache-/Audiofokus,
- fachsprachlicher Fokus.

V1 kann mit einfachen Sprachcodes arbeiten, z. B. `en`, `de`, `fr`, `es`. Später sollten ISO-Sprachcodes sauberer verwendet werden.

### 7.4 SourceDocument

SourceDocument ist die Basis für echtes Lernen mit Quellen.

Felder:

- Id,
- LearningProjectId,
- Titel,
- Autor/Quelle optional,
- URL optional,
- Lizenzhinweis optional,
- Sprache,
- Dokumenttyp,
- Originaltext,
- Importdatum,
- letzter Bearbeitungszeitpunkt,
- Tags,
- Notizen,
- Archivierungsstatus.

Dokumenttypen:

- PlainText,
- Markdown,
- WebArticle später,
- Pdf später,
- Epub später,
- RssItem später,
- Transcript später,
- ManualEntry.

V1 muss mindestens manuell eingefügten Text und lokale `.txt`/`.md`-Dateien unterstützen.

### 7.5 TextSegment

TextSegment repräsentiert einen Satz, Absatz oder Abschnitt eines Dokuments. Segmente ermöglichen Annotationen und Lernobjekte auf genauer Ebene.

Felder:

- Id,
- SourceDocumentId,
- SegmentIndex,
- SegmentType,
- Text,
- NormalizedText optional,
- StartPosition optional,
- EndPosition optional.

Segmenttypen:

- Paragraph,
- Sentence,
- Heading,
- Quote,
- ListItem,
- Unknown.

V1 kann zunächst absatzbasiert segmentieren. Satzsegmentierung kann später verbessert werden.

### 7.6 Annotation

Annotationen sind fachliche und sprachliche Notizen an Textstellen.

Arten:

- Übersetzung,
- Worterklärung,
- Grammatiknotiz,
- fachliche Notiz,
- Aussprachehinweis,
- Frage,
- Unsicherheit,
- Quelle/Beleg,
- Korrektur,
- persönlicher Merksatz.

Felder:

- Id,
- SourceDocumentId,
- TextSegmentId optional,
- ausgewählter Text optional,
- AnnotationType,
- Inhalt,
- Sprache,
- Tags,
- Wichtigkeit,
- Erstellt am,
- Geändert am,
- Kann Lernobjekt erzeugen ja/nein.

### 7.7 LearningItem

LearningItem ist das zentrale wiederholbare Lernobjekt. Es ist bewusst allgemeiner als „Vokabelkarte“.

Typen:

- Word,
- Phrase,
- Sentence,
- Cloze,
- GrammarPattern,
- Fachbegriff,
- TranslationPair,
- PronunciationItem später,
- ListeningItem später,
- WritingPrompt später.

Felder:

- Id,
- LearningProjectId,
- SourceDocumentId optional,
- AnnotationId optional,
- ItemType,
- FrontText,
- BackText,
- ContextText,
- ExampleSentence,
- Explanation,
- Notes,
- Tags,
- Difficulty,
- SkillArea,
- CreatedAt,
- UpdatedAt,
- IsArchived.

Wichtig: Ein LearningItem darf nicht nur Frage/Antwort sein. Es muss Kontext, Quelle, Beispiel, Notizen und Skill-Bereich speichern können.

### 7.8 ReviewState

ReviewState steuert die Wiederholung.

Felder:

- LearningItemId,
- State,
- DueAt,
- LastReviewedAt,
- IntervalDays,
- EaseFactor,
- ConsecutiveSuccesses,
- FailureCount,
- TotalReviewCount,
- LastRating,
- Suspended/Archived optional.

ReviewState-Werte:

- New,
- Learning,
- Review,
- Relearning,
- Suspended,
- Archived.

### 7.9 ReviewAttempt

ReviewAttempt protokolliert jede Übung.

Felder:

- Id,
- LearningItemId,
- ReviewSessionId optional,
- ReviewedAt,
- ReviewMode,
- UserAnswer optional,
- CorrectAnswerSnapshot,
- Rating,
- WasCorrect,
- ResponseTime optional,
- Notes,
- AlgorithmVersion.

Ratings:

- Again,
- Hard,
- Good,
- Easy.

Zusätzlich kann für V1 eine einfache Skala 0–3 verwendet werden. Wichtig ist, dass die Speicherung später erweiterbar bleibt.

### 7.10 LearningJournalEntry

Das Lernjournal ist Teil des wissenschaftlichen Ansatzes.

Felder:

- Id,
- LearningProjectId optional,
- EntryDate,
- Title,
- Content,
- Mood optional,
- Confidence optional,
- DifficultyObservation,
- StrategyUsed,
- NextAction,
- Tags,
- CreatedAt,
- UpdatedAt.

### 7.11 SkillArea und SkillEvent

SkillArea beschreibt Kompetenzbereiche.

Vorgeschlagene SkillAreas:

- Reading,
- Listening,
- Speaking,
- Writing,
- Vocabulary,
- Grammar,
- Pronunciation,
- AcademicLanguage,
- ProfessionalLanguage,
- Fluency,
- Reflection.

SkillEvent protokolliert Ereignisse, die zu Lernanalyse genutzt werden können.

Beispiele:

- Text gelesen,
- Annotation erstellt,
- Lernobjekt erzeugt,
- Review erfolgreich,
- Review fehlgeschlagen,
- Journal geschrieben,
- freie Antwort geschrieben,
- später: Audio aufgenommen.

---

## 8. Funktionale Anforderungen

Die Anforderungen werden mit IDs versehen. Prioritäten:

- **MUSS:** Erforderlich für V1 oder den tragfähigen Kern.
- **SOLL:** Für V1.1 oder frühe Folgeversion sehr wichtig.
- **KANN:** Sinnvoll, aber später.
- **SPÄTER:** Strategisch relevant, aber nicht Teil der ersten Umsetzung.

### 8.1 Projekt- und Sprachverwaltung

#### F-PROJ-001 – Lernprojekt anlegen

**Priorität:** MUSS  
Die App muss Lernprojekte anlegen können. Ein Lernprojekt bündelt Sprache, Ziel, Inhalte, Annotationen, Lernobjekte und Reviews.

Umsetzung:

- Dialog „Neues Lernprojekt“.
- Pflichtfeld Name.
- Auswahl Lernsprache.
- Auswahl Ausgangs-/Muttersprache.
- optionale Beschreibung.
- Persistenz in SQLite.
- Anzeige im Projektbereich und Dashboard.

Akzeptanzkriterien:

- Ein neues Projekt kann angelegt und nach Neustart wieder geladen werden.
- Ungültige Eingaben werden abgefangen.
- Es werden keine doppelten IDs erzeugt.

#### F-PROJ-002 – Lernprojekt bearbeiten und archivieren

**Priorität:** MUSS  
Projekte sollen bearbeitet und archiviert werden können. Harte Löschung ist für V1 nicht vorgesehen, damit keine Lernhistorie versehentlich verloren geht.

Umsetzung:

- Projekt bearbeiten.
- Projekt als archiviert markieren.
- Archivierte Projekte in Standardlisten ausblenden.
- Optionaler Archivfilter.

Akzeptanzkriterien:

- Bearbeitete Projektdaten bleiben erhalten.
- Archivierung löscht keine Dokumente, Lernobjekte oder Reviews.

#### F-PROJ-003 – Lernziele pro Projekt

**Priorität:** SOLL  
Ein Projekt soll Lernziele enthalten können.

Beispiele:

- „Ich möchte technische englische Dokumentation flüssiger lesen.“
- „Ich möchte 500 Linux-Fachbegriffe aktiv beherrschen.“
- „Ich möchte bis September B1-Lesekompetenz erreichen.“

Umsetzung:

- einfache Zielverwaltung,
- Zieltext,
- Kompetenzbereich,
- Zielstatus,
- optionales Zieldatum.

### 8.2 Dokument- und Quellenverwaltung

#### F-DOC-001 – Text manuell einfügen

**Priorität:** MUSS  
Die App muss erlauben, einen Text direkt einzufügen und als SourceDocument zu speichern.

Umsetzung:

- Dialog „Text hinzufügen“.
- Felder: Titel, Sprache, Quelle optional, Text.
- Speicherung als SourceDocument.
- automatische Segmentierung in Absätze.

Akzeptanzkriterien:

- Ein eingefügter Text erscheint im Reader.
- Der Text bleibt nach Neustart erhalten.
- Sehr kurze und längere Texte werden robust behandelt.

#### F-DOC-002 – `.txt` und `.md` importieren

**Priorität:** MUSS  
Die App muss lokale Text- und Markdown-Dateien importieren können.

Umsetzung:

- Datei-Auswahldialog.
- Encoding-Behandlung UTF-8 bevorzugt.
- Speicherung von Titel aus Dateiname oder Metadaten.
- Dateipfad optional als Quelle speichern.

Akzeptanzkriterien:

- Eine UTF-8-Textdatei kann importiert werden.
- Eine Markdown-Datei kann importiert werden.
- Importfehler werden verständlich angezeigt.

#### F-DOC-003 – Quellenmetadaten speichern

**Priorität:** MUSS  
Zu jedem Dokument sollen Quelle, URL, Autor, Lizenzhinweis und Notizen gespeichert werden können.

Begründung:

Scientific Workbench bedeutet nachvollziehbare Arbeit mit Quellen. Auch für Copyright, spätere Veröffentlichung und wissenschaftliche Arbeitsweise sind Metadaten wichtig.

#### F-DOC-004 – PDF-/HTML-/RSS-Import vorbereiten

**Priorität:** SPÄTER, Architektur MUSS vorbereitet werden  
Die App muss Importer über Interfaces anbinden können. V1 implementiert nur Text/Markdown, aber die Architektur muss weitere Importer ermöglichen.

Umsetzung:

```csharp
public interface ISourceDocumentImporter
{
    bool CanImport(string fileNameOrUri);
    Task<ImportedDocument> ImportAsync(ImportRequest request, CancellationToken cancellationToken);
}
```

### 8.3 Reader-Modul

#### F-READ-001 – Dokument im Reader anzeigen

**Priorität:** MUSS  
Die App muss SourceDocuments in einer gut lesbaren Reader-Ansicht anzeigen.

UI-Anforderungen:

- Dokumenttitel,
- Quelle/Metadaten,
- Textbereich,
- Segment-/Absatzanzeige,
- Seitenbereich für Annotationen,
- Möglichkeit zur Auswahl von Text.

#### F-READ-002 – Textsegment auswählen

**Priorität:** MUSS  
Der Nutzer muss Textstellen oder Segmente auswählen können, um Annotationen oder Lernobjekte zu erstellen.

V1-Vereinfachung:

- Auswahl auf Absatz-/Segmentebene ist ausreichend.
- Exakte Zeichenbereichsauswahl kann später verbessert werden.

#### F-READ-003 – Lesesitzung protokollieren

**Priorität:** SOLL  
Die App soll speichern können, wann ein Dokument geöffnet/gelesen wurde.

Felder:

- Dokument,
- Projekt,
- Startzeit,
- Endzeit optional,
- gelesene Segmente optional,
- Notiz optional.

Nutzen:

- Fortschritt sichtbar machen,
- Lernanalyse,
- Motivation durch echte Arbeitsleistung statt Punkte.

### 8.4 Annotationen

#### F-ANN-001 – Annotation erstellen

**Priorität:** MUSS  
Der Nutzer muss eine Annotation zu einem Dokument oder Segment erstellen können.

Annotationstypen V1:

- Übersetzung,
- Worterklärung,
- Grammatiknotiz,
- fachliche Notiz,
- Frage/Unklarheit,
- persönlicher Merksatz.

#### F-ANN-002 – Annotation bearbeiten und archivieren

**Priorität:** MUSS  
Annotationen sollen bearbeitet und archiviert werden können. Harte Löschung nur später mit Bestätigung und Backup.

#### F-ANN-003 – Annotation zu Lernobjekt umwandeln

**Priorität:** MUSS  
Aus einer Annotation muss ein LearningItem erzeugt werden können.

Beispiel:

- Markierter Ausdruck: `to deploy an application`
- Annotation: „eine Anwendung bereitstellen/ausrollen“
- Lernobjekt: Phrase, FrontText: `to deploy an application`, BackText: „eine Anwendung bereitstellen“, ContextText aus dem Originalsatz.

#### F-ANN-004 – Annotationen filtern

**Priorität:** SOLL  
Annotationen sollen nach Typ, Projekt, Dokument, Tag und Wichtigkeit filterbar sein.

### 8.5 Lernobjekte

#### F-ITEM-001 – Lernobjekt manuell erstellen

**Priorität:** MUSS  
Der Nutzer muss ein Lernobjekt manuell erstellen können.

Felder:

- Typ,
- Vorderseite/Prompt,
- Rückseite/Antwort,
- Kontext,
- Erklärung,
- Tags,
- Kompetenzbereich,
- Schwierigkeit.

#### F-ITEM-002 – Lernobjekt aus Text/Annotation erstellen

**Priorität:** MUSS  
Der Nutzer muss aus markierten Textstellen und Annotationen Lernobjekte erzeugen können.

#### F-ITEM-003 – Lernobjektarten unterstützen

**Priorität:** MUSS für Basisarten, SOLL für weitere  
V1 unterstützt mindestens:

- Word,
- Phrase,
- Sentence,
- Cloze,
- GrammarPattern,
- Fachbegriff.

Später:

- ListeningItem,
- PronunciationItem,
- WritingPrompt,
- DialoguePrompt.

#### F-ITEM-004 – Kontext und Quelle erhalten

**Priorität:** MUSS  
Jedes aus einer Quelle erzeugte Lernobjekt muss den Kontext und die Quelle behalten können.

Begründung:

Das ist ein entscheidender Unterschied zu einfachen Vokabellisten. Fachliche Sprachkompetenz entsteht nicht nur durch isolierte Übersetzungen, sondern durch Nutzungskontext.

#### F-ITEM-005 – Lernobjekte suchen und filtern

**Priorität:** MUSS  
Lernobjekte müssen nach Projekt, Sprache, Typ, Tag, Quelle, Fälligkeit, Schwierigkeit und Archivstatus filterbar sein.

### 8.6 Spaced-Repetition-Engine

#### F-SRS-001 – ReviewState für Lernobjekte erzeugen

**Priorität:** MUSS  
Für jedes neue wiederholbare Lernobjekt wird ein ReviewState angelegt.

#### F-SRS-002 – Fällige Lernobjekte ermitteln

**Priorität:** MUSS  
Die App muss fällige Lernobjekte ermitteln können.

Filter:

- Projekt,
- Sprache,
- Fälligkeit bis heute,
- Übungsart,
- Maximalanzahl pro Session.

#### F-SRS-003 – Review-Ergebnis bewerten

**Priorität:** MUSS  
Der Nutzer bewertet nach einer Antwort:

- Again,
- Hard,
- Good,
- Easy.

Die Bewertung aktualisiert ReviewState und erzeugt ReviewAttempt.

#### F-SRS-004 – Algorithmus austauschbar halten

**Priorität:** MUSS  
Die Wiederholungslogik muss über ein Interface abstrahiert werden.

Beispiel:

```csharp
public interface ISpacedRepetitionScheduler
{
    ReviewState Schedule(ReviewState currentState, ReviewRating rating, DateTime reviewedAt);
}
```

#### F-SRS-005 – Algorithmusversion speichern

**Priorität:** SOLL  
ReviewAttempt soll speichern, mit welcher Algorithmusversion der Review bewertet wurde. Dies ist wichtig, falls der Algorithmus später geändert wird.

### 8.7 Review- und Übungssessions

#### F-REV-001 – Review-Session starten

**Priorität:** MUSS  
Der Nutzer kann eine Wiederholungssession starten.

Parameter:

- Projekt,
- maximale Anzahl Karten,
- Übungsmodus,
- fällige oder neue Objekte,
- gemischte Session ja/nein.

#### F-REV-002 – Frage anzeigen, Antwort aufdecken

**Priorität:** MUSS  
Basisablauf:

1. Prompt anzeigen.
2. Nutzer versucht Antwort mental oder schriftlich.
3. Antwort aufdecken.
4. Nutzer bewertet Ergebnis.
5. Nächstes Lernobjekt.

#### F-REV-003 – Schriftliche Antwort optional speichern

**Priorität:** SOLL  
Bei freien Antworten kann der Nutzer seine Antwort eingeben. Diese kann für Reflexion und Fehleranalyse gespeichert werden.

#### F-REV-004 – Cloze-Übungen

**Priorität:** SOLL  
Cloze-Lernobjekte sollen Lücken im Satz anzeigen.

Beispiel:

- Satz: `The server was deployed automatically.`
- Cloze: `The server was [...] automatically.`

#### F-REV-005 – Fehlernotiz nach Review

**Priorität:** SOLL  
Nach schwierigen oder falschen Antworten soll der Nutzer eine kurze Notiz ergänzen können.

### 8.8 Lernjournal und Reflexion

#### F-JOUR-001 – Journaleintrag erstellen

**Priorität:** MUSS  
Der Nutzer kann einen Journaleintrag erstellen.

Felder:

- Datum,
- Projekt optional,
- Titel,
- Inhalt,
- Schwierigkeit,
- Strategie,
- nächste Aktion,
- Tags.

#### F-JOUR-002 – Reflexionsfragen anbieten

**Priorität:** SOLL  
Die App soll optionale Prompts anbieten:

- Was war heute schwierig?
- Was konnte ich aktiv erinnern?
- Welche Textstellen habe ich verstanden?
- Welche Strategie hat funktioniert?
- Was möchte ich beim nächsten Mal wiederholen?

#### F-JOUR-003 – Journal mit Lernereignissen verbinden

**Priorität:** SOLL  
Ein Journaleintrag kann mit Dokumenten, Lernobjekten oder Review-Sessions verknüpft werden.

### 8.9 Lernanalyse und Dashboard

#### F-ANA-001 – Dashboard anzeigen

**Priorität:** MUSS  
Das Dashboard zeigt einen Überblick:

- aktive Projekte,
- heute fällige Reviews,
- zuletzt gelesene Dokumente,
- neue Annotationen,
- letzte Lernsession,
- einfache Wochenübersicht.

#### F-ANA-002 – Lernfortschritt nach Kompetenzbereich

**Priorität:** SOLL  
Die App zeigt einfache Metriken:

- Anzahl Lernobjekte pro SkillArea,
- Review-Erfolgsquote,
- fällige Wiederholungen,
- schwierige Inhalte,
- gelesene Dokumente,
- Anzahl Annotationen,
- Journalaktivität.

#### F-ANA-003 – Schwierige Lernobjekte erkennen

**Priorität:** SOLL  
Lernobjekte mit häufigen Fehlversuchen oder niedriger Bewertung sollen auffindbar sein.

### 8.10 Export, Backup und Datenhoheit

#### F-EXP-001 – Markdown-Export

**Priorität:** MUSS  
Die App muss Projekte oder ausgewählte Inhalte als Markdown exportieren können.

Exportierbar:

- Projektübersicht,
- Dokumentliste,
- Annotationen,
- Lernobjekte,
- Journal,
- einfache Lernstatistik.

#### F-EXP-002 – Backup erstellen

**Priorität:** MUSS  
Die App muss ein lokales Backup erstellen können.

Backup-Inhalt:

- SQLite-Datenbank,
- exportierte Metadaten,
- optional Dokumentdateien,
- Version/Schema-Information.

#### F-EXP-003 – Datenportabilität

**Priorität:** SOLL  
Langfristig sollen Daten nicht in einem unverständlichen Format gefangen sein.

Sinnvolle Formate:

- Markdown,
- JSON,
- CSV für Lernobjekte,
- SQLite als lokaler Hauptspeicher.

### 8.11 Einstellungen

#### F-SET-001 – App-Einstellungen

**Priorität:** MUSS  
Speicherort, Theme, Standardsprachen und einfache Lernpräferenzen sollen konfigurierbar sein.

#### F-SET-002 – Datenschutzmodus

**Priorität:** SOLL  
Der Nutzer soll festlegen können, ob sensible Inhalte in Logs ausgeschlossen werden. Für SASD sollte dies der Standard sein.

### 8.12 KI- und Audio-Vorbereitung

#### F-AI-001 – KI-Adapter vorbereiten

**Priorität:** SPÄTER, Architektur vorbereiten  
KI-Funktionen dürfen nicht direkt in der Domain stecken. Es wird ein Adaptermodell vorbereitet.

Mögliche spätere KI-Funktionen:

- Satz erklären,
- Grammatik analysieren,
- vereinfachte Version erzeugen,
- Beispielssätze erzeugen,
- Lernobjekte vorschlagen,
- Dialogtraining,
- Schreibfeedback.

#### F-AUDIO-001 – Audio-Adapter vorbereiten

**Priorität:** SPÄTER, Architektur vorbereiten  
Aussprache, TTS, STT und Shadowing werden vorbereitet, aber nicht als V1-Pflicht umgesetzt.

---

## 9. Nichtfunktionale Anforderungen

### 9.1 Wartbarkeit

Die Anwendung muss gut wartbar sein. Das bedeutet:

- kleine, verständliche Klassen,
- klare Verantwortlichkeiten,
- keine Geschäftslogik in UI-Eventhandlern,
- XML-Kommentare für öffentliche Klassen und wichtige Methoden,
- klare Namensgebung,
- konsistente Ordnerstruktur,
- Tests für Kernlogik,
- Dokumentation im Repository.

### 9.2 Datenschutz und lokale Datenhoheit

Die App speichert Lerndaten lokal. Ohne ausdrückliche spätere Entscheidung werden keine Daten in eine Cloud übertragen.

Besonders zu schützen:

- persönliche Lernnotizen,
- importierte Texte,
- fachliche Dokumente,
- Fehlerhistorie,
- Lernjournal,
- spätere Audioaufnahmen,
- spätere KI-Prompts.

Regeln:

- Logs dürfen keine vollständigen Lerntexte, Journalinhalte oder Nutzerantworten enthalten.
- Fehlerlogs enthalten technische Informationen, aber keine sensiblen Inhalte.
- KI-Funktionen müssen später transparent anzeigen, welche Daten gesendet werden.
- Backup bleibt lokal, solange keine Cloud-Funktion explizit entwickelt wird.

### 9.3 Robustheit

Die App darf bei fehlerhaften Texten, leeren Eingaben, beschädigten Importdateien oder fehlenden Schreibrechten nicht unkontrolliert abstürzen.

Erforderlich:

- Eingabevalidierung,
- verständliche Fehlermeldungen,
- try/catch an Infrastrukturgrenzen,
- keine stillen Datenverluste,
- Backup vor späteren Migrationen,
- Migrationen versionieren.

### 9.4 Performance

V1 muss typische lokale Lernprojekte flüssig bedienen.

Orientierungswerte:

- 10.000 Lernobjekte sollen grundsätzlich verwaltbar sein.
- 1.000 Dokumente sollen in der Datenbank abbildbar sein.
- Reader-Ansicht muss bei normalen Texten sofort reagieren.
- Lange Dokumente sollen später virtualisiert/segmentiert geladen werden.

### 9.5 Erweiterbarkeit

Die Architektur muss spätere Module erlauben:

- PDF-Import,
- HTML/RSS-Import,
- Audio,
- KI,
- CEFR-Mapping,
- mobile Synchronisation,
- Kursmodus,
- Lehrer-/Coach-Modus,
- Lernpfadgenerator,
- Anki-Export,
- Forschungs-/Auswertungsmodus.

### 9.6 Testbarkeit

Kernlogik muss ohne UI testbar sein.

Insbesondere:

- SRS-Algorithmus,
- Review-Auswahl,
- ReviewState-Aktualisierung,
- LearningItem-Erzeugung,
- Annotationserzeugung,
- Importlogik für einfache Texte,
- Exportlogik,
- Analytics-Berechnungen.

### 9.7 Bedienbarkeit

Die App soll ruhig, professionell und technisch klar wirken. Sie soll nicht verspielt, überladen oder kindlich erscheinen.

UI-Prinzipien:

- klare Navigation,
- Dashboard als Einstieg,
- Reader mit Seitenteil für Annotationen,
- Review-Session ohne Ablenkung,
- Fortschritt sichtbar, aber nicht manipulativ,
- Kontextmenüs für produktives Arbeiten,
- Tastaturbedienung für Power-User.

### 9.8 Barrierearmut

Sinnvoll für V1:

- ausreichende Schriftgrößen,
- skalierbare UI,
- gute Kontraste,
- Tastaturkürzel,
- keine rein farbcodierten Statusinformationen,
- später Screenreader-Prüfung.

---

## 10. Datenmodell V1

### 10.1 Datenbankstrategie

SQLite wird als lokaler Hauptspeicher genutzt. Die Datenbank liegt standardmäßig unter:

```text
%LocalAppData%\SASD-GmbH\ScientificLanguageLearning\data\language-learning.db
```

Zusätzlich werden Backups unter einem gesonderten Verzeichnis abgelegt:

```text
%LocalAppData%\SASD-GmbH\ScientificLanguageLearning\backups\
```

Der Pfad soll später konfigurierbar sein.

### 10.2 Tabellenübersicht

Vorgeschlagene Tabellen für V1:

- `learning_projects`
- `language_profiles`
- `source_documents`
- `text_segments`
- `annotations`
- `learning_items`
- `review_states`
- `review_attempts`
- `review_sessions`
- `journal_entries`
- `skill_events`
- `tags`
- `tag_links`
- `app_settings`
- `schema_migrations`

### 10.3 Beispieltabellen

#### `learning_projects`

| Feld | Typ | Beschreibung |
|---|---|---|
| id | TEXT PK | GUID/UUID |
| name | TEXT NOT NULL | Projektname |
| description | TEXT | Beschreibung |
| target_language | TEXT NOT NULL | Lernsprache |
| base_language | TEXT NOT NULL | Ausgangssprache |
| target_level | TEXT | z. B. A2, B1, B2 |
| is_archived | INTEGER NOT NULL | 0/1 |
| created_at | TEXT NOT NULL | ISO-Zeit |
| updated_at | TEXT NOT NULL | ISO-Zeit |

#### `source_documents`

| Feld | Typ | Beschreibung |
|---|---|---|
| id | TEXT PK | Dokument-ID |
| project_id | TEXT FK | Lernprojekt |
| title | TEXT NOT NULL | Titel |
| source_name | TEXT | Quelle |
| source_url | TEXT | URL |
| author | TEXT | Autor |
| license_note | TEXT | Lizenzhinweis |
| language | TEXT NOT NULL | Sprache |
| document_type | TEXT NOT NULL | Manual, PlainText, Markdown |
| original_text | TEXT NOT NULL | Originaltext |
| notes | TEXT | Notizen |
| is_archived | INTEGER NOT NULL | Archivstatus |
| created_at | TEXT NOT NULL | Erstellzeit |
| updated_at | TEXT NOT NULL | Änderungszeit |

#### `learning_items`

| Feld | Typ | Beschreibung |
|---|---|---|
| id | TEXT PK | Lernobjekt-ID |
| project_id | TEXT FK | Projekt |
| source_document_id | TEXT FK NULL | Quelle optional |
| annotation_id | TEXT FK NULL | Ursprung optional |
| item_type | TEXT NOT NULL | Word, Phrase, Sentence, Cloze usw. |
| front_text | TEXT NOT NULL | Frage/Prompt |
| back_text | TEXT NOT NULL | Antwort |
| context_text | TEXT | Kontext |
| example_sentence | TEXT | Beispielsatz |
| explanation | TEXT | Erklärung |
| notes | TEXT | Notizen |
| skill_area | TEXT | Kompetenzbereich |
| difficulty | INTEGER | Nutzer-/Systemschwierigkeit |
| is_archived | INTEGER NOT NULL | Archivstatus |
| created_at | TEXT NOT NULL | Erstellzeit |
| updated_at | TEXT NOT NULL | Änderungszeit |

#### `review_states`

| Feld | Typ | Beschreibung |
|---|---|---|
| learning_item_id | TEXT PK/FK | Lernobjekt |
| state | TEXT NOT NULL | New, Learning, Review, Relearning |
| due_at | TEXT NOT NULL | nächste Fälligkeit |
| last_reviewed_at | TEXT | letzte Wiederholung |
| interval_days | REAL NOT NULL | Intervall |
| ease_factor | REAL NOT NULL | Leichtigkeitswert |
| consecutive_successes | INTEGER NOT NULL | Erfolgsserie |
| failure_count | INTEGER NOT NULL | Fehlerzahl |
| total_review_count | INTEGER NOT NULL | Gesamtzahl Reviews |
| last_rating | TEXT | letzte Bewertung |

#### `review_attempts`

| Feld | Typ | Beschreibung |
|---|---|---|
| id | TEXT PK | Versuch-ID |
| learning_item_id | TEXT FK | Lernobjekt |
| review_session_id | TEXT FK NULL | Session |
| reviewed_at | TEXT NOT NULL | Zeitpunkt |
| review_mode | TEXT NOT NULL | Recognition, Recall, Cloze usw. |
| user_answer | TEXT | Nutzerantwort optional |
| correct_answer_snapshot | TEXT | Antwort zum Zeitpunkt des Reviews |
| rating | TEXT NOT NULL | Again, Hard, Good, Easy |
| was_correct | INTEGER | 0/1 optional |
| response_time_ms | INTEGER | Antwortzeit optional |
| notes | TEXT | Fehlernotiz |
| algorithm_version | TEXT | SRS-Version |

### 10.4 IDs und Zeitstempel

- IDs werden als GUID/UUID-Strings gespeichert.
- Zeitstempel werden als ISO-8601-Strings gespeichert.
- Alle wichtigen Tabellen erhalten `created_at` und `updated_at`.
- Harte Löschungen werden in V1 vermieden; stattdessen `is_archived`.

### 10.5 Migrationen

Die Datenbank erhält eine Migrationstabelle:

```text
schema_migrations
- id
- version
- name
- applied_at
```

Jede Schemaänderung bekommt eine eigene Migration. Vor produktiven Migrationen soll ein Backup erstellt werden.

---

## 11. Application Services und Use Cases

### 11.1 `LearningProjectService`

Aufgaben:

- Projekte anlegen,
- Projekte bearbeiten,
- Projekte archivieren,
- aktive Projekte laden,
- Projektübersicht erzeugen.

Keine UI-Logik. Keine direkte SQLite-Nutzung.

### 11.2 `SourceDocumentService`

Aufgaben:

- Dokumente anlegen,
- Text importieren,
- Dokumente laden,
- Dokumente archivieren,
- Segmente erzeugen,
- Dokumentmetadaten verwalten.

### 11.3 `AnnotationService`

Aufgaben:

- Annotationen erstellen,
- Annotationen bearbeiten,
- Annotationen archivieren,
- Annotationen pro Dokument laden,
- Lernobjekt aus Annotation vorbereiten.

### 11.4 `LearningItemService`

Aufgaben:

- Lernobjekte erstellen,
- Lernobjekte aus Annotationen erzeugen,
- Lernobjekte bearbeiten,
- Lernobjekte archivieren,
- Lernobjekte suchen und filtern,
- ReviewState beim Erstellen initialisieren.

### 11.5 `ReviewSessionService`

Aufgaben:

- fällige Lernobjekte auswählen,
- Session starten,
- ReviewAttempt speichern,
- ReviewState aktualisieren,
- Session abschließen,
- einfache Session-Statistik erzeugen.

### 11.6 `SpacedRepetitionService`

Aufgaben:

- ReviewState berechnen,
- Rating interpretieren,
- nächste Fälligkeit setzen,
- Algorithmusversion verwalten.

### 11.7 `LearningJournalService`

Aufgaben:

- Journaleinträge erstellen,
- Einträge bearbeiten,
- Einträge suchen,
- Einträge mit Projekten/Sessions verknüpfen.

### 11.8 `LearningAnalyticsService`

Aufgaben:

- Dashboarddaten erzeugen,
- fällige Reviews zählen,
- schwierige Lernobjekte erkennen,
- Review-Erfolgsquoten berechnen,
- Aktivitätsübersicht erzeugen.

### 11.9 `ExportService`

Aufgaben:

- Markdown-Export,
- CSV-Export später,
- Projektbericht erzeugen,
- Journal exportieren,
- Lernobjekte exportieren.

### 11.10 `BackupService`

Aufgaben:

- Backup erzeugen,
- Backup benennen,
- Backupintegrität prüfen,
- spätere Wiederherstellung vorbereiten.

---

## 12. UI-Konzept

### 12.1 Hauptnavigation

Die App erhält eine ruhige linke Navigation oder obere Hauptnavigation mit folgenden Bereichen:

- Dashboard,
- Projekte,
- Reader,
- Lernobjekte,
- Wiederholen,
- Journal,
- Analyse,
- Einstellungen.

### 12.2 Dashboard

Das Dashboard ist der Einstieg.

Anzeigen:

- aktive Lernprojekte,
- heute fällige Reviews,
- zuletzt geöffnete Dokumente,
- zuletzt erstellte Annotationen,
- letzte Journaleinträge,
- Wochenaktivität.

Aktionen:

- Neues Projekt,
- Text hinzufügen,
- Review starten,
- Journal schreiben.

### 12.3 Projektansicht

Die Projektansicht zeigt:

- Projektliste,
- Projektdetails,
- Dokumente im Projekt,
- Lernobjektanzahl,
- fällige Reviews,
- letzte Aktivität.

Aktionen:

- Projekt anlegen,
- bearbeiten,
- archivieren,
- Dokument hinzufügen,
- Review für Projekt starten.

### 12.4 Reader-Ansicht

Die Reader-Ansicht ist ein Kernbildschirm.

Layout:

```text
+---------------------------------------------------------+
| Dokumenttitel / Quelle / Aktionen                       |
+-------------------------------+-------------------------+
|                               | Annotationen            |
| Lesetext / Segmente           | - Übersetzungen         |
|                               | - Grammatiknotizen      |
| markierte Stelle              | - Fragen                |
|                               | - Lernobjekt erzeugen   |
+-------------------------------+-------------------------+
```

Aktionen:

- Annotation erstellen,
- Lernobjekt erstellen,
- Segment markieren,
- Quelle anzeigen,
- Dokumentnotiz bearbeiten.

### 12.5 Lernobjektansicht

Zeigt Lernobjekte tabellarisch oder als Kartenliste.

Filter:

- Projekt,
- Typ,
- SkillArea,
- Tag,
- Fälligkeit,
- Schwierigkeit,
- Quelle,
- Archivstatus.

Aktionen:

- Lernobjekt anlegen,
- bearbeiten,
- archivieren,
- sofort wiederholen,
- Quelle öffnen.

### 12.6 Review-Ansicht

Fokusmodus ohne Ablenkung.

Ablauf:

1. Frage/Prompt.
2. Kontext optional einblendbar.
3. Antwort aufdecken.
4. Bewertung Again/Hard/Good/Easy.
5. Notiz optional.
6. Nächstes Objekt.

Nach Session:

- Anzahl wiederholt,
- richtig/schwierig,
- nächste Fälligkeiten,
- schwierige Elemente.

### 12.7 Journal-Ansicht

Zeigt Journaleinträge chronologisch.

Funktionen:

- Eintrag schreiben,
- Projektbezug,
- Reflexionsfragen,
- Tags,
- Suche,
- Verknüpfung zu Session optional.

### 12.8 Analyse-Ansicht

V1 einfach halten:

- fällige Reviews,
- Review-Verlauf,
- schwierige Lernobjekte,
- Aktivität nach Tagen,
- Lernobjekte nach SkillArea,
- Dokument-/Annotationen-Statistik.

Keine überkomplexe Statistik in V1.

---

## 13. SRS-Algorithmus V1

### 13.1 Ziel

Der Algorithmus soll einfach, nachvollziehbar und testbar sein. Er soll nicht behaupten, perfekt wissenschaftlich optimal zu sein, sondern eine solide Grundlage liefern.

### 13.2 Initialwerte

Für neue Lernobjekte:

- State: `New`
- DueAt: sofort oder nächster geplanter Review
- IntervalDays: 0
- EaseFactor: 2.5
- ConsecutiveSuccesses: 0
- FailureCount: 0
- TotalReviewCount: 0

### 13.3 Rating-Regeln V1

Vereinfachte Regeln:

- **Again:** Intervall zurücksetzen, State Learning/Relearning, DueAt sehr bald.
- **Hard:** kleines Intervall, EaseFactor leicht reduzieren.
- **Good:** normales Intervall erhöhen.
- **Easy:** größeres Intervall, EaseFactor leicht erhöhen.

Beispiel:

```text
Again: interval = 0.02 Tage oder später am gleichen Tag
Hard:  interval = max(1, interval * 1.2)
Good:  interval = max(1, interval * easeFactor)
Easy:  interval = max(2, interval * easeFactor * 1.3)
```

Die genauen Werte sollen in Tests festgelegt und dokumentiert werden. Wichtig ist die Austauschbarkeit.

### 13.4 Warum kein perfekter Algorithmus in V1?

Ein perfekter Algorithmus ist weniger wichtig als:

- korrekte Datenhaltung,
- gute Review-Historie,
- testbare Schnittstellen,
- spätere Austauschbarkeit,
- verständliche Nutzerführung.

Wenn später genügend Review-Daten vorhanden sind, kann der Algorithmus verbessert werden.

---

## 14. Import- und Exportkonzept

### 14.1 Import V1

V1-Importer:

- manueller Text,
- `.txt`,
- `.md`.

Importer geben ein neutrales `ImportedDocument` zurück. Die Application-Schicht entscheidet, wie daraus SourceDocument und TextSegments entstehen.

### 14.2 Segmentierung

V1:

- Markdown-Headings erkennen optional,
- Absätze anhand leerer Zeilen,
- Listenpunkte optional,
- keine perfekte Satzsegmentierung.

Später:

- sprachabhängige Satzsegmentierung,
- PDF-Struktur,
- HTML-Cleaning,
- Transkriptsegmentierung.

### 14.3 Export V1

Export nach Markdown:

- Projektbericht,
- Dokumentliste,
- Annotationen,
- Lernobjekte,
- Review-Statistik,
- Journal.

Export soll sauber lesbar sein und als SASD-Dokumentation dienen können.

### 14.4 Anki-Export später

Ein späterer Export nach Anki/CSV ist sinnvoll, aber nicht V1-Pflicht. Die Datenstruktur soll jedoch so gestaltet sein, dass `front_text`, `back_text`, `context_text`, `tags` und `source` leicht exportiert werden können.

---

## 15. Logging, Fehlerbehandlung und Datenschutz

### 15.1 Logging

Die App soll technische Ereignisse protokollieren:

- Start/Stop,
- Datenbankinitialisierung,
- Migrationen,
- Importversuche,
- Backup-Erstellung,
- technische Fehler.

Nicht in Logs:

- vollständige Lerntexte,
- Journalinhalte,
- Nutzerantworten,
- private Notizen,
- spätere Audioinhalte,
- KI-Prompt-Inhalte ohne expliziten Debugmodus.

### 15.2 Fehlerbehandlung

Fehler werden dort behandelt, wo sie sinnvoll erklärt werden können:

- Infrastructure fängt technische Fehler und wirft aussagekräftige Application-Exceptions oder Result-Objekte.
- Application validiert fachliche Regeln.
- UI zeigt verständliche Meldungen.

Keine stillen Fehler.

### 15.3 Backup vor riskanten Aktionen

Vor späteren Migrationen oder Massenänderungen soll ein Backup angeboten oder automatisch erstellt werden.

---

## 16. Teststrategie

### 16.1 Domain-Tests

Zu testen:

- Entity-Erzeugung,
- Validierung,
- ReviewState-Regeln,
- LearningItem-Typen,
- Archivierungslogik.

### 16.2 Application-Tests

Zu testen:

- Projektanlage,
- Dokumentanlage,
- Annotationserstellung,
- Lernobjekt aus Annotation,
- Review-Session,
- SRS-Aktualisierung,
- Journalanlage,
- Dashboardberechnungen.

### 16.3 Infrastructure-Tests

Zu testen:

- SQLite-Repositories,
- Migrationen,
- Speichern und Laden,
- Backup,
- Textimport,
- Markdown-Export.

### 16.4 UI-Tests

Für V1 reichen manuelle UI-Tests plus dokumentierte Testfälle. Automatisierte UI-Tests können später ergänzt werden.

### 16.5 Mindestprüfungen pro Phase

Jede Phase sollte mindestens ausführen:

```text
dotnet clean
dotnet restore
dotnet build
dotnet test
```

Zusätzlich:

- App starten,
- einfache manuelle Smoke-Tests,
- Commit mit nachvollziehbarer Message,
- kurze Phasendokumentation.

---

## 17. Entwicklungsphasen

### Phase 0 – Repository, Solution und Application Shell

Ziele:

- Repository-Struktur,
- Solution,
- Projekte Domain/Application/Infrastructure/App/Tests,
- einfache WPF-Shell,
- Logging-Basis,
- README,
- erste ADRs.

Nicht enthalten:

- fachliche Funktionalität.

Akzeptanz:

- Solution baut.
- Tests laufen.
- App startet mit leerem Hauptfenster und Navigation.

### Phase 1 – Projektverwaltung und SQLite-Basis

Ziele:

- SQLite-Anbindung,
- Migration 001,
- LearningProject Domain + Repository,
- Projektliste,
- Projekt anlegen/bearbeiten/archivieren.

Akzeptanz:

- Projekt bleibt nach Neustart erhalten.
- Keine direkte DB-Logik in UI.

### Phase 2 – Dokumentverwaltung und einfacher Reader

Ziele:

- SourceDocument,
- Textimport manuell/.txt/.md,
- Segmentierung in Absätze,
- Reader-Ansicht,
- Dokumentliste pro Projekt.

Akzeptanz:

- Text importierbar.
- Text im Reader sichtbar.
- Neustart lädt Dokumente wieder.

### Phase 3 – Annotationen

Ziele:

- Annotationen zu Dokument/Segment,
- Annotationstypen,
- Bearbeiten/Archivieren,
- Anzeige im Reader-Seitenbereich.

Akzeptanz:

- Annotationen bleiben erhalten.
- Reader zeigt passende Annotationen.

### Phase 4 – Lernobjekte

Ziele:

- LearningItem-Modell,
- manuelle Erstellung,
- Erstellung aus Annotation,
- Suche/Filter,
- erste Lernobjektliste.

Akzeptanz:

- Lernobjekte mit Kontext und Quelle speicherbar.
- Lernobjekt aus Annotation erzeugbar.

### Phase 5 – Spaced Repetition und Review-Sessions

Ziele:

- ReviewState,
- ReviewAttempt,
- SRS-Algorithmus V1,
- fällige Reviews,
- Review-Session-UI.

Akzeptanz:

- Fällige Items werden angezeigt.
- Bewertungen ändern DueAt und Intervall.
- ReviewAttempt wird protokolliert.

### Phase 6 – Journal und Metakognition

Ziele:

- Lernjournal,
- Reflexionsfragen,
- Projektbezug,
- Suche/Filter.

Akzeptanz:

- Journaleinträge bleiben erhalten.
- Einträge können projektbezogen gespeichert werden.

### Phase 7 – Dashboard und Analyse

Ziele:

- Dashboard,
- fällige Reviews,
- letzte Dokumente,
- Aktivitätsübersicht,
- schwierige Lernobjekte.

Akzeptanz:

- Dashboard zeigt reale Daten.
- Analyseberechnungen sind getestet.

### Phase 8 – Export, Backup und Dokumentation

Ziele:

- Markdown-Export,
- lokales Backup,
- Projektbericht,
- vollständige Benutzerdokumentation V0.1,
- Entwicklerdokumentation.

Akzeptanz:

- Backup-Datei erzeugbar.
- Markdown-Export lesbar.
- Dokumentation beschreibt Bedienung und Architektur.

### Phase 9 – Usability-Stabilisierung

Ziele:

- Kontextmenüs,
- Tastaturkürzel,
- bessere Empty States,
- Fehlermeldungen,
- Filterverbesserungen,
- Layoutpolitur.

Akzeptanz:

- App ist für längeres Arbeiten angenehmer.
- Keine neuen fachlichen Großfeatures.

### Phase 10 – V1-Konsolidierung

Ziele:

- Bugs beheben,
- Tests erweitern,
- Datenmodell prüfen,
- Dokumentation konsolidieren,
- Release-Notizen,
- Tag `v0.1.0` oder vergleichbar.

---

## 18. Architekturentscheidungen und Begründungen

### 18.1 Warum WPF statt WinForms?

WPF eignet sich besser für:

- Reader mit Split Views,
- Datenbindung,
- Listen/Filter,
- flexible Layouts,
- spätere visuelle Analyse,
- Themes,
- skalierbare UI.

WinForms wäre für einfache CRUD-Tools ausreichend, aber für eine Reader-/Workbench-Anwendung langfristig weniger geeignet.

### 18.2 Warum SQLite?

SQLite ist geeignet, weil:

- lokal,
- robust,
- einfach zu sichern,
- keine Serverinstallation,
- gut testbar,
- für Einzelplatzanwendung ausreichend,
- später migrierbar.

### 18.3 Warum keine KI im Kern?

KI-Funktionen sind attraktiv, aber sie bringen Risiken:

- Datenschutz,
- Kosten,
- Abhängigkeit von Anbietern,
- instabile Antworten,
- rechtliche Fragen,
- schwerere Tests.

Deshalb wird KI als Adapter vorbereitet, aber der Kern bleibt ohne KI funktionsfähig.

### 18.4 Warum LearningItem statt Vokabelkarte?

Eine Vokabelkarte ist zu eng. Das System muss Wörter, Sätze, Phrasen, Grammatikmuster, Fachbegriffe, Clozes, Ausspracheeinheiten und Schreibprompts abbilden können. `LearningItem` ist deshalb das allgemeinere Konzept.

### 18.5 Warum keine harte Löschung in V1?

Lernhistorie ist wertvoll. Versehentlich gelöschte Projekte, Dokumente oder Reviews können später Analyse und Vertrauen beschädigen. Archivierung ist sicherer.

---

## 19. Qualitätsregeln für die Entwicklung

### 19.1 Codequalität

- Jede öffentliche Klasse erhält XML-Kommentar.
- Wichtige Methoden erhalten verständliche Kommentare.
- Keine übergroßen Klassen.
- Keine Geschäftslogik in UI-Eventhandlern.
- Services sollen klein und testbar bleiben.
- Methoden sollen klare Namen haben.
- Fehlerfälle werden bewusst behandelt.

### 19.2 Dokumentationsqualität

Jede Phase erhält ein kurzes Dokument unter `docs/phases/`:

```text
docs/phases/000_Phase_0_Application_Shell.md
docs/phases/010_Phase_1_Project_And_SQLite.md
...
```

Inhalt:

- Ziel der Phase,
- umgesetzte Funktionen,
- geänderte Dateien,
- Tests,
- bekannte Einschränkungen,
- nächste Schritte.

### 19.3 Commit-Regeln

Commit-Messages sollen fachlich und nachvollziehbar sein:

- `chore: create application shell`
- `feat: add learning project management`
- `feat: add source document reader`
- `feat: add spaced repetition review sessions`
- `docs: add phase 3 annotation documentation`
- `fix: preserve review state after restart`

---

## 20. Risiken und Gegenmaßnahmen

### 20.1 Zu großer Scope

Risiko: Die App wird zu groß, weil Reader, SRS, Audio, KI, Community und Kurse gleichzeitig entstehen sollen.

Gegenmaßnahme:

- V1 strikt lokal und textbasiert halten.
- KI/Audio/Community nur vorbereiten.
- Phasen klein halten.

### 20.2 Schlechte Datenmodellentscheidung

Risiko: Zu enge Vokabelkartenstruktur verhindert spätere Erweiterungen.

Gegenmaßnahme:

- LearningItem allgemein modellieren.
- Quelle, Kontext, Typ, SkillArea und ReviewState trennen.

### 20.3 SRS zu komplex oder zu simpel

Risiko: Algorithmus wird entweder unverständlich oder nicht nützlich.

Gegenmaßnahme:

- V1 einfach, testbar, austauschbar.
- ReviewAttempt-Historie speichern.
- Algorithmusversion speichern.

### 20.4 Datenschutzprobleme bei KI

Risiko: Lerntexte oder private Notizen werden an externe KI-Anbieter gesendet.

Gegenmaßnahme:

- V1 ohne KI-Pflicht.
- Spätere KI-Funktionen mit transparenter Einwilligung.
- KI-Adapter kapseln.

### 20.5 Urheberrecht bei importierten Texten

Risiko: Nutzer importieren geschützte Inhalte und exportieren/teilen sie.

Gegenmaßnahme:

- Quelle und Lizenzhinweis speichern.
- Exporthinweise.
- Keine öffentliche Sharing-Funktion in V1.

### 20.6 UI wird zu technisch

Risiko: Die App wird fachlich stark, aber unfreundlich.

Gegenmaßnahme:

- Dashboard und klare Arbeitsabläufe.
- Reader als Kern-UX sauber gestalten.
- Review-Session einfach halten.
- Empty States und Hilfetexte.

---

## 21. Akzeptanzkriterien für V1

V1 gilt als erreicht, wenn folgende Punkte erfüllt sind:

1. Die App startet stabil als Windows-Desktop-Anwendung.
2. Es können Lernprojekte angelegt, bearbeitet und archiviert werden.
3. Texte können manuell oder aus `.txt`/`.md` importiert werden.
4. Dokumente können im Reader gelesen werden.
5. Annotationen können erstellt, bearbeitet und archiviert werden.
6. Aus Annotationen können Lernobjekte erzeugt werden.
7. Lernobjekte können gesucht, gefiltert und bearbeitet werden.
8. Jedes Lernobjekt kann einen ReviewState besitzen.
9. Fällige Reviews können als Session durchgeführt werden.
10. Review-Ergebnisse aktualisieren den ReviewState.
11. ReviewAttempts werden gespeichert.
12. Ein Lernjournal ist verfügbar.
13. Ein Dashboard zeigt reale Projektdaten.
14. Markdown-Export funktioniert.
15. Lokales Backup funktioniert.
16. Build und Tests laufen erfolgreich.
17. Die Kernlogik ist ohne UI testbar.
18. Die Dokumentation beschreibt Installation, Architektur und Bedienung.
19. Es gibt keine direkte Datenbanklogik in der UI.
20. Logs enthalten keine sensiblen Lerninhalte.

---

## 22. Traceability zum Lastenheft

| Lastenheft-Ziel | Umsetzung im Pflichtenheft |
|---|---|
| Scientific nicht nur als Fachwortschatz | SRS, Retrieval Practice, Journal, Analytics, Quellenmodell |
| Echte Inhalte nutzen | SourceDocument, Reader, Annotationen, Importer |
| Lernobjekte aus realem Kontext | Annotation → LearningItem mit Quelle/Kontext |
| Spaced Repetition | ReviewState, ReviewAttempt, SRS-Service |
| Aktiver Abruf | Review-Session, Recall, Cloze, freie Antwort später |
| Metakognition | LearningJournal und Reflexionsfragen |
| Fachsprachliche Arbeit | Projekte, Tags, SkillAreas, Quellenmetadaten |
| Datenschutz | Local-first, SQLite, keine Cloud, logarme Architektur |
| Erweiterbarkeit | Adapter für Import, Export, KI, Audio |
| Saubere Architektur | Domain/Application/Infrastructure/App |
| Nicht Duolingo/phase6 kopieren | Workbench-Ansatz statt Spiel-/Karteikartenfokus |

---

## 23. Offene Entscheidungen

Folgende Punkte müssen später bewusst entschieden werden:

1. Finaler Produktname.
2. WPF mit MVVM-Framework oder bewusst ohne großes Framework starten?
3. SQLite-Zugriff per Dapper, EF Core oder eigener leichter Repository-Schicht?
4. Soll Markdown-Rendering im Reader sofort schön umgesetzt werden oder zunächst Plaintext?
5. Wie stark soll CEFR in V1 sichtbar sein?
6. Soll es ein separates `Sasd.LanguageLearning.Import`-Projekt geben?
7. Soll der SRS-Algorithmus später an FSRS/Anki angelehnt werden?
8. Soll Anki-Export frühe Priorität bekommen?
9. Wie wird mit urheberrechtlich geschützten Texten in Exporten umgegangen?
10. Wann wird Audio/Shadowing aufgenommen?
11. Wann und mit welchem Anbieter werden KI-Funktionen geprüft?
12. Soll die App später mehrere Nutzerprofile lokal unterstützen?

---

## 24. Empfohlene nächste Schritte

1. Repository anlegen.
2. `docs/` mit Lastenheft und Pflichtenheft übernehmen.
3. ADRs für WPF, SQLite und Architektur erstellen.
4. Phase 0 codieren: Solution, Projekte, WPF-Shell, Logging, Tests.
5. Danach Phase 1: LearningProject + SQLite.
6. Sehr früh manuelle Smoke-Tests durchführen.
7. Nach jeder Phase Build/Test/Start prüfen und dokumentieren.

---

## 25. Quellen und fachliche Orientierung

Diese Quellen dienen als fachliche Orientierung für die Lernprinzipien und Kompetenzmodelle. Das Pflichtenheft ersetzt keine wissenschaftliche Literaturstudie, aber es orientiert die Produktentscheidungen an anerkannten Konzepten.

- Dunlosky et al. (2013): *Improving Students' Learning With Effective Learning Techniques* – Überblick über Lerntechniken, u. a. Practice Testing und Distributed Practice.
- Roediger & Karpicke (2006): *Test-enhanced learning: taking memory tests improves long-term retention* – Grundlage für Retrieval Practice / Testing Effect.
- Cepeda et al. (2006): *Distributed practice in verbal recall tasks: A review and quantitative synthesis* – Meta-Analyse zum Spacing Effect.
- Council of Europe: CEFR und CEFR Companion Volume – Orientierung für Sprachkompetenzen und Deskriptoren.
- Paul Nation: Four Strands of a Language Course – meaning-focused input, meaning-focused output, language-focused learning und fluency development.

---

## 26. Schlussbewertung

Dieses Pflichtenheft legt eine robuste, bewusst erweiterbare technische Grundlage für eine SASD Scientific Language Learning App. Die wichtigste Architekturentscheidung ist, den Kern nicht als Spiel, nicht als simple Karteikarten-App und nicht als KI-Spielerei zu bauen, sondern als lokale, nachvollziehbare Sprachlern-Workbench.

Der tragfähige V1-Kern besteht aus:

- Projekten,
- echten Quellen,
- Reader,
- Annotationen,
- Lernobjekten,
- Spaced Repetition,
- Retrieval Practice,
- Lernjournal,
- Analyse,
- Export,
- Backup,
- sauberer Schichtenarchitektur.

Wenn diese Grundlage sauber entwickelt wird, können spätere Module wie Audio, Ausspracheanalyse, KI-Dialoge, CEFR-Kompetenzprofile, PDF/RSS/HTML-Import, Anki-Export oder mobile Synchronisation ergänzt werden, ohne den Kern neu schreiben zu müssen.
