namespace Sasd.LanguageLearning.Infrastructure.Persistence;

/// <summary>
/// Contains the initial SQLite schema.
/// </summary>
public static class SqliteSchema
{
    /// <summary>
    /// SQL script for creating all Milestone 1 tables.
    /// </summary>
    public const string CreateSchemaSql = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS schema_versions (
    version INTEGER NOT NULL PRIMARY KEY,
    applied_at TEXT NOT NULL
);

INSERT OR IGNORE INTO schema_versions(version, applied_at)
VALUES (1, datetime('now'));

CREATE TABLE IF NOT EXISTS languages (
    id TEXT NOT NULL PRIMARY KEY,
    iso_code TEXT NOT NULL UNIQUE,
    display_name TEXT NOT NULL,
    native_name TEXT NOT NULL,
    is_right_to_left INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS learning_profiles (
    id TEXT NOT NULL PRIMARY KEY,
    name TEXT NOT NULL,
    source_language_id TEXT NOT NULL,
    target_language_id TEXT NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(source_language_id) REFERENCES languages(id),
    FOREIGN KEY(target_language_id) REFERENCES languages(id)
);

CREATE TABLE IF NOT EXISTS source_documents (
    id TEXT NOT NULL PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    title TEXT NOT NULL,
    content TEXT NOT NULL,
    source_type TEXT NOT NULL,
    source_reference TEXT NOT NULL DEFAULT '',
    imported_at TEXT NOT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(learning_profile_id) REFERENCES learning_profiles(id)
);

CREATE TABLE IF NOT EXISTS text_segments (
    id TEXT NOT NULL PRIMARY KEY,
    source_document_id TEXT NOT NULL,
    segment_index INTEGER NOT NULL,
    text TEXT NOT NULL,
    kind INTEGER NOT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(source_document_id) REFERENCES source_documents(id),
    UNIQUE(source_document_id, segment_index)
);

CREATE TABLE IF NOT EXISTS annotations (
    id TEXT NOT NULL PRIMARY KEY,
    text_segment_id TEXT NOT NULL,
    start_index INTEGER NOT NULL,
    length INTEGER NOT NULL,
    selected_text TEXT NOT NULL,
    type INTEGER NOT NULL,
    note TEXT NOT NULL DEFAULT '',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(text_segment_id) REFERENCES text_segments(id)
);

CREATE TABLE IF NOT EXISTS lexical_entries (
    id TEXT NOT NULL PRIMARY KEY,
    language_id TEXT NOT NULL,
    lemma TEXT NOT NULL,
    normalized_lemma TEXT NOT NULL,
    part_of_speech TEXT NOT NULL DEFAULT '',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(language_id) REFERENCES languages(id)
);

CREATE TABLE IF NOT EXISTS meanings (
    id TEXT NOT NULL PRIMARY KEY,
    lexical_entry_id TEXT NOT NULL,
    definition TEXT NOT NULL,
    domain TEXT NOT NULL DEFAULT '',
    example_sentence TEXT NOT NULL DEFAULT '',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(lexical_entry_id) REFERENCES lexical_entries(id)
);

CREATE TABLE IF NOT EXISTS translations (
    id TEXT NOT NULL PRIMARY KEY,
    meaning_id TEXT NOT NULL,
    target_language_id TEXT NOT NULL,
    text TEXT NOT NULL,
    note TEXT NOT NULL DEFAULT '',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(meaning_id) REFERENCES meanings(id),
    FOREIGN KEY(target_language_id) REFERENCES languages(id)
);

CREATE TABLE IF NOT EXISTS learning_items (
    id TEXT NOT NULL PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    annotation_id TEXT NULL,
    kind INTEGER NOT NULL,
    prompt TEXT NOT NULL,
    answer TEXT NOT NULL,
    context TEXT NOT NULL DEFAULT '',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(learning_profile_id) REFERENCES learning_profiles(id),
    FOREIGN KEY(annotation_id) REFERENCES annotations(id)
);

CREATE TABLE IF NOT EXISTS review_cards (
    id TEXT NOT NULL PRIMARY KEY,
    learning_item_id TEXT NOT NULL,
    kind INTEGER NOT NULL,
    front TEXT NOT NULL,
    back TEXT NOT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(learning_item_id) REFERENCES learning_items(id)
);

CREATE TABLE IF NOT EXISTS review_states (
    id TEXT NOT NULL PRIMARY KEY,
    review_card_id TEXT NOT NULL UNIQUE,
    due_at TEXT NOT NULL,
    interval_days INTEGER NOT NULL,
    ease_factor REAL NOT NULL,
    repetition_count INTEGER NOT NULL,
    lapse_count INTEGER NOT NULL,
    last_reviewed_at TEXT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(review_card_id) REFERENCES review_cards(id)
);

CREATE TABLE IF NOT EXISTS review_attempts (
    id TEXT NOT NULL PRIMARY KEY,
    review_card_id TEXT NOT NULL,
    rating INTEGER NOT NULL,
    reviewed_at TEXT NOT NULL,
    previous_due_at TEXT NOT NULL,
    new_due_at TEXT NOT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(review_card_id) REFERENCES review_cards(id)
);

CREATE TABLE IF NOT EXISTS learning_journal_entries (
    id TEXT NOT NULL PRIMARY KEY,
    learning_profile_id TEXT NOT NULL,
    title TEXT NOT NULL,
    body TEXT NOT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,
    FOREIGN KEY(learning_profile_id) REFERENCES learning_profiles(id)
);

CREATE INDEX IF NOT EXISTS ix_learning_profiles_source_language ON learning_profiles(source_language_id);
CREATE INDEX IF NOT EXISTS ix_source_documents_profile ON source_documents(learning_profile_id);
CREATE INDEX IF NOT EXISTS ix_text_segments_document ON text_segments(source_document_id);
CREATE INDEX IF NOT EXISTS ix_annotations_segment ON annotations(text_segment_id);
CREATE INDEX IF NOT EXISTS ix_lexical_entries_language_normalized ON lexical_entries(language_id, normalized_lemma);
CREATE INDEX IF NOT EXISTS ix_review_states_due_at ON review_states(due_at);
";
}
