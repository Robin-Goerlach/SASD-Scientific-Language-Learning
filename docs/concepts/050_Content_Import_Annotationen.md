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
