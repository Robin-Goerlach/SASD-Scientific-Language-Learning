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
