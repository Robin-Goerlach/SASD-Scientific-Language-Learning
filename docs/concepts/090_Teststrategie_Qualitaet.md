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
