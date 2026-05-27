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
