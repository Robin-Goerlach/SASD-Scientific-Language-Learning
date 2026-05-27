# Mehrsprachigkeitsmodell

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Dieses Dokument beschreibt, wie die App beliebige und mehrere Sprachen unterstützen soll. Das ist ein Kernpunkt, weil die App nicht auf Deutsch-Englisch reduziert werden darf.

Eine robuste Sprachlern-App muss unterscheiden zwischen:

- Nutzersprache,
- Erklärungssprache,
- Zielsprache,
- Content-Sprache,
- Übersetzungssprache,
- Schriftsystem,
- Sprachvariante,
- Lernrichtung.

## 2. Warum einfache Sprachpaare nicht reichen

Viele einfache Vokabeltrainer arbeiten nach dem Muster:

```text
Deutsch <-> Englisch
```

Das reicht nicht für eine wissenschaftliche App. Beispiele:

1. Ein deutscher Nutzer liest englische Fachartikel.
2. Derselbe Nutzer lernt später Französisch.
3. Er möchte japanische Texte lesen, aber Erklärungen auf Englisch erhalten.
4. Ein Fachbegriff kann in Deutsch anders erklärt werden als in Englisch.
5. Ein englisches Wort hat unterschiedliche Bedeutungen in Medizin, Informatik und Alltagssprache.
6. Ein Text kann Zielsprache Englisch sein, enthält aber lateinische Fachbegriffe.
7. Eine Karte kann von Deutsch nach Englisch oder von Englisch nach Deutsch abgefragt werden.
8. Eine Ausspracheübung benötigt Audio und ggf. IPA oder Romanisierung.

## 3. Sprachcodes

Empfehlung: Verwendung von **BCP-47-Sprachcodes** als fachliche Referenz.

Beispiele:

| Code | Bedeutung |
|---|---|
| `de-DE` | Deutsch, Deutschland |
| `de-AT` | Deutsch, Österreich |
| `en-US` | Englisch, USA |
| `en-GB` | Englisch, Großbritannien |
| `fr-FR` | Französisch, Frankreich |
| `es-ES` | Spanisch, Spanien |
| `pt-BR` | Portugiesisch, Brasilien |
| `ja-JP` | Japanisch, Japan |
| `zh-Hans-CN` | Chinesisch vereinfacht, China |
| `zh-Hant-TW` | Chinesisch traditionell, Taiwan |

Für die Datenbank sollte der Code als Text gespeichert werden, aber zusätzlich eine interne `language_id` verwendet werden.

## 4. Learning Profile statt globales Sprachpaar

Die App sollte nicht eine globale Zielsprache haben. Stattdessen gibt es Lernprofile.

Beispiel:

```text
Profil 1:
  Name: Englisch für Wissenschaft und IT
  Basissprache: Deutsch
  Zielsprache: Englisch
  Erklärungssprache: Deutsch

Profil 2:
  Name: Französisch Grundlagen
  Basissprache: Deutsch
  Zielsprache: Französisch
  Erklärungssprache: Deutsch

Profil 3:
  Name: Japanese Reading
  Basissprache: Deutsch
  Zielsprache: Japanisch
  Erklärungssprache: Englisch
```

Ein Content Item gehört in V1 zu einem Lernprofil. Später könnte ein Content Item profilübergreifend wiederverwendet werden.

## 5. Spracheigenschaften

Eine Sprache benötigt technische Eigenschaften:

| Eigenschaft | Bedeutung |
|---|---|
| `bcp47_code` | stabiler Sprach-/Locale-Code |
| `native_name` | Anzeige in Originalsprache |
| `english_name` | technische Anzeige |
| `script_code` | z. B. Latin, Cyrl, Arab, Hans, Hant |
| `direction` | `ltr` oder `rtl` |
| `supports_word_spacing` | spätere Hilfe für Tokenisierung |
| `default_voice` | später für TTS |
| `default_dictionary` | später für Wörterbuchadapter |
| `default_tokenizer` | später für CJK/Morphologie |

Für V1 müssen nicht alle Felder umgesetzt werden, aber sie sollten architektonisch mitgedacht werden.

## 6. Schreibsysteme und Romanisierung

Sprachen wie Japanisch, Chinesisch, Koreanisch, Arabisch oder Russisch benötigen Zusatzinformationen:

