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
