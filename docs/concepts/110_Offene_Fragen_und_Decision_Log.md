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
