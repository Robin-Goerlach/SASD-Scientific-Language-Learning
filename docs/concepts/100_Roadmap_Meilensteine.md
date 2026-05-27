# Roadmap und Meilensteine

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Dieses Dokument schlägt eine realistische Umsetzungsreihenfolge vor. Die Roadmap versucht, früh einen nutzbaren Kern zu erreichen, ohne zu schnell in KI, Audio, Community oder Cloud abzudriften.

## 2. Leitlinie

Der erste stabile Produktkern sollte sein:

> Lesen echter Texte, markieren, Lernobjekte erzeugen, aktiv wiederholen, Fortschritt reflektieren.

Erst danach kommen Komfort, Importvielfalt, KI und Audio.

## 3. Milestone 0 – Projektgrundlage

Ziele:

- Repository anlegen,
- Solution-Struktur erstellen,
- Projekte für App, Domain, Application, Infrastructure, Tests,
- Logging minimal,
- Dokumentationsstruktur,
- Build/Test-Pipeline lokal.

Ergebnis:

- App startet mit leerer Shell.
- Tests laufen.
- Dokumente liegen im `docs/`-Ordner.

## 4. Milestone 1 – App Shell und Lernprofile

Ziele:

- WPF-Shell,
- Navigation,
- Einstellungen,
- Sprachenverwaltung,
- Lernprofile,
- lokale SQLite-Datenbank,
- erste Migrationen.

Funktionen:

- Sprache anlegen/aktivieren,
- Lernprofil anlegen,
- Standardprofil wählen,
- Dashboard zeigt Profil.

## 5. Milestone 2 – Bibliothek und Textimport

Ziele:

- Content Items,
- manueller Textimport,
- Textdatei-Import,
- Segmentierung,
- Bibliotheksansicht.

Funktionen:

- Text importieren,
- Quelle/Tags speichern,
- Text öffnen,
- Inhalte archivieren.

## 6. Milestone 3 – Scientific Reader und Annotationen

Ziele:

- Reader-Ansicht,
- Textsegmente anzeigen,
- Textstellen markieren,
- Annotationen speichern,
- Notizen und Annotationstypen.

Funktionen:

- Markierung erstellen,
- Markierung wieder anzeigen,
- Annotation bearbeiten/archivieren,
- rechte Seitenleiste mit Annotationen.

## 7. Milestone 4 – Lernobjekte und Karten

Ziele:

- Learning Objects,
- Review Cards,
- Karteneditor,
- Erzeugung aus Annotationen.

Funktionen:

- Lernobjekt aus Markierung erzeugen,
- Kartentyp wählen,
- Front/Back bearbeiten,
- Kontext übernehmen,
- Karte aktivieren/deaktivieren.

## 8. Milestone 5 – SRS Review V1

Ziele:

- Review States,
- Review Logs,
- Scheduler,
- Review-UI.

Funktionen:

- fällige Karten anzeigen,
- Antwort aufdecken,
- `again/hard/good/easy`,
- nächste Fälligkeit berechnen,
- Review-Historie speichern.

## 9. Milestone 6 – Lernjournal und einfache Statistik

Ziele:

- Lernjournal,
- Session Tracking,
- Dashboard-Statistik.

Funktionen:

- Session speichern,
- Reflexionsnotiz schreiben,
- fällige Karten anzeigen,
- Review-Verlauf,
- schwierige Karten.

## 10. Milestone 7 – Export und Backup

Ziele:

- manuelles Backup,
- Markdown-Export,
- CSV-Export für Lernobjekte,
- JSON-Export optional.

Funktionen:

- Datenbank sichern,
- Content mit Annotationen exportieren,
- Lernobjekte exportieren,
- Backup-Pfad wählen.

## 11. Milestone 8 – Lexical Model Ausbau

Ziele:

- Lexical Entries,
- Word Forms,
- Senses,
- Translations.

Funktionen:

- mehrere Bedeutungen,
- Fachdomänen,
- Übersetzungen in verschiedene Sprachen,
- Verknüpfung Annotation ↔ Lexical Entry.

## 12. Milestone 9 – Suche und FTS

Ziele:

- Suche über Inhalte,
- Suche über Annotationen,
- Suche über Lernobjekte,
- optional SQLite FTS5.

Funktionen:

- Volltextsuche,
- Filter nach Sprache/Profil/Tag,
- schwierige Begriffe finden.

## 13. Milestone 10 – Importadapter

Ziele:

- HTML-Import,
- RSS-Import,
- PDF-Textimport experimentell,
- Importprotokoll.

Funktionen:

- RSS-Feed abonnieren,
- Artikel importieren,
- HTML bereinigen,
- PDF-Text extrahieren mit Warnhinweisen.

## 14. Milestone 11 – KI-Adapter optional

Ziele:

- KI-Erklärungen,
- Übersetzungsvorschläge,
- Grammatikhinweise,
- Datenschutzdialog.

Wichtig:

- KI nie als Pflicht für Kernfunktionen.
- Keine automatische Datenübertragung ohne Nutzeraktion.

## 15. Milestone 12 – Audio und Aussprache optional

Ziele:

- Audio zu Karten,
- TTS,
- Aufnahme,
- Shadowing,
- später Aussprachefeedback.

## 16. Was bewusst spät kommt

Spät oder gar nicht in der ersten Produktlinie:

- Community,
- Lehrer-Marktplatz,
- Mobile-App,
- Cloud-Sync,
- Zertifikate,
- KI-Avatar,
- VR/AR,
- Wettbewerbs-Gamification.

Diese Themen können attraktiv sein, würden aber den Kern stark verwässern.

## 17. Empfohlener nächster Schritt

Nach diesem Dokumentationspaket wäre der nächste sinnvolle Schritt:

1. Repository anlegen.
2. `docs/`-Struktur übernehmen.
3. Milestone 0 codieren.
4. Initiales SQLite-Schema für Sprachen, Lernprofile und Content Items erstellen.
5. App Shell mit Navigation entwickeln.

## 18. Risikoarme Umsetzung

Jeder Meilenstein sollte:

- klein genug für einen stabilen Commit sein,
- Build und Tests bestehen,
- dokumentiert werden,
- keine Datenverluste riskieren,
- nur wenige neue Konzepte gleichzeitig einführen.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |
