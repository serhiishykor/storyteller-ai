CREATE EXTENSION IF NOT EXISTS vector;
\i /docker-entrypoint-initdb.d/Tables/01-create-tables.sql
\i /docker-entrypoint-initdb.d/Tables/02-add-character-description-embedding.sql
\i /docker-entrypoint-initdb.d/Tables/03-migrate-story-content-to-chunks.sql
