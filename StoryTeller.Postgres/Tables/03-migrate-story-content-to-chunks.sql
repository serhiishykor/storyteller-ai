CREATE TABLE IF NOT EXISTS "StoryChunks" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "StoryId" uuid NOT NULL,
    "ChunkIndex" integer NOT NULL,
    "StartPosition" integer NOT NULL,
    "Content" text NOT NULL,
    "ContentEmbedding" vector(768) NULL,
    CONSTRAINT "FK_StoryChunks_Story_StoryId" FOREIGN KEY ("StoryId")
        REFERENCES "Story" ("Id") ON DELETE CASCADE
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_StoryChunks_StoryId_ChunkIndex" ON "StoryChunks" ("StoryId", "ChunkIndex");

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = current_schema()
          AND table_name = 'Story'
          AND column_name = 'Content'
    ) THEN
        EXECUTE $migrate$
            INSERT INTO "StoryChunks" ("Id", "StoryId", "ChunkIndex", "StartPosition", "Content")
            SELECT gen_random_uuid(), chunks."StoryId", chunks."ChunkIndex", chunks."StartPosition", chunks."Content"
            FROM (
                SELECT
                    stories."Id" AS "StoryId",
                    row_number() OVER (PARTITION BY stories."Id" ORDER BY positions."StartPosition")::integer - 1 AS "ChunkIndex",
                    positions."StartPosition",
                    substring(stories."Content" FROM positions."StartPosition" + 1 FOR 1000) AS "Content"
                FROM "Story" AS stories
                CROSS JOIN LATERAL generate_series(0, greatest(length(stories."Content") - 1, 0), 850) AS positions("StartPosition")
                WHERE stories."Content" <> ''
            ) AS chunks
            ON CONFLICT ("StoryId", "ChunkIndex") DO NOTHING
        $migrate$;

        ALTER TABLE "Story" DROP COLUMN "Content";
    END IF;
END; $$;
