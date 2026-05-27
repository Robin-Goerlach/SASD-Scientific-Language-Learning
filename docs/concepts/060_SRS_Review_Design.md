# SRS- und Review-Design

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Das Review-System ist der Motor der Lernapp. Es soll aktive Erinnerung fördern, Wiederholungen planen und langfristig Wissen stabilisieren.

Für V1 soll das System bewusst einfach, transparent und testbar sein. Es muss nicht den modernsten Algorithmus perfekt nachbilden. Es muss zuverlässig sein.

## 2. Grundbegriffe

### 2.1 Learning Object

Der Lerngegenstand, z. B. ein Fachbegriff oder Satzmuster.

### 2.2 Review Card

Eine konkrete Abfrageform aus einem Learning Object.

### 2.3 Review State

Der individuelle Lernstand einer Review Card.

### 2.4 Review Log

Ein historischer Eintrag über eine beantwortete Karte.

## 3. Kartentypen

### 3.1 Recognition Card

Der Nutzer sieht den Begriff in der Zielsprache und muss Bedeutung oder Erklärung erkennen.

Beispiel:

```text
Front: retention
Back: Behalten, Erinnerungsleistung, langfristiges Speichern von Informationen
```

### 3.2 Production Card

Der Nutzer sieht Bedeutung oder Definition und muss den Zielbegriff produzieren.

```text
Front: langfristiges Behalten von Informationen
Back: retention
```

### 3.3 Cloze Card

Ein Satz enthält eine Lücke.

```text
Research shows that spaced repetition improves long-term ____.
Back: retention
```

### 3.4 Definition-to-Term Card

Besonders nützlich für Fachsprache.

```text
Front: The process of monitoring and regulating one’s own learning.
Back: metacognition
```

### 3.5 Grammar Pattern Card

Fokus auf Struktur statt Einzelwort.

```text
Front: Explain the pattern "not only ... but also ..."
Back: Used to connect two emphasized elements.
```

## 4. Bewertungsskala

Empfohlene V1-Skala:

| Rating | Bedeutung |
|---|---|
| `again` | falsch oder nicht gewusst |
| `hard` | gewusst, aber unsicher/langsam |
| `good` | korrekt und normal |
| `easy` | sehr sicher |

Diese Skala ist einfach genug für den Nutzer und reicht für robuste Planung.

## 5. Einfacher V1-Scheduler

Ein pragmatischer V1-Algorithmus:

### Neue Karte

```text
due_at = now
interval_days = 0
ease_factor = 2.5
repetition_count = 0
```

### Bei `again`

```text
interval_days = 0.1   // später am selben Tag oder nächste Kurzsession
ease_factor = max(1.3, ease_factor - 0.2)
lapse_count += 1
```

### Bei `hard`

```text
interval_days = max(1, interval_days * 1.2)
ease_factor = max(1.3, ease_factor - 0.1)
```

### Bei `good`

```text
if repetition_count == 0: interval_days = 1
else if repetition_count == 1: interval_days = 3
else interval_days = interval_days * ease_factor
```

### Bei `easy`

```text
if repetition_count == 0: interval_days = 3
else interval_days = interval_days * (ease_factor + 0.3)
ease_factor += 0.05
```

Die konkreten Werte können später angepasst werden. Wichtig ist, dass das Verhalten in Tests festgelegt wird.

## 6. Review-Queue

Die Review-Queue zeigt Karten, deren `due_at <= now` ist.

Sortierung:

1. überfällige Karten zuerst,
2. ältere Fälligkeit vor neuer Fälligkeit,
3. optional schwierige Karten bevorzugen,
4. neue Karten begrenzen.

## 7. Tageslimit

Ohne Begrenzung kann SRS überwältigend werden. V1 sollte Einstellungen bieten:

- maximale neue Karten pro Tag,
- maximale Reviews pro Session,
- optional maximale Dauer pro Session.

## 8. Lernmodus und Sitzungen

Eine Review-Session enthält:

- Lernprofil,
- Startzeit,
- Ende,
- Anzahl Karten,
- Anzahl `again`, `hard`, `good`, `easy`,
- Notizen,
- optionale Reflexion.

## 9. Kontextanzeige

Scientific Learning profitiert davon, dass Karten nicht isoliert bleiben. Review-Karten sollten optional Kontext anzeigen:

- Originalsatz,
- Quelle,
- Annotation,
- Notiz,
- Erklärung.

Der Nutzer sollte aber zuerst aktiv antworten, bevor der Kontext vollständig sichtbar wird.

## 10. Umgang mit schwierigen Karten

Karten mit vielen Fehlschlägen sollten markiert werden:

- „schwierige Karte“,
- Vorschlag: in Kontext ansehen,
- Karte bearbeiten,
- bessere Erklärung ergänzen,
- in kleinere Karten aufteilen.

## 11. Leech-Konzept später

Wenn eine Karte sehr oft falsch beantwortet wird, wird sie zum „Leech“. Für V1 kann das als Auswertung vorbereitet werden:

```text
lapse_count >= 5
```

Dann kann die App empfehlen:

- Karte überarbeiten,
- Kontext erneut lesen,
- alternative Lernkarte erstellen,
- Karte pausieren.

## 12. Review-Logs

Jede Antwort wird gespeichert. Das ist wichtig für:

- Statistiken,
- Debugging des Schedulers,
- spätere Optimierung,
- Lernhistorie,
- wissenschaftliche Analyse.

## 13. Tests

Der Scheduler muss sehr gut getestet werden:

- neue Karte wird fällig,
- `again` setzt kurzes Intervall,
- `good` erhöht Intervall,
- `easy` erhöht Ease,
- `hard` reduziert Ease,
- keine negativen Intervalle,
- Fälligkeitsdatum liegt in der Zukunft,
- Review Log wird geschrieben,
- Queue enthält nur fällige aktive Karten.

## 14. Akzeptanzkriterien

V1 ist ausreichend, wenn:

- Karten erzeugt werden können,
- fällige Karten angezeigt werden,
- Antworten bewertet werden können,
- Fälligkeitsdatum berechnet wird,
- Review State aktualisiert wird,
- Review Log gespeichert wird,
- Nutzer Fortschritt sieht,
- Karten bearbeitet oder archiviert werden können.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |
