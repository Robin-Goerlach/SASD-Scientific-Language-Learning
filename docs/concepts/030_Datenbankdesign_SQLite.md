# Datenbankdesign für SQLite

**Projekt:** SASD Scientific Language Learning App  
**Dokumentversion:** v0.1  
**Datum:** 2026-05-27  
**Status:** Entwurf / Arbeitsgrundlage  

## 1. Ziel

Dieses Dokument beschreibt ein robustes relationales Datenmodell für V1. Der Fokus liegt auf einer lokalen SQLite-Datenbank, die später erweitert werden kann.

Die Datenbank muss unterstützen:

- mehrere Lernsprachen,
- mehrere Ausgangs-/Erklärungssprachen,
- Texte und importierte Inhalte,
- Annotationen,
- Wort-/Phrasenmodell,
- Lernobjekte,
- Review-Karten,
- SRS-Zustände,
- Lernjournal,
- Backups und Migrationen.

## 2. Grundsätze

### 2.1 UUIDs statt autoincrement als fachliche IDs

Für lokale Desktop-Apps reichen Autoincrement-IDs technisch aus. Für spätere Synchronisation, Exporte oder Zusammenführung von Daten sind UUIDs robuster.

Empfehlung:

- interne Primärschlüssel als `TEXT` UUID,
- `created_at` und `updated_at` als ISO-8601 UTC,
- keine fachliche Bedeutung in IDs.

### 2.2 Keine festen Sprachspalten

Nicht:

```sql
CREATE TABLE vocabulary (
  german TEXT,
  english TEXT
);
```

Sondern:

```sql
languages
lexical_entries
senses
translations
```

### 2.3 Trennung von Inhalt und Lernstatus

Ein Text, eine Annotation oder ein Lernobjekt ist nicht identisch mit dem Review-Zustand. Der Review-Zustand ist dynamisch und sollte getrennt gespeichert werden.

### 2.4 Soft Delete und Archivierung

Gerade bei Lernhistorie sollten Daten nicht still gelöscht werden. Für wichtige Entitäten sollte es geben:

- `is_archived`,
- `archived_at`,
- ggf. `deleted_at` erst später.

## 3. Kern-Tabellen

### 3.1 `app_metadata`

Speichert globale technische Informationen.

```sql
CREATE TABLE app_metadata (
    key TEXT PRIMARY KEY,
    value TEXT NOT NULL
);
```

Beispiele:

- `schema_version`,
- `created_with_app_version`,
- `last_backup_at`.

### 3.2 `languages`

Speichert Sprachen und Sprachvarianten.

```sql
CREATE TABLE languages (
    id TEXT PRIMARY KEY,
    bcp47_code TEXT NOT NULL UNIQUE,
    english_name TEXT NOT NULL,
    native_name TEXT,
    script_code TEXT,
    direction TEXT NOT NULL DEFAULT 'ltr',
    is_enabled INTEGER NOT NULL DEFAULT 1,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
```

Beispiele:

| bcp47_code | english_name | native_name | direction |
|---|---|---|---|
| `de-DE` | German | Deutsch | ltr |
| `en-US` | English | English | ltr |
| `ar-SA` | Arabic | العربية | rtl |
| `ja-JP` | Japanese | 日本語 | ltr |

### 3.3 `learning_profiles`

Ein Profil beschreibt eine konkrete Lernrichtung.

```sql
CREATE TABLE learning_profiles (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    base_language_id TEXT NOT NULL,
    target_language_id TEXT NOT NULL,
    explanation_language_id TEXT,
    is_default INTEGER NOT NULL DEFAULT 0,
    is_archived INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (base_language_id) REFERENCES languages(id),
    FOREIGN KEY (target_language_id) REFERENCES languages(id),
    FOREIGN KEY (explanation_language_id) REFERENCES languages(id)
);
```

Beispiele:

- Deutsch → Englisch
- Deutsch → Französisch
- Englisch → Japanisch

### 3.4 `content_items`

```sql
CREATE TABLE content_items (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    title TEXT NOT NULL,
    content_language_id TEXT NOT NULL,
    source_type TEXT NOT NULL,
    source_title TEXT,
    source_url TEXT,
    source_author TEXT,
    source_published_at TEXT,
    imported_at TEXT NOT NULL,
    difficulty_label TEXT,
    license_note TEXT,
    is_archived INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY (content_language_id) REFERENCES languages(id)
);
```

`source_type` kann z. B. sein:

- `manual_text`,
- `plain_text_file`,
- `html`,
- `pdf_extract`,
- `rss_article`,
- `transcript`.

### 3.5 `text_segments`

```sql
CREATE TABLE text_segments (
    id TEXT PRIMARY KEY,
    content_item_id TEXT NOT NULL,
    segment_index INTEGER NOT NULL,
    segment_type TEXT NOT NULL,
    text TEXT NOT NULL,
    normalized_text TEXT,
    char_start INTEGER,
    char_end INTEGER,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (content_item_id) REFERENCES content_items(id)
);
```

`segment_type`:

- `title`,
- `heading`,
- `paragraph`,
- `sentence`,
- `list_item`,
- `quote`.

Für V1 kann segmentweise Absatz oder Satz genügen. Später kann feinere Segmentierung ergänzt werden.

### 3.6 `annotations`

```sql
CREATE TABLE annotations (
    id TEXT PRIMARY KEY,
    content_item_id TEXT NOT NULL,
    text_segment_id TEXT NOT NULL,
    annotation_type TEXT NOT NULL,
    selected_text TEXT NOT NULL,
    char_start INTEGER NOT NULL,
    char_end INTEGER NOT NULL,
    note TEXT,
    color_label TEXT,
    priority INTEGER NOT NULL DEFAULT 0,
    lexical_entry_id TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    is_archived INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (content_item_id) REFERENCES content_items(id),
    FOREIGN KEY (text_segment_id) REFERENCES text_segments(id),
    FOREIGN KEY (lexical_entry_id) REFERENCES lexical_entries(id)
);
```

`annotation_type`:

- `unknown_word`,
- `important_term`,
- `phrase`,
- `grammar`,
- `definition`,
- `question`,
- `summary`,
- `metacognition`,
- `pronunciation`,
- `writing_style`.

### 3.7 `lexical_entries`

```sql
CREATE TABLE lexical_entries (
    id TEXT PRIMARY KEY,
    language_id TEXT NOT NULL,
    canonical_text TEXT NOT NULL,
    entry_type TEXT NOT NULL,
    part_of_speech TEXT,
    normalized_text TEXT,
    notes TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    is_archived INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (language_id) REFERENCES languages(id)
);
```

`entry_type`:

- `word`,
- `phrase`,
- `idiom`,
- `collocation`,
- `technical_term`,
- `grammar_pattern`.

### 3.8 `word_forms`

```sql
CREATE TABLE word_forms (
    id TEXT PRIMARY KEY,
    lexical_entry_id TEXT NOT NULL,
    form_text TEXT NOT NULL,
    normalized_text TEXT,
    form_type TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (lexical_entry_id) REFERENCES lexical_entries(id)
);
```

`form_type` kann später Morphologie aufnehmen:

- `plural`,
- `past`,
- `participle`,
- `inflected`,
- `romanized`,
- `variant`.

### 3.9 `senses`

```sql
CREATE TABLE senses (
    id TEXT PRIMARY KEY,
    lexical_entry_id TEXT NOT NULL,
    sense_index INTEGER NOT NULL,
    definition_text TEXT,
    domain_label TEXT,
    register_label TEXT,
    example_text TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (lexical_entry_id) REFERENCES lexical_entries(id)
);
```

`domain_label`:

- `general`,
- `science`,
- `medicine`,
- `computer_science`,
- `law`,
- `business`,
- `biology`,
- `mathematics`.

### 3.10 `translations`

```sql
CREATE TABLE translations (
    id TEXT PRIMARY KEY,
    sense_id TEXT NOT NULL,
    target_language_id TEXT NOT NULL,
    translation_text TEXT NOT NULL,
    explanation_text TEXT,
    confidence_label TEXT,
    source_label TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (sense_id) REFERENCES senses(id),
    FOREIGN KEY (target_language_id) REFERENCES languages(id)
);
```

`source_label` kann sein:

- `user`,
- `dictionary`,
- `ai_suggestion`,
- `manual_import`,
- `teacher`.

### 3.11 `learning_objects`

```sql
CREATE TABLE learning_objects (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    source_annotation_id TEXT,
    lexical_entry_id TEXT,
    learning_object_type TEXT NOT NULL,
    title TEXT NOT NULL,
    prompt_text TEXT,
    answer_text TEXT,
    context_text TEXT,
    explanation_text TEXT,
    difficulty_label TEXT,
    competency_area TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    is_archived INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY (source_annotation_id) REFERENCES annotations(id),
    FOREIGN KEY (lexical_entry_id) REFERENCES lexical_entries(id)
);
```

`competency_area`:

- `reading`,
- `listening`,
- `speaking`,
- `writing`,
- `grammar`,
- `vocabulary`,
- `metacognition`.

### 3.12 `review_cards`

```sql
CREATE TABLE review_cards (
    id TEXT PRIMARY KEY,
    learning_object_id TEXT NOT NULL,
    card_type TEXT NOT NULL,
    front_text TEXT NOT NULL,
    back_text TEXT NOT NULL,
    hint_text TEXT,
    example_text TEXT,
    is_active INTEGER NOT NULL DEFAULT 1,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (learning_object_id) REFERENCES learning_objects(id)
);
```

`card_type`:

- `recognition`,
- `production`,
- `cloze`,
- `definition_to_term`,
- `term_to_definition`,
- `sentence_translation`,
- `grammar_recognition`,
- `pronunciation_prompt`.

### 3.13 `review_states`

```sql
CREATE TABLE review_states (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    review_card_id TEXT NOT NULL,
    due_at TEXT NOT NULL,
    interval_days REAL NOT NULL DEFAULT 0,
    ease_factor REAL NOT NULL DEFAULT 2.5,
    repetition_count INTEGER NOT NULL DEFAULT 0,
    lapse_count INTEGER NOT NULL DEFAULT 0,
    last_reviewed_at TEXT,
    last_rating TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    UNIQUE (learning_profile_id, review_card_id),
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY (review_card_id) REFERENCES review_cards(id)
);
```

### 3.14 `review_logs`

```sql
CREATE TABLE review_logs (
    id TEXT PRIMARY KEY,
    review_state_id TEXT NOT NULL,
    reviewed_at TEXT NOT NULL,
    rating TEXT NOT NULL,
    response_time_ms INTEGER,
    previous_due_at TEXT,
    next_due_at TEXT NOT NULL,
    previous_interval_days REAL,
    next_interval_days REAL NOT NULL,
    note TEXT,
    FOREIGN KEY (review_state_id) REFERENCES review_states(id)
);
```

`rating`:

- `again`,
- `hard`,
- `good`,
- `easy`.

### 3.15 `learning_sessions`

```sql
CREATE TABLE learning_sessions (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    session_type TEXT NOT NULL,
    started_at TEXT NOT NULL,
    ended_at TEXT,
    duration_seconds INTEGER,
    summary_text TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id)
);
```

### 3.16 `learning_journal_entries`

```sql
CREATE TABLE learning_journal_entries (
    id TEXT PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    content_item_id TEXT,
    session_id TEXT,
    title TEXT NOT NULL,
    body TEXT NOT NULL,
    mood_label TEXT,
    difficulty_label TEXT,
    strategy_label TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY (learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY (content_item_id) REFERENCES content_items(id),
    FOREIGN KEY (session_id) REFERENCES learning_sessions(id)
);
```

### 3.17 `tags` und Zuordnungstabellen

Tags sollten generisch modelliert werden:

```sql
CREATE TABLE tags (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL UNIQUE,
    color_label TEXT,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
```

Beispiel-Zuordnungstabellen:

```sql
CREATE TABLE content_item_tags (
    content_item_id TEXT NOT NULL,
    tag_id TEXT NOT NULL,
    PRIMARY KEY (content_item_id, tag_id),
    FOREIGN KEY (content_item_id) REFERENCES content_items(id),
    FOREIGN KEY (tag_id) REFERENCES tags(id)
);

CREATE TABLE learning_object_tags (
    learning_object_id TEXT NOT NULL,
    tag_id TEXT NOT NULL,
    PRIMARY KEY (learning_object_id, tag_id),
    FOREIGN KEY (learning_object_id) REFERENCES learning_objects(id),
    FOREIGN KEY (tag_id) REFERENCES tags(id)
);
```

## 4. Indizes

Wichtige Indizes:

```sql
CREATE INDEX idx_content_items_profile ON content_items(learning_profile_id);
CREATE INDEX idx_text_segments_content ON text_segments(content_item_id, segment_index);
CREATE INDEX idx_annotations_segment ON annotations(text_segment_id);
CREATE INDEX idx_annotations_lexical_entry ON annotations(lexical_entry_id);
CREATE INDEX idx_lexical_entries_language_text ON lexical_entries(language_id, normalized_text);
CREATE INDEX idx_review_states_due ON review_states(learning_profile_id, due_at);
CREATE INDEX idx_review_logs_reviewed_at ON review_logs(reviewed_at);
```

## 5. Full-Text-Search

Für V1 kann normale Suche genügen. Für V1.1 oder V2 ist SQLite FTS5 sinnvoll:

```sql
CREATE VIRTUAL TABLE content_segments_fts USING fts5(
    text,
    content_item_id UNINDEXED,
    text_segment_id UNINDEXED
);
```

Wichtig: Für Sprachen ohne Leerzeichen, z. B. Chinesisch oder Japanisch, reicht der Standard-Tokenizer nicht. Das sollte dokumentiert, aber nicht sofort gelöst werden.

## 6. Risiken

| Risiko | Gegenmaßnahme |
|---|---|
| Zu einfaches Vokabelmodell | Lexical Entry, Sense, Translation und Learning Object trennen |
| Mehrsprachigkeit wird zu spät berücksichtigt | Sprachen von Anfang an als Daten modellieren |
| SRS-Daten verlieren Historie | `review_logs` immer speichern |
| Importierte Texte ändern sich | Content Items als Momentaufnahme speichern |
| Annotationen brechen bei Textänderung | V1: importierte Texte nicht still verändern |
| Datenbankmigrationen zerstören Nutzerdaten | Migrationsstrategie und Backup vor Migration |
| Suche funktioniert schlecht für CJK-Sprachen | Tokenizer-Thema als spätere technische Aufgabe dokumentieren |

## 7. V1-Minimalschema

Für einen wirklich kleinen ersten Meilenstein könnten folgende Tabellen genügen:

- `app_metadata`
- `languages`
- `learning_profiles`
- `content_items`
- `text_segments`
- `annotations`
- `learning_objects`
- `review_cards`
- `review_states`
- `review_logs`
- `learning_journal_entries`
- `tags`

`lexical_entries`, `senses`, `translations` und `word_forms` sollten dennoch früh eingeplant werden, weil sie die spätere Mehrsprachigkeit stark beeinflussen. Wenn sie nicht in Milestone 1 implementiert werden, sollte die Architektur trotzdem darauf vorbereitet sein.

---

## Änderungsverlauf

| Version | Datum | Änderung |
|---:|---|---|
| 0.1 | 2026-05-27 | Erstfassung des ergänzenden Dokumentationspakets |
