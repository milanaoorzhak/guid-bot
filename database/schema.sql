CREATE TABLE IF NOT EXISTS "GuideUser"
(
    "Id" UUID PRIMARY KEY,
    "TelegramUserId" BIGINT NOT NULL,
    "TelegramUserName" VARCHAR(255) NOT NULL,
    "Role" INT NOT NULL,
    "RegisteredAt" TIMESTAMP NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_GuideUser_TelegramUserId"
    ON "GuideUser" ("TelegramUserId");

CREATE TABLE IF NOT EXISTS "AttractionCategory"
(
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(255) NOT NULL,
    "Description" TEXT NOT NULL,
    "SortOrder" INT NOT NULL
);

CREATE TABLE IF NOT EXISTS "Attraction"
(
    "Id" UUID PRIMARY KEY,
    "CategoryId" UUID NOT NULL REFERENCES "AttractionCategory" ("Id") ON DELETE CASCADE,
    "Name" VARCHAR(255) NOT NULL,
    "ShortDescription" TEXT NOT NULL,
    "FullDescription" TEXT NOT NULL,
    "Address" VARCHAR(255) NOT NULL,
    "PhotoUrl" TEXT NOT NULL,
    "MapUrl" TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS "IX_Attraction_CategoryId"
    ON "Attraction" ("CategoryId");

CREATE TABLE IF NOT EXISTS "CityInfo"
(
    "Id" INT PRIMARY KEY,
    "Title" VARCHAR(255) NOT NULL,
    "Description" TEXT NOT NULL,
    "MapUrl" TEXT NOT NULL
);
