ALTER TABLE IF EXISTS "StoryCharacter"
    ADD COLUMN IF NOT EXISTS "DescriptionEmbedding" vector(768);

ALTER TABLE IF EXISTS "StoryCharacter"
    ALTER COLUMN "DescriptionEmbedding" TYPE vector(768) USING NULL;

ALTER TABLE IF EXISTS "Story"
    ADD COLUMN IF NOT EXISTS "DescriptionEmbedding" vector(768);

ALTER TABLE IF EXISTS "Story"
    ALTER COLUMN "DescriptionEmbedding" TYPE vector(768) USING NULL;
