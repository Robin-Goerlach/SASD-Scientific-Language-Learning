# SASD Scientific Language Learning App – Lastenheft v0.1

**Dokumentstand:** 2026-05-27  
**Status:** Arbeitsfassung / Lastenheft zur Produktfindung  
**Autor:** ChatGPT für SASD-GmbH / Robin Goerlach  
**Projekt-Arbeitstitel:** SASD Scientific Language Learning App  
**Kurzname / mögliche Produktnamen:** SASD Language Lab, SASD Linguistic Research Lab, SASD Scientific Language Workbench  
**Bezugsdokument:** `SASD_Sprachlernapps_Featureanalyse.md`

---

## 1. Zweck dieses Dokuments

Dieses Lastenheft beschreibt die Anforderungen an eine Sprachlern-App, die nicht einfach Duolingo, phase6 oder eine andere bestehende App nachbauen soll. Ziel ist eine eigenständige, hochwertige und wissenschaftlich begründete Lernumgebung für ernsthafte Lernende, Wissensarbeiter, Schüler, Studierende, Berufstätige und fachsprachlich interessierte Nutzer.

Das Wort **Scientific** soll dabei nicht nur bedeuten, dass wissenschaftlicher Wortschatz gelernt werden kann. Scientific soll auf drei Ebenen sichtbar werden:

1. **Wissenschaftlich fundierte Lernmethoden:** Die App soll Lernverfahren unterstützen, die in der Lernpsychologie und Fremdsprachendidaktik gut begründet sind, z. B. Spaced Repetition, Retrieval Practice, Selbsttests, Interleaving, produktive Anwendung, Metakognition, Reflexion und Lernstrategie-Training.
2. **Wissenschaftsnahe Arbeitsweise:** Die App soll echte Texte, Quellen, Begriffe, Notizen, Annotationen, Belegstellen und Fachkontexte unterstützen. Der Nutzer soll mit Sprache arbeiten können wie in einem kleinen Sprachlabor oder Research-Reader.
3. **Messbare und reflektierbare Lernentwicklung:** Die App soll nicht nur Punkte vergeben, sondern Lernfortschritt nachvollziehbar machen: Was wurde gelesen, gehört, gesprochen, wiederholt, verstanden, aktiv angewendet, verfehlt, später behalten oder produktiv genutzt?

Dieses Dokument ist ein **Lastenheft**, kein Pflichtenheft. Es beschreibt also aus Sicht des Auftraggebers und der Nutzer, **was** die Anwendung leisten soll und **warum** dies sinnvoll ist. Es legt bewusst noch nicht im Detail fest, **wie** die Software technisch umgesetzt wird.

---

## 2. Ausgangslage und Problemstellung

Bestehende Sprachlernprodukte decken jeweils nur Teilbereiche gut ab:

- **phase6** ist stark für schulbuchnahe Vokabelwiederholung, bleibt aber stark auf Karteikarten und Tests fokussiert.
- **Duolingo** ist stark in Motivation und Gewohnheitsbildung, bleibt aber oft spielerisch und wenig tiefgehend.
- **Babbel, Busuu, LingoDeer, Rocket Languages und Mango Languages** bieten strukturierte Kurse, aber nur begrenzte freie wissenschaftliche Arbeitsweise.
- **LingQ, Beelinguapp, FluentU und Yabla** zeigen, wie stark Lernen mit echten Medien sein kann.
- **Anki, Glossika und Clozemaster** zeigen die Stärke von Wiederholung, Satzmustern und Spaced Repetition.
- **Speechling und Pimsleur** zeigen, wie wichtig Hören, Nachsprechen, Audio und Aussprache sind.
- **Talkpal AI, Mondly, Memrise AI-Ansätze und KI-Dialogsysteme** zeigen die Richtung moderner dialogorientierter Sprachlernsoftware.
- **italki, Preply, Tandem und HelloTalk** zeigen, dass echte Kommunikation mit Menschen nicht vollständig durch Übungen ersetzt werden kann.

Aus SASD-Sicht entsteht daraus die Chance, keine weitere Spiel-App und keinen reinen Vokabeltrainer zu bauen, sondern eine **Scientific Language Learning Workbench**: ein System, das Sprache, Wissensarbeit, evidenzbasierte Lerntechnik, persönliche Lernforschung und echte Inhalte verbindet.

---

## 3. Produktvision

Die SASD Scientific Language Learning App soll eine lokale oder zumindest privacy-freundliche Lernumgebung werden, in der Nutzer Fremdsprachen auf ernsthafte, reflektierte und wissenschaftlich unterstützte Weise lernen können.

Die App soll helfen, reale Inhalte zu verstehen, Fachsprache aufzubauen, Aussprache und Hörverständnis zu verbessern, aktiv zu schreiben und zu sprechen, Wissen langfristig zu behalten und den eigenen Lernprozess zu beobachten.

Die App soll nicht primär ein buntes Belohnungssystem sein. Sie darf motivierend sein, aber die Motivation soll aus sichtbarem Fortschritt, echter Kompetenz, guten Lernroutinen und sinnvollen Inhalten entstehen.

**Leitbild:**

> Nicht „Spiele jeden Tag fünf Minuten Sprache“, sondern: „Baue dauerhaft echte Sprachkompetenz auf, mit Methoden, die Lernen, Wiederholen, Verstehen, Anwenden und Reflektieren systematisch verbinden.“

---

## 4. Zielgruppen

### 4.1 Hauptzielgruppen

#### 4.1.1 Wissensarbeiter und Fachkräfte

Diese Nutzer lesen beruflich englische, französische, spanische oder andere fremdsprachige Inhalte, z. B. technische Dokumentation, Forschungsberichte, Ausschreibungen, Standards, Handbücher, Whitepaper oder Fachartikel. Sie benötigen Sprache nicht nur für Urlaub oder Smalltalk, sondern für produktive Arbeit.

Wichtige Anforderungen:

- Fachbegriffe und Phrasen aus echten Texten extrahieren.
- Schwierige Sätze analysieren und wiederholen.
- Fachtexte mit Annotationen versehen.
- Eigene Fachvokabularsammlungen aufbauen.
- Sprachkompetenz an realen Dokumenten messen.

#### 4.1.2 Erwachsene Selbstlerner

Diese Nutzer möchten systematisch und langfristig lernen. Sie sind häufig unzufrieden mit Apps, die nur oberflächliche Übungen, künstliche Sätze oder starke Gamification bieten.

Wichtige Anforderungen:

- Klarer Lernplan.
- Gute Erklärungen.
- Regelmäßige Wiederholung.
- Fortschrittsübersicht.
- Echte Texte und Audio.
- Motivation ohne Zwangsgamification.

#### 4.1.3 Schüler, Auszubildende und Studierende

Diese Nutzer benötigen teilweise schulbuchnahe Funktionen wie phase6, sollen aber zusätzlich bessere Lernstrategien, Satzverständnis, Hörverständnis und Schreibfähigkeit entwickeln.

Wichtige Anforderungen:

- Vokabel- und Satzlisten.
- Prüfungsmodus.
- Fehlerwiederholung.
- Lernkalender.
- Erklärungen zu Grammatik und Nutzungskontext.
- Exportierbare Lernnachweise.

#### 4.1.4 Forschung, Hochschule und Weiterbildung

Diese Nutzer oder Institutionen könnten die App zur fachsprachlichen Weiterbildung nutzen. Interessant wäre insbesondere eine Nutzung für wissenschaftliches Englisch, akademisches Schreiben, internationale Zusammenarbeit, Literaturarbeit oder Konferenzvorbereitung.

Wichtige Anforderungen:

- Arbeit mit Quellen.
- Annotationen.
- Fachsprachliche Korpora.
- CEFR-orientierte Lernziele.
- Schreib- und Präsentationsübungen.
- Nachvollziehbare Lernhistorie.

---

## 5. Abgrenzung zu bestehenden Produkten

### 5.1 Nicht nachzubauen

Die App soll ausdrücklich **kein reiner Duolingo-Klon** werden. Streaks, kurze Übungen und motivierende Elemente dürfen existieren, aber sie sollen nicht das Produkt dominieren.

Die App soll auch **kein reiner phase6-Klon** werden. Eine Lernkartei ist wichtig, aber das System muss weit über Einzelvokabeln hinausgehen: Sätze, Texte, Audio, Dialoge, Fachkontexte, Notizen, Quellen und aktive Anwendung müssen eine zentrale Rolle spielen.

Die App soll kein vollständiger Ersatz für Lehrer oder menschliche Sprachpartner sein. Sie kann Vorbereitung, Übung, Reflexion und Nachbereitung unterstützen, aber echte Gespräche mit Menschen bleiben wertvoll.

### 5.2 Eigenständiger SASD-Ansatz

Der eigenständige Ansatz liegt in der Kombination aus:

- Sprachlernen,
- Research Reader,
- persönlichem Wissenssystem,
- Spaced Repetition,
- Selbsttestsystem,
- wissenschaftlich begründeter Lernstrategie,
- Fachsprachenarbeit,
- KI-gestützter Analyse und Übung,
- lokalem Datenschutzfokus,
- nachvollziehbarer Lernhistorie.

---

## 6. Wissenschaftliche Leitprinzipien

Die folgenden Prinzipien sollen das Produkt prägen. Sie sind nicht als Marketingbehauptung zu verstehen, sondern als Grundlage für Feature-Entscheidungen.

### 6.1 Spaced Repetition / verteiltes Lernen

Lerninhalte sollen über die Zeit verteilt wiederholt werden. Wiederholungen kurz hintereinander fühlen sich oft gut an, führen aber nicht zwangsläufig zu stabilem Langzeitlernen. Spaced Repetition soll daher ein Kernbestandteil des Systems sein.

Anforderungen:

- Inhalte erhalten Fälligkeitstermine.
- Wiederholungsintervalle passen sich an Schwierigkeit und Erinnerungsleistung an.
- Nutzer sehen, was heute, diese Woche und langfristig wiederholt werden sollte.
- Das System soll zwischen Wiedererkennen, aktivem Abruf, Schreiben, Hören und Sprechen unterscheiden.
- Nicht nur Wörter, sondern auch Sätze, Phrasen, Grammatikmuster, Aussprachebeispiele und Textstellen sollen wiederholbar sein.

### 6.2 Retrieval Practice / aktiver Abruf

Das System soll nicht nur erneutes Lesen fördern, sondern aktives Erinnern. Nutzer sollen Inhalte aus dem Gedächtnis abrufen: Wortbedeutung, Satzform, Grammatik, Übersetzung, Kontext, Aussprache oder freie Antwort.

Anforderungen:

- Selbsttests müssen zentrale Übungsform sein.
- Die App soll aktive Antwortformate anbieten, nicht nur Multiple Choice.
- Fehler sollen konstruktiv wiederverwendet werden.
- Der Nutzer soll unterscheiden können zwischen „gesehen“, „verstanden“, „erkannt“, „aktiv abrufbar“ und „produktiv verwendbar“.

### 6.3 Interleaving und gemischte Übung

Die App soll nicht nur blockweise immer denselben Übungstyp abfragen. Sprachenlernen profitiert davon, ähnliche, aber unterscheidbare Probleme gemischt zu üben: Zeiten, Präpositionen, Satzstellung, Fachbegriffe, Aussprachekontraste oder verschiedene Textsorten.

Anforderungen:

- Die App soll gemischte Übungssitzungen erzeugen können.
- Verwechselbare Wörter und Strukturen sollen bewusst gemeinsam geübt werden.
- Der Nutzer soll nicht nur „Kapitel 1 perfekt“ trainieren, sondern Transfer zwischen Kontexten entwickeln.

### 6.4 Meaning-focused Input

Die App soll echten Input ermöglichen: Lesen und Hören mit verständlichem, aber anspruchsvollem Material. Nutzer sollen nicht nur isolierte Übungen lösen, sondern reale Sprache aufnehmen.

Anforderungen:

- Unterstützung für Texte, Artikel, RSS-Feeds, E-Books, PDF-Auszüge, Transkripte und eigene Notizen.
- Unterstützung für Audio und Video, soweit technisch und rechtlich möglich.
- Markierung unbekannter Wörter und Phrasen.
- Kontextbezogene Übersetzung und Erklärung.
- Niveauangabe und Schwierigkeitsbewertung von Texten.

### 6.5 Meaning-focused Output

Die App soll aktive Sprachproduktion unterstützen. Wer nur liest und wiedererkennt, kann nicht automatisch schreiben oder sprechen.

Anforderungen:

- Schreibaufgaben.
- Zusammenfassungen in der Zielsprache.
- freie Antworten.
- mündliche Nacherzählung.
- Rollenspiele.
- Präsentations- und Bewerbungsszenarien.
- Feedback auf Inhalt, Verständlichkeit, Grammatik und Stil.

### 6.6 Language-focused Learning

Neben Input und Output braucht es bewusste Arbeit an Sprache: Grammatik, Aussprache, Wortbildung, Kollokationen, Register, Stil und Satzmuster.

Anforderungen:

- Grammatikhinweise müssen kontextbezogen sein.
- Nutzer sollen aus Fehlern Regeln und Muster ableiten können.
- Wortfamilien, Präfixe, Suffixe, Kollokationen und typische Satzstrukturen sollen unterstützt werden.
- Fachsprache soll nicht nur als Wortliste, sondern als System aus Begriffen, Definitionen und Verwendungskontexten erscheinen.

### 6.7 Fluency Development

Die App soll flüssige Anwendung fördern. Das bedeutet nicht nur „richtig“, sondern auch schneller, sicherer und natürlicher.

Anforderungen:

- Wiederholtes Lesen bekannter Texte.
- Shadowing mit Audio.
- zeitbegrenzte Schreib- oder Sprechaufgaben.
- fluency-orientierte Übungen mit bekanntem Material.
- Messung von Reaktionszeit, Sprechdauer, Pausen und Wiederholungen, sofern sinnvoll und datenschutzkonform.

### 6.8 Metakognition und Selbstregulierung

Scientific bedeutet auch: Der Nutzer lernt, sein eigenes Lernen zu verstehen. Die App soll nicht nur Lernstoff verwalten, sondern den Nutzer beim Planen, Überwachen und Reflektieren unterstützen.

Anforderungen:

- Lernziele definieren.
- Lernstrategie auswählen.
- Selbsteinschätzung erfassen.
- Reflexionsnotizen ermöglichen.
- Rückblick auf Lernerfolg und Schwierigkeiten.
- Hinweise geben, wenn Nutzer nur leichtes Wiedererkennen üben, aber aktive Anwendung vernachlässigen.
- Lernprotokolle und Wochenberichte erstellen.

### 6.9 Evidenztransparenz

Das System soll seine Lernlogik erklären. Nutzer sollen verstehen, warum eine Übung vorgeschlagen wird.

Anforderungen:

- Anzeige, warum eine Karte, ein Satz oder eine Aufgabe fällig ist.
- Erklärung, ob die Aufgabe Wiederholung, Abruf, Transfer, Aussprache, Fluency oder Reflexion trainiert.
- Keine Black-Box-Motivation ohne inhaltlichen Bezug.

---

## 7. Ausgewählte Referenzprodukte und zu übernehmende Ideen

Die folgende Auswahl beschreibt, welche Produktideen aus der Featureanalyse für eine SASD Scientific Language Learning App sinnvoll erscheinen.

| Referenzprodukt | Sinnvolle Übernahme | Nicht übernehmen / nur vorsichtig übernehmen |
|---|---|---|
| phase6 | Lernkartei, schulnahe Vokabellisten, fällige Wiederholungen, Testvorbereitung | Reine Vokabelzentrierung, zu wenig Kontext, zu wenig echte Sprache |
| Anki | Mächtiges SRS, Kartenmodelle, Tags, Decks, Import/Export, Offenheit | Zu technische Bedienung für normale Nutzer |
| LingQ | Lernen aus echten Texten, unbekannte Wörter markieren, eigene Inhalte importieren | Komplexität und mögliche Überforderung |
| Beelinguapp | Paralleltexte, satzweise Übersetzung, Lesen plus Audio | Zu starke Beschränkung auf vorgefertigte Inhalte |
| FluentU / Yabla | Video mit Untertiteln, authentische Medien, interaktive Wörter | Rechte-/Lizenzkomplexität für V1 |
| Speechling | Shadowing, Aufnahme, Aussprachefeedback, Coach-Gedanke | Menschliches Coaching nicht zwingend in V1 |
| Pimsleur | Audio-first, aktive Antwort, Sprechgewohnheit | Wenig visuelle und schriftliche Arbeit |
| Glossika | Satzmuster, viele Beispielsätze, Wiederholung ganzer Strukturen | Gefahr mechanischer Drill-Lastigkeit |
| Clozemaster | Cloze-Übungen in Satzkontexten | Für Anfänger allein zu wenig Erklärung |
| Babbel | Erwachsene Lernpfade, Grammatik im Kontext, Alltagssituationen | Zu stark kursgebunden, wenig Research-Fokus |
| Busuu | CEFR-Nähe, Lernplan, Community-Korrektur | Community-Qualität schwer kontrollierbar |
| LingoDeer | Strukturierte Grammatik besonders für komplexe Sprachsysteme | Für SASD nur als Didaktikreferenz relevant |
| Duolingo | kurze Sessions, Progression, niedrige Einstiegshürde | Übertriebene Gamification und künstliche Übungen |
| Drops | visuelles schnelles Vokabellernen | Zu wenig Tiefe für Scientific-Ziel |
| Talkpal AI / Mondly | KI-Rollenspiele, Dialogsimulation, Sprachangst reduzieren | Halluzinationsrisiko und Qualitätskontrolle beachten |
| italki / Preply | echte Menschen, Tutor-Integration, Gesprächsvorbereitung | Marktplatzfunktion nicht Kern von V1 |
| Tandem / HelloTalk | echte Kommunikation, Korrektur, Austausch | Datenschutz, Moderation und Missbrauchsrisiken |
| Mango / Rocket | strukturierte Dialoge, Kulturhinweise, Audio | Eher Referenz für Kursstruktur als für Innovation |

---

## 8. Zentrale Produktmodule

### 8.1 Lernbibliothek und Content-Repository

Die App soll eine zentrale Lernbibliothek bereitstellen. Dort werden Texte, Vokabellisten, Sätze, Audiohinweise, Notizen, Quellen, Fachbereiche und Lernobjekte organisiert.

Anforderungen:

- Nutzer können eigene Texte einfügen.
- Nutzer können Artikel oder Textabschnitte importieren.
- Inhalte können nach Sprache, Thema, Fachgebiet, Quelle, Niveau, Status und Tags organisiert werden.
- Jede Textstelle kann in Lernobjekte umgewandelt werden.
- Quellenangaben sollen gespeichert werden, damit später nachvollziehbar bleibt, woher ein Begriff oder Satz stammt.
- Inhalte dürfen nicht ungefragt in eine Cloud übertragen werden.

### 8.2 Scientific Reader

Der Scientific Reader ist ein Kernmodul. Er verbindet Lesen, Nachschlagen, Annotieren, Übersetzen und Wiederholen.

Anforderungen:

- Zielsprachlicher Text wird lesbar dargestellt.
- Unbekannte Wörter und Phrasen können markiert werden.
- Markierungen können Bedeutungen, Notizen, Beispiele, Grammatikhinweise und Tags erhalten.
- Nutzer können Sätze als Lernobjekte speichern.
- Textstellen können als „verstanden“, „unsicher“, „prüfungsrelevant“, „fachsprachlich wichtig“ oder „später wiederholen“ markiert werden.
- Optional sollen Parallelübersetzungen angezeigt werden.
- Die App soll zwischen Wort, Phrase, Satz und Absatz unterscheiden können.
- Die App soll schwierige Strukturen hervorheben können, z. B. Passiv, Relativsätze, Konditionalsätze, Nominalisierungen oder Fachterminologie.

### 8.3 Vokabel-, Phrasen- und Satzsystem

Das System darf sich nicht auf Einzelvokabeln beschränken. Gerade fachsprachliches und wissenschaftsnahes Lernen benötigt Phrasen, Kollokationen, Satzmuster und Definitionen.

Anforderungen:

- Unterstützung für Einzelwörter.
- Unterstützung für Mehrwortausdrücke und Phrasen.
- Unterstützung für vollständige Sätze.
- Unterstützung für Definitionen in Ziel- und Muttersprache.
- Unterstützung für Kontextbeispiele.
- Unterstützung für Fachgebiet, Quelle, Register, Stil und Verwendungsnotizen.
- Markierung von falschen Freunden, Synonymen, Antonymen und typischen Verwechslungen.
- Lernobjekte sollen mit Textstellen verbunden bleiben.

### 8.4 Spaced-Repetition-Engine

Die Wiederholungslogik ist ein Kernbestandteil. Sie soll jedoch nicht nur Wörter abfragen, sondern verschiedene Arten von Lernobjekten und Kompetenzen.

Anforderungen:

- Fällige Wiederholungen pro Tag.
- Wiederholungsintervalle abhängig von Leistung und Schwierigkeitsgrad.
- Unterschiedliche Review-Modi: Wiedererkennen, aktiver Abruf, Schreiben, Hören, Aussprache, Cloze, Übersetzung, Kontextnutzung.
- Fehler führen zu kürzeren Intervallen.
- Sicher beherrschte Inhalte werden seltener gezeigt.
- Nutzer können Karten pausieren, archivieren oder als bekannt markieren.
- Die App soll transparent erklären, warum ein Inhalt wiederholt wird.
- Import/Export muss perspektivisch möglich sein, z. B. für Anki-kompatible Daten.

### 8.5 Retrieval- und Selbsttestsystem

Die App soll aktive Tests systematisch einsetzen. Selbsttests sind nicht nur Kontrolle, sondern Teil des Lernprozesses.

Anforderungen:

- Freitextantworten.
- Übersetzung aus und in die Zielsprache.
- Cloze-Aufgaben.
- Diktat.
- Hörverständnisfragen.
- Satzrekonstruktion.
- Zuordnung von Definitionen.
- „Erkläre den Begriff in eigenen Worten“.
- „Fasse den Absatz in der Zielsprache zusammen“.
- „Verwende das Wort in einem neuen Satz“.
- Selbsteinschätzung nach jeder Aufgabe.

### 8.6 Grammatik- und Musterlabor

Grammatik soll nicht als isoliertes Regelbuch, sondern als Analysewerkzeug für echte Sprache erscheinen.

Anforderungen:

- Grammatikthemen können aus Textstellen heraus erkannt und verlinkt werden.
- Nutzer können Grammatikmuster sammeln.
- Satzbaustrukturen können kommentiert werden.
- Typische Fehler des Nutzers werden gruppiert.
- Grammatikübungen entstehen aus echten Nutzertexten oder gelesenen Sätzen.
- Die App soll erklären, wann eine Struktur verwendet wird, nicht nur wie sie gebildet wird.
- Fachsprachliche Muster wie Nominalstil, Passiv, hedging, cautious claims, abstracts, definitions and limitations sollen unterstützt werden, zumindest für Englisch als erste Ausbaustufe.

### 8.7 Aussprache- und Shadowing-Studio

Aussprache ist für eine hochwertige Sprachlern-App wichtig, auch wenn sie technisch anspruchsvoll ist. Die erste Version kann einfach beginnen, sollte aber strukturell vorbereitet sein.

Anforderungen:

- Native-Speaker-Audio oder Referenzaudio kann abgespielt werden.
- Nutzer können eigene Aussprache aufnehmen.
- Nutzer können Referenz und eigene Aufnahme vergleichen.
- Shadowing-Modus: Hören, Nachsprechen, Wiederholen.
- Sätze aus der Lernbibliothek können als Shadowing-Material verwendet werden.
- Die App kann einfache Selbsteinschätzungen erfassen: verständlich, unsicher, zu langsam, schwieriger Laut, Betonung falsch.
- Später optional: automatische Ausspracheanalyse, Phonem-Feedback, Betonungsanalyse, Pausen- und Rhythmusanalyse.

### 8.8 Hörverständnis- und Diktatmodul

Wissenschaftliches und berufliches Sprachlernen darf nicht nur visuell sein. Nutzer müssen Vorträge, Meetings, Podcasts und Gespräche verstehen können.

Anforderungen:

- Audio kann als Lernmaterial eingebunden werden.
- Abschnitte können wiederholt abgespielt werden.
- Diktatübungen können aus kurzen Audiostellen erstellt werden.
- Nutzer können Transkripte mit Audio verbinden.
- Geschwindigkeit kann angepasst werden.
- Schwierige Stellen können markiert und wiederholt werden.

### 8.9 Schreib- und Output-Studio

Die App soll produktive Sprache fördern. Besonders für Wissenschaft, Beruf und Fachkommunikation ist Schreiben zentral.

Anforderungen:

- Freie Schreibaufgaben.
- Zusammenfassungen gelesener Texte.
- Fachliche Definitionen in eigenen Worten.
- E-Mail-, Abstract-, Dokumentations- und Präsentationsübungen.
- Stilprofile: neutral, wissenschaftlich, geschäftlich, einfach, höflich.
- Feedback auf Grammatik, Wortwahl, Struktur, Klarheit und Register.
- Eigene Texte können als Lernquelle genutzt werden.
- Fehler aus eigenen Texten können in Wiederholungsaufgaben umgewandelt werden.

### 8.10 KI-Tutor und Dialogsimulation

KI kann ein starkes Modul sein, aber sie muss kontrolliert und transparent eingesetzt werden.

Anforderungen:

- KI-Dialoge für Alltag, Beruf, Studium und Forschung.
- Rollenspiele, z. B. Bewerbungsgespräch, Konferenzgespräch, Smalltalk, Meeting, Fachpräsentation, Supportgespräch.
- KI soll Antworten sprachlich korrigieren und alternative Formulierungen anbieten.
- KI soll auf Niveau, Ziel und Thema des Nutzers reagieren.
- KI soll zwischen Sprachkorrektur und fachlicher Bewertung unterscheiden.
- KI darf fachliche Inhalte nicht als garantiert korrekt ausgeben.
- Nutzer sollen KI-Ausgaben als unsichere Hilfestellung erkennen können.
- Datenschutz und lokale/optionale Cloud-Verarbeitung müssen klar geregelt werden.

### 8.11 Lernstrategie- und Metakognitionsmodul

Dieses Modul ist wesentlich, um den Scientific-Charakter sichtbar zu machen.

Anforderungen:

- Nutzer definieren Lernziele: Sprache, Niveau, Fachgebiet, Kommunikationssituationen, Zeitrahmen.
- Nutzer wählen Lernschwerpunkte: Lesen, Hören, Sprechen, Schreiben, Vokabular, Grammatik, Fachsprache.
- Die App zeigt, ob das Lernen ausgewogen ist.
- Die App kann Hinweise geben: „Du liest viel, sprichst aber kaum“, „Du wiederholst Vokabeln, verwendest sie aber selten aktiv“, „Deine Fehler betreffen häufig Präpositionen“.
- Wochenrückblick mit Reflexionsfragen.
- Lernjournal für Beobachtungen, Schwierigkeiten und Strategien.
- Selbstbewertung vor und nach Lernphasen.
- Optional: Experimentiermodus, in dem Nutzer Lernmethoden vergleichen können, z. B. „Cloze vs. freie Reproduktion“.

### 8.12 Lernanalyse und Fortschrittsmessung

Die App soll Fortschritt nicht nur als Punktezahl anzeigen. Sie soll Kompetenzbereiche sichtbar machen.

Anforderungen:

- Übersicht über gelesene Wörter, Texte, Sätze, Audiozeit, Sprechzeit, Schreibaufgaben und Wiederholungen.
- Kompetenzprofile: Wortschatz, Satzverständnis, Hörverständnis, Aussprache, Schreiben, Grammatik, Fachsprache.
- Fehleranalyse nach Kategorien.
- Entwicklung über Zeit.
- Langzeitbehalten statt nur Tagesleistung.
- Anzeige von aktiver und passiver Beherrschung.
- Optional CEFR-orientierte Selbsteinschätzung und Aufgabenklassifikation.

### 8.13 Fachsprachen- und Terminologiemodul

Scientific soll auch fachsprachlich sichtbar werden, aber nicht nur als Wortliste.

Anforderungen:

- Fachgebiete können angelegt werden, z. B. Informatik, Biologie, Medizin, Recht, Wirtschaft, Statistik, Chemie.
- Begriffe können Definitionen, Quellen, Beispiele, Übersetzungen, Abkürzungen und Verwendungsnotizen erhalten.
- Begriffe können Beziehungen haben: Oberbegriff, Unterbegriff, Synonym, verwandter Begriff, Abkürzung, Gegenteil.
- Typische fachsprachliche Kollokationen werden unterstützt, z. B. „conduct a study“, „raise an objection“, „provide evidence“, „statistically significant“.
- Fachtexte können nach Terminologie durchsucht werden.
- Export als Glossar ist perspektivisch möglich.

### 8.14 Quellen-, Notiz- und Annotationensystem

Die App soll mit Quellen arbeiten können. Dies passt stark zu SASD und unterscheidet das Produkt von reinen Lernapps.

Anforderungen:

- Zu jedem importierten Inhalt können Quelle, Autor, URL, Datum, Lizenzhinweis und Notizen gespeichert werden.
- Annotationen können farblich oder typisiert sein: Wort, Grammatik, Fachbegriff, Stil, Unsicherheit, Aufgabe.
- Nutzer können aus Annotationen Lernobjekte erzeugen.
- Annotationen bleiben mit dem ursprünglichen Kontext verbunden.
- Export der Notizen als Markdown soll möglich sein.

### 8.15 Lernplan und Routine-Modul

Die App soll Lernen planbar machen, ohne Nutzer in ein Kinderspielsystem zu drücken.

Anforderungen:

- Tages-, Wochen- und Monatsziele.
- Lernroutinen: Lesen, Wiederholen, Hören, Sprechen, Schreiben.
- Fällige Aufgaben.
- Flexible Zeitfenster.
- Optional Erinnerungen.
- Pausen- und Schonmodus, damit Streak-Verlust nicht demotiviert.
- Lernprioritäten: Prüfung, Projekt, Reise, Beruf, Fachgebiet.

### 8.16 Prüfungs- und Nachweismodus

Für Schüler, Studierende und Berufstätige kann ein Prüfungsmodus wichtig sein.

Anforderungen:

- Test aus ausgewählten Lernobjekten.
- Zufällige Aufgabenmischung.
- Zeitbegrenzung optional.
- Fehlerliste.
- Wiederholungsplan nach Test.
- Exportierbarer Lernbericht.
- Keine invasive Überwachung.

### 8.17 Import, Export und Interoperabilität

Ein SASD-Produkt sollte nicht als Datensilo konzipiert werden.

Anforderungen:

- Export von Vokabeln, Phrasen, Sätzen und Notizen als Markdown/CSV/JSON.
- Perspektivisch Anki-Export.
- Import einfacher CSV-Listen.
- Import eigener Texte.
- Backup und Restore.
- Offenes lokales Datenformat bevorzugt.

---

## 9. Funktionale Anforderungen im Lastenheft-Stil

### 9.1 Muss-Anforderungen für eine ernsthafte erste nutzbare Version

**FA-001 Lernbibliothek:** Die Anwendung muss Lerninhalte in einer Bibliothek verwalten können. Dazu gehören mindestens Texte, Vokabeln, Phrasen, Sätze, Notizen und Tags.

**FA-002 Mehrsprachigkeit der Lernobjekte:** Die Anwendung muss mindestens eine Ziel- und eine Ausgangssprache pro Lernprojekt unterstützen. Ein späterer Ausbau auf mehrere Zielsprachen muss vorbereitet sein.

**FA-003 Textimport:** Die Anwendung muss eigene Texte aufnehmen können, mindestens durch Einfügen aus der Zwischenablage oder Anlage eines Textdokuments innerhalb der App.

**FA-004 Annotation:** Nutzer müssen Wörter, Phrasen und Sätze in Texten markieren und kommentieren können.

**FA-005 Lernobjekt-Erzeugung aus Kontext:** Nutzer müssen aus markierten Textstellen Lernobjekte erzeugen können, ohne den Kontext zu verlieren.

**FA-006 Spaced Repetition:** Die Anwendung muss fällige Wiederholungen unterstützen und Lernobjekte nach einem Wiederholungsplan erneut vorlegen.

**FA-007 Aktiver Abruf:** Die Anwendung muss mindestens einen aktiven Selbsttestmodus enthalten, bei dem Nutzer Antworten nicht nur wiedererkennen, sondern aktiv eingeben oder bewerten.

**FA-008 Unterschiedliche Lernobjekttypen:** Die Anwendung muss mindestens Wörter, Phrasen und Sätze unterscheiden können.

**FA-009 Fehlererfassung:** Fehler und Unsicherheiten müssen gespeichert und für spätere Wiederholung nutzbar gemacht werden.

**FA-010 Lernjournal:** Nutzer müssen kurze Reflexionsnotizen zum Lernprozess erfassen können.

**FA-011 Lernübersicht:** Die Anwendung muss anzeigen, welche Inhalte heute fällig sind und welche Lernbereiche zuletzt geübt wurden.

**FA-012 Datenschutzfreundliche Grundarchitektur:** Persönliche Lerninhalte dürfen nicht ungefragt an externe Dienste übertragen werden.

**FA-013 Export:** Die Anwendung muss mindestens einen einfachen Export der eigenen Lerninhalte und Notizen ermöglichen.

**FA-014 Backup:** Die Anwendung muss eine Sicherung der lokalen Lerndaten ermöglichen oder zumindest die Daten in einem transparenten, kopierbaren Format speichern.

**FA-015 Verständliche Erklärungen:** Die App muss erklären, warum Inhalte wiederholt werden und welche Lernstrategie eine Übung unterstützt.

### 9.2 Soll-Anforderungen für eine starke V1/V1.5

**FA-101 Scientific Reader:** Die Anwendung soll einen eigenen Lesemodus bereitstellen, in dem Texte, Markierungen, Notizen, Lernobjekte und Übersetzungshilfen zusammenarbeiten.

**FA-102 Cloze-Übungen:** Die Anwendung soll Lückentextübungen aus Sätzen erzeugen können.

**FA-103 Diktatmodus:** Die Anwendung soll perspektivisch kurze Diktatübungen unterstützen, sobald Audio vorhanden ist.

**FA-104 Shadowing-Vorbereitung:** Sätze sollen als Shadowing-Material markiert werden können.

**FA-105 Aufnahme eigener Aussprache:** Nutzer sollen eigene Audioaufnahmen zu Sätzen speichern können.

**FA-106 Grammatiknotizen:** Nutzer sollen Grammatikmuster an Sätzen markieren und speichern können.

**FA-107 Fachgebiete:** Lernobjekte sollen Fachgebieten zugeordnet werden können.

**FA-108 Quellenverwaltung:** Inhalte sollen Quellenangaben erhalten können.

**FA-109 Wochenbericht:** Die App soll eine einfache wöchentliche Auswertung erstellen.

**FA-110 Lernbalance:** Die App soll anzeigen, ob der Nutzer einseitig lernt, z. B. nur Vokabeln, aber keine Ausgabe trainiert.

**FA-111 Import/Export CSV:** Für Vokabel- und Satzlisten soll CSV-Import und CSV-Export möglich sein.

**FA-112 Markdown-Export:** Notizen, Glossare und Lernberichte sollen als Markdown exportierbar sein.

**FA-113 KI-unterstützte Erklärung optional:** Die App soll optional KI-Erklärungen zu Textstellen, Sätzen und Fehlern ermöglichen, aber ohne Cloud-Zwang.

**FA-114 CEFR-orientierte Zielsetzung:** Nutzer sollen Lernziele grob an CEFR-Stufen orientieren können, ohne dass die App offiziell zertifizierte Prüfungsniveaus behaupten muss.

### 9.3 Kann-Anforderungen für spätere Versionen

**FA-201 KI-Dialogsimulation:** Die Anwendung kann Rollenspiele und Dialoge mit einem KI-Tutor ermöglichen.

**FA-202 Automatische Ausspracheanalyse:** Die Anwendung kann Aussprache, Betonung, Pausen und Rhythmus automatisch bewerten.

**FA-203 Video- und Untertitelimport:** Die Anwendung kann Videos oder Transkripte mit Untertiteln als Lernmaterial verwenden.

**FA-204 RSS- und Web-Import:** Die Anwendung kann RSS-Feeds und Webseiten als Lernquellen nutzen.

**FA-205 Terminologiegraph:** Fachbegriffe können als vernetztes Begriffsmodell dargestellt werden.

**FA-206 Lernexperimente:** Nutzer können verschiedene Lernmethoden vergleichen und reflektieren.

**FA-207 Tutor-/Lehrer-Modus:** Lehrer oder Coaches können Lernlisten, Aufgaben und Feedback verwalten.

**FA-208 Community-Korrektur:** Nutzer können Texte oder Audio für freiwillige Korrektur freigeben.

**FA-209 Gruppen und Klassen:** Institutionen können Gruppen, Kurse oder Lernkohorten verwalten.

**FA-210 Zertifikatsnahe Reports:** Die Anwendung kann Berichte erzeugen, die sich an CEFR-Kompetenzen oder Prüfungszielen orientieren.

---

## 10. Nicht-funktionale Anforderungen

### 10.1 Datenschutz und Privacy

Sprachlernen kann sehr persönliche Daten enthalten: Interessen, Beruf, Gesundheits- oder Forschungsinhalte, politische Texte, berufliche Dokumente, Audioaufnahmen und Lernschwächen. Daher ist Datenschutz zentral.

Anforderungen:

- Local-first sollte bevorzugt werden.
- Cloud-Funktionen dürfen nur optional und transparent sein.
- Audioaufnahmen müssen besonders geschützt werden.
- KI-Verarbeitung muss klar gekennzeichnet werden.
- Nutzer müssen wissen, welche Daten lokal bleiben und welche extern verarbeitet werden.
- Keine Telemetrie ohne ausdrückliche Zustimmung.

### 10.2 Nachvollziehbarkeit

Das System soll erklärbar bleiben.

Anforderungen:

- Wiederholungsentscheidungen sollen nachvollziehbar sein.
- KI-Ergebnisse sollen nicht als objektive Wahrheit dargestellt werden.
- Lernstatistiken müssen verständlich sein.
- Export und Backup müssen überprüfbar sein.

### 10.3 Erweiterbarkeit

Da das Produkt später deutlich wachsen kann, muss die Konzeption Erweiterungspunkte vorsehen.

Anforderungen:

- Neue Übungstypen sollen später ergänzt werden können.
- Neue Sprachen sollen möglich sein.
- Neue Importquellen sollen möglich sein.
- Neue Analyseverfahren sollen möglich sein.
- Ein späterer Wechsel von einfacher lokaler Speicherung zu SQLite oder einer komplexeren Datenhaltung soll möglich bleiben.

### 10.4 Bedienbarkeit

Die App darf trotz wissenschaftlichem Anspruch nicht überladen wirken.

Anforderungen:

- Einsteiger müssen mit wenigen Funktionen starten können.
- Fortgeschrittene Funktionen sollen schrittweise sichtbar werden.
- Lernende sollen nicht gezwungen werden, jede Metadatenoption zu pflegen.
- Gute Standardwerte sind wichtiger als maximale Konfigurierbarkeit.

### 10.5 Qualität und Vertrauen

Die App soll ruhig, seriös und professionell wirken.

Anforderungen:

- Keine aggressive Gamification.
- Keine manipulativen Streak-Mechaniken.
- Keine falschen Erfolgsversprechen wie „fließend in 30 Tagen“.
- Lernfortschritt soll ehrlich dargestellt werden.
- Fehler sollen als Lernmaterial behandelt werden, nicht als Scheitern.

---

## 11. Priorisierung nach Produktphasen

### 11.1 Phase 0 – Produktfundament und Dokumentation

Ziele:

- Produktvision klären.
- Lastenheft und später Pflichtenheft erstellen.
- Featureumfang begrenzen.
- Datenmodell grob entwerfen.
- Risiken und Nicht-Ziele dokumentieren.

Ergebnis:

- Klarer SASD-Produktansatz.
- Keine Verwechslung mit Duolingo- oder phase6-Klon.
- Basis für technische Umsetzung.

### 11.2 Phase 1 – Local-first Learning Library

Ziele:

- Lokale Anwendung mit Lernprojekten.
- Texte, Wörter, Phrasen, Sätze erfassen.
- Tags, Fachgebiete und Notizen.
- Einfache Suche.
- Export/Backup.

Warum zuerst?

Ohne Lernbibliothek gibt es keinen wissenschaftlichen Arbeitsraum. Eine reine Übungsmaschine wäre zu nah an phase6.

### 11.3 Phase 2 – Scientific Reader und Annotationen

Ziele:

- Texte lesen.
- Wörter/Phrasen/Sätze markieren.
- Notizen und Quellen erfassen.
- Lernobjekte aus Textstellen erzeugen.

Warum wichtig?

Dies macht den Unterschied zu klassischen Kurs-Apps aus. Der Nutzer lernt an echten Inhalten.

### 11.4 Phase 3 – Spaced Repetition und Retrieval

Ziele:

- Wiederholungsplan.
- Fällige Reviews.
- Aktiver Abruf.
- Fehlerwiederholung.
- Cloze und Freitextmodus.

Warum wichtig?

Dies ist der methodische Kern für langfristiges Lernen.

### 11.5 Phase 4 – Lernanalyse und Metakognition

Ziele:

- Lernjournal.
- Wochenbericht.
- Lernbalance.
- Selbsteinschätzung.
- Reflexionsfragen.

Warum wichtig?

Hier wird „Scientific“ sichtbar: Der Nutzer beobachtet und verbessert seinen Lernprozess.

### 11.6 Phase 5 – Audio, Aussprache und Shadowing

Ziele:

- Audio zu Sätzen.
- Aufnahme eigener Stimme.
- Shadowing-Modus.
- Hörverständnis- und Diktatgrundlagen.

Warum wichtig?

Ohne Hören und Sprechen bleibt die App ein Lesesystem. Für echte Sprachkompetenz ist Audio unverzichtbar.

### 11.7 Phase 6 – KI-gestützte Erklärung und Dialoge

Ziele:

- KI-Erklärungen zu Textstellen.
- KI-generierte Übungen.
- Dialogsimulation.
- Schreibfeedback.

Warum später?

KI ist wertvoll, aber nur dann seriös, wenn Datenmodell, Datenschutz, Lernobjekte und Grundübungen bereits stabil sind.

### 11.8 Phase 7 – Fachsprachen- und Terminologiegraph

Ziele:

- Begriffsnetze.
- Fachglossare.
- Kollokationen.
- Exportierbare Terminologie.
- Fachtextanalyse.

Warum wichtig?

Dies stärkt den Scientific- und SASD-Charakter erheblich.

### 11.9 Phase 8 – Community, Tutor und Institutionen

Ziele:

- Vorbereitung echter Gespräche.
- Tutor-Feedback.
- Lernberichte.
- Kursgruppen.
- optional Community-Korrektur.

Warum spät?

Community-Funktionen bringen Datenschutz-, Moderations- und Qualitätsrisiken mit sich. Sie sollten nicht den MVP belasten.

---

## 12. MVP-Vorschlag

Ein realistischer MVP sollte nicht versuchen, Duolingo, LingQ, Anki, Speechling und Talkpal gleichzeitig vollständig zu ersetzen. Der MVP sollte stattdessen eine kleine, klar unterscheidbare Kernleistung liefern.

### 12.1 MVP-Leitsatz

> Der MVP ist ein local-first Scientific Reader mit Lernobjekten, Annotationen, Spaced Repetition, aktiven Selbsttests und Lernreflexion.