- Originalschrift,
- Romanisierung,
- Aussprache,
- ggf. Furigana/Ruby-Text,
- ggf. IPA,
- Transkription.

Ein Modell könnte später ergänzen:

```text
lexical_entry
  canonical_text: 学習
  romanized_text: gakushū
  pronunciation_hint: ...
  script_code: Jpan
```

Für V1 sollte zumindest vermieden werden, dass das Datenmodell nur lateinische Schrift annimmt.

## 7. Rechts-nach-links-Sprachen

Arabisch, Hebräisch und andere Sprachen benötigen RTL-Unterstützung. Das betrifft:

- Textanzeige,
- Auswahlbereiche,
- Markierungen,
- Cursorpositionen,
- gemischte Texte,
- Export.

V1 kann RTL-Sprachen als „nicht vollständig getestet“ markieren. Aber das Datenmodell sollte `direction` enthalten, damit spätere Unterstützung möglich bleibt.

## 8. Tokenisierung

Englisch und Deutsch können grob nach Leerzeichen segmentiert werden. Für viele Sprachen reicht das nicht:

| Sprache | Problem |
|---|---|
| Japanisch | keine Leerzeichen zwischen Wörtern |
| Chinesisch | Segmentierung nötig |
| Thai | besondere Segmentierung |
| Deutsch | Komposita |
| Arabisch | Klitika und Schriftvarianten |
| Finnisch/Türkisch | starke Agglutination |

Für V1 sollte die App einfache manuelle Markierung unterstützen. Automatische Tokenisierung kann später ergänzt werden.

## 9. Mehrsprachige Bedeutungen

Eine Bedeutung ist nicht einfach eine Übersetzung. Beispiel:

```text
retention
  Sense 1: Gedächtnis / Behalten
  Sense 2: Mitarbeiterbindung
  Sense 3: Stoffrückhaltung
```

Jeder Sense kann Übersetzungen in mehreren Erklärungssprachen haben:

```text
Sense: retention as memory retention
  German: Behalten, Erinnerungsleistung
  French: rétention mnésique
  English explanation: ability to keep information in memory
```

Damit wird die App langfristig fachsprachlich belastbar.

## 10. Lernrichtungen

Eine Karte kann unterschiedliche Richtungen haben:

- Zielsprache → Bedeutung,
- Bedeutung → Zielsprache,
- Zielsprache → Basissprache,
- Basissprache → Zielsprache,
- Definition → Begriff,
- Begriff → Definition,
- Satz → Lücke,
- Audio → Text,
- Text → Aussprache.

Deshalb sollte `card_type` und ggf. später `prompt_language_id` / `answer_language_id` ergänzt werden.

Für V1 kann dies im Kartentyp und Textfeld vereinfacht werden. Später sollte eine strengere Modellierung erfolgen.

## 11. Mehrere Sprachen gleichzeitig lernen

Ein Nutzer kann mehrere Sprachen parallel lernen. Konsequenzen:

- Review-Queue muss nach Lernprofil filterbar sein.
- Dashboard muss Gesamt- und Profilfortschritt zeigen.
- Tags können profilübergreifend oder profilbezogen sein.
- Inhalte dürfen nicht versehentlich in falsche Profile importiert werden.
- SRS-Zustände dürfen nicht über Sprachen vermischt werden.

## 12. Empfehlungen für V1

Für V1 sollte umgesetzt werden:

- `languages`-Tabelle mit BCP-47-Code.
- `learning_profiles` mit Basis-, Ziel- und Erklärungssprache.
- Content Items mit Content-Sprache.
- Lernobjekte und Review States pro Lernprofil.
- Unicode durchgängig.
- Keine Tabellen mit festen Sprachspalten.
- Manuelle Markierung statt komplexer Tokenisierung.
- Export mit Sprachmetadaten.

Nicht zwingend in V1:

- automatische Morphologie,
- CJK-Tokenizer,
- IPA,
- Aussprachebewertung,
- automatische CEFR-Bewertung,
- Mehrnutzerbetrieb,
- perfekte RTL-Unterstützung.

## 13. Zentrale Regel

Die wichtigste Regel lautet:

> Sprachen sind Daten und Konfiguration, keine fest eingebauten Spalten, UI-Texte oder Annahmen im Code.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |
