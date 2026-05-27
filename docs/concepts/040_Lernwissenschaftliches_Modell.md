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
