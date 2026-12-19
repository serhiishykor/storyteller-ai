CREATE TABLE IF NOT EXISTS "User" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" varchar(100) NOT NULL,
    "Email" varchar(320) NOT NULL,
    "PasswordHash" text NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_User_Email" ON "User" ("Email");

CREATE TABLE IF NOT EXISTS "Child" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "ParentId" uuid NOT NULL,
    "Name" varchar(100) NOT NULL,
    "Gender" integer NOT NULL,
    "Birthday" date NOT NULL,
    "FavoriteTopics" text NOT NULL,
    "FavoriteCharacters" text NOT NULL,
    CONSTRAINT "FK_Child_User_ParentId" FOREIGN KEY ("ParentId")
        REFERENCES "User" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_Child_ParentId" ON "Child" ("ParentId");

CREATE TABLE IF NOT EXISTS "StoryCharacter" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "OwnerId" uuid NOT NULL,
    "Name" varchar(100) NOT NULL,
    "Type" varchar(100) NOT NULL,
    "Icon" varchar(32) NOT NULL,
    "Description" varchar(2000) NOT NULL,
    "DescriptionEmbedding" vector(768) NULL,
    CONSTRAINT "FK_StoryCharacter_User_OwnerId" FOREIGN KEY ("OwnerId")
        REFERENCES "User" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_StoryCharacter_OwnerId" ON "StoryCharacter" ("OwnerId");

CREATE TABLE IF NOT EXISTS "Story" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "OwnerId" uuid NOT NULL,
    "ChildId" uuid NOT NULL,
    "Name" varchar(160) NOT NULL,
    "Description" varchar(4000) NOT NULL,
    "CharacterIds" text NOT NULL,
    "DescriptionEmbedding" vector(768) NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    CONSTRAINT "FK_Story_User_OwnerId" FOREIGN KEY ("OwnerId")
        REFERENCES "User" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_Story_Child_ChildId" FOREIGN KEY ("ChildId")
        REFERENCES "Child" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_Story_OwnerId" ON "Story" ("OwnerId");
CREATE INDEX IF NOT EXISTS "IX_Story_ChildId" ON "Story" ("ChildId");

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

CREATE TABLE IF NOT EXISTS "Conversation" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "UserId" integer NOT NULL,
    "Title" text NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL
);

CREATE TABLE IF NOT EXISTS "Message" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "ConversationId" uuid NOT NULL,
    "Role" integer NOT NULL,
    "Content" text NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "IsCompleted" boolean NOT NULL,
    CONSTRAINT "FK_Message_Conversation_ConversationId" FOREIGN KEY ("ConversationId")
        REFERENCES "Conversation" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_Message_ConversationId" ON "Message" ("ConversationId");
CREATE INDEX IF NOT EXISTS "IX_Message_CreatedAtUtc" ON "Message" ("CreatedAtUtc");
