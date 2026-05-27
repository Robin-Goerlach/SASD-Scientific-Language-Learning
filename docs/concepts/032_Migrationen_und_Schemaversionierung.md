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