### 12.2 MVP-Funktionen

Der MVP sollte enthalten:

1. Lernprojekte pro Sprache.
2. Textbibliothek.
3. Textimport per Copy & Paste.
4. Markieren von Wörtern, Phrasen und Sätzen.
5. Anlage von Lernobjekten aus Markierungen.
6. Tags und Fachgebiete.
7. einfache Quellenangabe.
8. einfache Spaced-Repetition-Wiederholung.
9. Review-Modus mit Selbsteinschätzung.
10. Cloze- oder Freitextübung für Sätze.
11. Lernjournal.
12. Tagesübersicht mit fälligen Wiederholungen.
13. Export als Markdown/JSON.
14. Backup der lokalen Daten.

### 12.3 Nicht im MVP

Nicht in den MVP gehören:

- vollständiger KI-Tutor,
- Community,
- Lehrer-Marktplatz,
- automatische Aussprachebewertung,
- Videoimport,
- komplexe CEFR-Zertifizierung,
- mobile App,
- Cloud-Synchronisation,
- aufwendige Gamification.

Diese Funktionen sind wichtig, würden aber den ersten Entwicklungsschritt zu stark überladen.

---

## 13. Feature-Auswahl: Was wirklich sinnvoll erscheint

### 13.1 Hohe Priorität

#### Scientific Reader

Der Scientific Reader ist das wichtigste Differenzierungsmerkmal. Er verbindet LingQ, Beelinguapp und Research-Workflow, geht aber stärker Richtung SASD-Wissensarbeit.

#### Kontextbasierte Lernobjekte

Ein Wort ohne Satz und Quelle ist oft zu schwach. Die App sollte von Anfang an Kontext erhalten.

#### Spaced Repetition für Wörter, Phrasen und Sätze

Der phase6- und Anki-Gedanke bleibt wichtig, muss aber auf Satz- und Kontextlernen erweitert werden.

#### Retrieval Practice

Aktiver Abruf muss wichtiger sein als bloßes Wiedererkennen.

#### Lernjournal und Reflexion

Dies ist ein wichtiger Scientific-Baustein und zugleich relativ einfach umzusetzen.

#### Fachgebiete und Quellen

Diese Funktionen geben dem Produkt sofort SASD-Charakter.

### 13.2 Mittlere Priorität

#### Audio und Shadowing

Didaktisch sehr wichtig, aber technisch etwas aufwendiger. Sollte früh vorbereitet, aber nicht zwingend im allerersten Prototyp vollständig umgesetzt werden.

#### Grammatiklabor

Sehr wertvoll, aber zunächst kann es als manuelle Grammatiknotiz beginnen.

#### KI-Erklärungen

Sehr nützlich, aber wegen Datenschutz, Kosten und Qualitätskontrolle besser optional und später.

#### CEFR-orientierte Ziele

Sinnvoll als Orientierung, aber nicht als harte Zertifizierung.

### 13.3 Niedrigere Priorität für den Anfang

#### Community-Korrektur

Potenziell wertvoll, aber moderations- und datenschutzintensiv.

#### Lehrer-Marktplatz

Nicht Kernkompetenz für den Anfang.

#### Intensive Gamification

Kann sogar schädlich für die Positionierung sein.

#### VR/AR

Interessant als Experiment, aber für SASD nicht vorrangig.

---

## 14. Risiken und Gegenmaßnahmen

### 14.1 Risiko: Zu großer Funktionsumfang

Die Produktidee hat viele mögliche Module. Das größte Risiko ist Überladung.

Gegenmaßnahme:

- MVP strikt begrenzen.
- Erweiterungspunkte dokumentieren.
- Phasenweise entwickeln.
- Nicht jede gute Idee sofort umsetzen.

### 14.2 Risiko: Scientific wird nur Marketing

Wenn Scientific nur durch Fachwortschatz sichtbar wird, bleibt das Produkt schwach positioniert.

Gegenmaßnahme:

- Lernmethoden explizit im Produkt sichtbar machen.
- Reflexion, Lernstrategie und Nachvollziehbarkeit integrieren.
- Quellen, Annotationen und fachliche Kontexte unterstützen.

### 14.3 Risiko: KI erzeugt falsches Vertrauen

KI kann Fehler machen und fachliche Inhalte halluzinieren.

Gegenmaßnahme:

- KI als Hilfsmittel kennzeichnen.
- Keine fachliche Richtigkeit garantieren.
- Quellen und Nutzerprüfung fördern.
- KI zunächst optional machen.

### 14.4 Risiko: Nutzer werden durch Komplexität abgeschreckt

Scientific-Funktionen können überfordern.

Gegenmaßnahme:

- Einsteigerfreundlicher Standardmodus.
- Fortgeschrittene Funktionen einklappbar.
- Gute Beispielprojekte.
- Geführte erste Schritte.

### 14.5 Risiko: Datenschutzprobleme durch Texte und Audio

Nutzer können sensible Inhalte importieren oder aufnehmen.

Gegenmaßnahme:

- Local-first.
- Keine automatische Cloud-Verarbeitung.
- Klare Warnhinweise vor KI- oder Cloud-Funktionen.
- Export und Löschung ermöglichen.

---

## 15. Akzeptanzkriterien auf Produktebene

Die erste ernsthafte Version gilt als erfolgreich, wenn folgende Bedingungen erfüllt sind:

1. Ein Nutzer kann ein Sprachlernprojekt anlegen.
2. Ein Nutzer kann einen echten Text importieren.
3. Ein Nutzer kann unbekannte Wörter, Phrasen und Sätze markieren.
4. Ein Nutzer kann daraus Lernobjekte erzeugen.
5. Ein Nutzer kann diese Lernobjekte nach einem Wiederholungsplan üben.
6. Ein Nutzer kann mindestens teilweise aktiv abrufen statt nur wiedererkennen.
7. Ein Nutzer kann Lernnotizen und Reflexionen speichern.
8. Ein Nutzer kann seinen Lernfortschritt nachvollziehen.
9. Ein Nutzer kann seine Daten exportieren oder sichern.
10. Das Produkt wirkt nicht wie ein Duolingo- oder phase6-Klon, sondern wie ein seriöses SASD-Sprachlernwerkzeug.

---

## 16. Offene fachliche Entscheidungen

Vor dem Pflichtenheft sollten folgende Fragen geklärt werden:

1. Soll die erste Version eine Desktop-App, Web-App oder lokale Web-App werden?
2. Welche erste Zielsprache wird unterstützt? Englisch wäre wegen Fachsprache und SASD naheliegend.
3. Soll die App zuerst für Deutsch→Englisch oder allgemeiner mehrsprachig modelliert werden?
4. Soll von Anfang an SQLite verwendet werden oder zunächst JSON?
5. Soll KI in V1 vollständig fehlen, optional vorhanden sein oder nur als vorbereitete Schnittstelle geplant werden?
6. Soll Audio in V1 enthalten sein oder erst ab V2?
7. Soll das Produkt später kommerziell, intern oder Open Source gedacht sein?
8. Welche Inhalte dürfen mitgeliefert werden, ohne Lizenzprobleme zu erzeugen?
9. Wie stark soll CEFR bereits in der ersten Version berücksichtigt werden?
10. Welche Rolle soll die App im Verhältnis zum geplanten SASD Feed Reader spielen?

---

## 17. Empfohlene Produktpositionierung

Die App sollte nicht als „Sprachlernspiel“ positioniert werden, sondern als:

