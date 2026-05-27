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