> **Scientific Language Learning Workbench für echte Texte, Fachsprache, Wiederholung, aktive Anwendung und reflektiertes Lernen.**

Mögliche Kurzbeschreibung:

> SASD Language Lab hilft ernsthaften Lernenden, Sprachen anhand echter Inhalte zu lernen. Die App verbindet einen Scientific Reader, Spaced Repetition, aktive Selbsttests, Annotationen, Fachwortschatz, Lernjournal und später KI-gestützte Dialoge zu einer ruhigen, datenschutzfreundlichen Lernumgebung.

---

## 18. Wichtigste Empfehlung

Die wichtigste Entscheidung ist, den Anfang bewusst klein, aber konzeptionell richtig zu wählen.

Nicht zuerst bauen:

- Duolingo-Pfad,
- vollständige Kursplattform,
- KI-Avatar,
- Community,
- Lehrer-Marktplatz.

Zuerst bauen:

- Lernbibliothek,
- Scientific Reader,
- Kontextmarkierungen,
- Lernobjekte,
- Spaced Repetition,
- aktiver Abruf,
- Lernjournal,
- Export/Backup.

Damit entsteht ein Produktkern, der wirklich zu SASD passt und später in viele Richtungen wachsen kann.

---

## 19. Quellen und fachliche Bezugspunkte

Die folgenden Quellen und Konzepte wurden zur fachlichen Einordnung herangezogen. Sie dienen nicht als vollständige Literaturliste, sondern als wissenschaftliche Grundlage für die Lernprinzipien dieses Lastenhefts.

- Dunlosky et al. (2013): *Improving Students’ Learning With Effective Learning Techniques*. Übersicht zu Lerntechniken wie Practice Testing und Distributed Practice.  
  https://journals.sagepub.com/doi/10.1177/1529100612453266
- Roediger & Karpicke (2006): *Test-Enhanced Learning / The Power of Testing Memory*. Grundlage für Retrieval Practice und Testing Effect.  
  https://pubmed.ncbi.nlm.nih.gov/16507066/
- Cepeda et al. (2006): *Distributed Practice in Verbal Recall Tasks*. Meta-Analyse zum Spacing Effect.  
  https://pubmed.ncbi.nlm.nih.gov/16719566/
- Bjork & Bjork: *Desirable Difficulties*. Lernschwierigkeiten wie Spacing, Interleaving und aktiver Abruf können langfristiges Lernen stärken, wenn sie passend dosiert sind.  
  https://bjorklab.psych.ucla.edu/wp-content/uploads/sites/13/2016/04/EBjork_RBjork_2011.pdf
- Paul Nation (2007): *The Four Strands*. Sprachlernkurse sollten meaning-focused input, meaning-focused output, language-focused learning und fluency development ausbalancieren.  
  https://www.wgtn.ac.nz/lals/resources/paul-nations-resources/paul-nations-publications/publications/documents/2007-Four-strands.pdf
- Council of Europe: CEFR und CEFR Companion Volume. Relevanz für Kompetenzorientierung, Mediation, plurilinguale/plurikulturelle Kompetenz und Lernzielbeschreibung.  
  https://www.coe.int/en/web/common-european-framework-reference-languages
- National Academies: *How People Learn II*. Relevanz für Lernumgebungen, Metakognition und selbstreguliertes Lernen.  
  https://www.nationalacademies.org/read/24783/

---

## 20. Anhang: Feature-Matrix für SASD-Übernahme

| Feature | Relevanz | Priorität | Herkunft / Inspiration | Bemerkung |
|---|---:|---:|---|---|
| Lernkartei | hoch | Muss | phase6, Anki | Aber erweitert um Sätze und Kontext |
| Spaced Repetition | sehr hoch | Muss | phase6, Anki, Glossika | Wissenschaftlich zentral |
| Aktiver Abruf | sehr hoch | Muss | Anki, Retrieval Practice | Muss mehr sein als Multiple Choice |
| Echte Texte | sehr hoch | Muss | LingQ, Beelinguapp | Kern der SASD-Differenzierung |
| Annotationen | sehr hoch | Muss | LingQ, Research Reader | Scientific-Kernfunktion |
| Quellenverwaltung | hoch | Soll | Research Workflow | Wichtig für Fachtexte |
| Fachgebiete | hoch | Soll | SASD-Konzept | Stärkt Scientific-Charakter |
| Phrasen und Kollokationen | hoch | Muss/Soll | Glossika, Clozemaster | Wichtiger als Einzelwörter allein |
| Satzlernen | sehr hoch | Muss | Glossika, Clozemaster | Basis für Transfer |
| Cloze-Übungen | hoch | Soll | Clozemaster, Anki | Gute Retrieval-Form |
| Grammatik im Kontext | hoch | Soll | Babbel, LingoDeer | Nicht als isoliertes Regelbuch |
| Paralleltexte | mittel/hoch | Soll | Beelinguapp | Sehr hilfreich für Lesekompetenz |
| Audio-Wiederholung | hoch | Soll | Pimsleur, Speechling | Für Hörkompetenz notwendig |
| Shadowing | hoch | Soll/V2 | Speechling, Pimsleur | Gute Sprechübung |
| Ausspracheaufnahme | mittel/hoch | Soll/V2 | Speechling | Automatische Bewertung später |
| KI-Dialoge | hoch, aber riskant | Kann/V2+ | Talkpal AI, Mondly | Datenschutz und Qualität beachten |
| Schreibfeedback | hoch | Kann/V2+ | KI-Systeme, Busuu | Wichtig für produktive Kompetenz |
| Community-Korrektur | mittel | Kann/V3 | Busuu, HelloTalk, Tandem | Moderationsaufwand |
| Tutor-Integration | mittel | Kann/V3 | italki, Preply | Nicht MVP-relevant |
| Gamification | niedrig/mittel | Kann | Duolingo, Drops | Dezent, nicht dominierend |
| Streaks | niedrig | Kann | Duolingo | Schonmodus statt Druck |
| Lernjournal | sehr hoch | Muss/Soll | Metakognition | Scientific-Differenzierung |
| Wochenbericht | hoch | Soll | Learning Analytics | Unterstützt Selbstregulation |
| CEFR-Zielsetzung | mittel/hoch | Soll | CEFR | Orientierung, keine Zertifizierung |
| Terminologiegraph | hoch | Kann/V2+ | Wissenssysteme | Starker SASD-Ausbaupfad |
| Markdown-Export | hoch | Soll | SASD-Dokumentationsstil | Sehr passend für SASD |
| Anki-Export | mittel/hoch | Kann | Anki | Interoperabilität |
| RSS/Web-Import | hoch, später | Kann/V2+ | LingQ, SASD Feed Reader | Gute Verbindung zu SASD-Projekten |
| Video/Untertitel | mittel | Kann/V3 | FluentU, Yabla | Rechte und Technik beachten |

---

## 21. Schlussbemerkung

Dieses Lastenheft legt bewusst einen anspruchsvollen, aber realistischen Produktkern fest. Die App soll besser als phase6 sein, indem sie nicht nur Vokabeln wiederholt, sondern echte Sprache, echte Kontexte, wissenschaftlich begründete Lerntechnik und reflektierte Wissensarbeit verbindet.

Der empfohlene Weg ist ein ruhiges, solides, local-first Produkt mit starkem Lernkern. Wenn dieser Kern gut funktioniert, können KI, Audio, Fachterminologie, RSS-Import, Tutor-Feedback und Community später sinnvoll ergänzt werden.
