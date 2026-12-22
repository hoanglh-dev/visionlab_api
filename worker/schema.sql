PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS "Account" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "email" TEXT,
  "Password" BLOB,
  "Salt" BLOB,
  "Name" TEXT,
  "Role" TEXT,
  "TokenVersion" INTEGER NOT NULL DEFAULT 0
);

CREATE UNIQUE INDEX IF NOT EXISTS "idx_account_email" ON "Account" (lower("email"));

CREATE TABLE IF NOT EXISTS "LoginAttempt" (
  "Key" TEXT PRIMARY KEY NOT NULL,
  "Count" INTEGER NOT NULL DEFAULT 0,
  "WindowStart" INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS "Member" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "FullName" TEXT NOT NULL,
  "Email" TEXT,
  "ResearchInterests" TEXT,
  "ProfileImageUrl" TEXT,
  "MemberType" TEXT NOT NULL CHECK ("MemberType" IN ('Student','Faculty','Alumni','Other')),
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP,
  "UpdatedAt" TEXT,
  "Slug" TEXT UNIQUE
);
CREATE INDEX IF NOT EXISTS "idx_member_type" ON "Member" ("MemberType");
CREATE INDEX IF NOT EXISTS "idx_member_slug" ON "Member" ("Slug");

CREATE TABLE IF NOT EXISTS "Faculty" (
  "Id" TEXT PRIMARY KEY NOT NULL REFERENCES "Member" ("Id") ON DELETE CASCADE,
  "Title" TEXT,
  "Department" TEXT,
  "University" TEXT,
  "Address" TEXT,
  "Phone" TEXT,
  "Fax" TEXT,
  "ScholarProfileUrl" TEXT
);

CREATE TABLE IF NOT EXISTS "Student" (
  "Id" TEXT PRIMARY KEY NOT NULL REFERENCES "Member" ("Id") ON DELETE CASCADE,
  "StudentType" TEXT NOT NULL CHECK ("StudentType" IN ('PostDoc','Ph.D. Courses','M.S. Courses','Bachelor Courses')),
  "Education" TEXT,
  "CurrentUniversity" TEXT,
  "Department" TEXT
);
CREATE INDEX IF NOT EXISTS "idx_student_type" ON "Student" ("StudentType");

CREATE TABLE IF NOT EXISTS "Alumni" (
  "Id" TEXT PRIMARY KEY NOT NULL REFERENCES "Member" ("Id") ON DELETE CASCADE,
  "GraduationType" TEXT,
  "GraduationDate" TEXT,
  "CurrentAffiliation" TEXT,
  "Education" TEXT
);
CREATE INDEX IF NOT EXISTS "idx_alumni_graduation" ON "Alumni" ("GraduationDate");

CREATE TABLE IF NOT EXISTS "NewsCategory" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "Name" TEXT NOT NULL,
  "Slug" TEXT NOT NULL,
  "Description" TEXT,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP,
  "UpdatedAt" TEXT
);
CREATE INDEX IF NOT EXISTS "idx_news_category_slug" ON "NewsCategory" ("Slug");

CREATE TABLE IF NOT EXISTS "News" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "Title" TEXT NOT NULL,
  "Content" TEXT NOT NULL,
  "ShortDescription" TEXT,
  "AuthorId" TEXT REFERENCES "Member" ("Id") ON DELETE SET NULL,
  "AuthorName" TEXT,
  "PublishedDate" TEXT NOT NULL,
  "Category" TEXT DEFAULT 'Uncategorized',
  "EventDate" TEXT,
  "EventLocation" TEXT,
  "ImageUrl" TEXT,
  "CommentsCount" INTEGER DEFAULT 0,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP,
  "UpdatedAt" TEXT,
  "Slug" TEXT UNIQUE
);
CREATE INDEX IF NOT EXISTS "idx_news_date" ON "News" ("PublishedDate");
CREATE INDEX IF NOT EXISTS "idx_news_category" ON "News" ("Category");
CREATE INDEX IF NOT EXISTS "idx_news_author" ON "News" ("AuthorId");
CREATE INDEX IF NOT EXISTS "idx_news_slug" ON "News" ("Slug");

CREATE TABLE IF NOT EXISTS "NewsCategoryRelation" (
  "NewsId" TEXT NOT NULL REFERENCES "News" ("Id") ON DELETE CASCADE,
  "CategoryId" TEXT NOT NULL REFERENCES "NewsCategory" ("Id") ON DELETE CASCADE,
  PRIMARY KEY ("NewsId", "CategoryId")
);
CREATE INDEX IF NOT EXISTS "idx_news_category_relation_category" ON "NewsCategoryRelation" ("CategoryId");

CREATE TABLE IF NOT EXISTS "Product" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "Title" TEXT,
  "ProductUrl" TEXT,
  "Description" TEXT,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP,
  "Slug" TEXT UNIQUE
);

CREATE TABLE IF NOT EXISTS "PublicationType" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "TypeName" TEXT NOT NULL,
  "Description" TEXT,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP,
  "UpdatedAt" TEXT
);

CREATE TABLE IF NOT EXISTS "Publication" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "Code" TEXT,
  "Doi" TEXT,
  "Title" TEXT NOT NULL,
  "Authors" TEXT NOT NULL,
  "Conference" TEXT,
  "ConferenceFullName" TEXT,
  "ConferenceYear" INTEGER,
  "PublicationTypeId" TEXT NOT NULL REFERENCES "PublicationType" ("Id"),
  "PublishedDate" TEXT,
  "Abstract" TEXT,
  "PaperUrl" TEXT,
  "CodeUrl" TEXT,
  "NewsId" TEXT REFERENCES "News" ("Id") ON DELETE SET NULL,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP,
  "UpdatedAt" TEXT,
  "Slug" TEXT UNIQUE
);
CREATE INDEX IF NOT EXISTS "idx_publication_conference" ON "Publication" ("Conference", "ConferenceYear");
CREATE INDEX IF NOT EXISTS "idx_publication_type" ON "Publication" ("PublicationTypeId");
CREATE INDEX IF NOT EXISTS "idx_publication_year" ON "Publication" ("ConferenceYear");
CREATE INDEX IF NOT EXISTS "idx_publication_code" ON "Publication" ("Code");
CREATE INDEX IF NOT EXISTS "idx_publication_slug" ON "Publication" ("Slug");

CREATE TABLE IF NOT EXISTS "PublicationAuthorRelation" (
  "PublicationId" TEXT NOT NULL REFERENCES "Publication" ("Id") ON DELETE CASCADE,
  "MemberId" TEXT NOT NULL REFERENCES "Member" ("Id") ON DELETE CASCADE,
  "AuthorOrder" INTEGER NOT NULL,
  "IsCorrespondingAuthor" INTEGER DEFAULT 0,
  "IsEqualContribution" INTEGER DEFAULT 0,
  PRIMARY KEY ("PublicationId", "MemberId")
);
CREATE INDEX IF NOT EXISTS "idx_pub_author_member" ON "PublicationAuthorRelation" ("MemberId");

CREATE TABLE IF NOT EXISTS "PublicationKeyword" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "KeywordName" TEXT NOT NULL,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS "PublicationKeywordRelation" (
  "PublicationId" TEXT NOT NULL REFERENCES "Publication" ("Id") ON DELETE CASCADE,
  "KeywordId" TEXT NOT NULL REFERENCES "PublicationKeyword" ("Id") ON DELETE CASCADE,
  PRIMARY KEY ("PublicationId", "KeywordId")
);
CREATE INDEX IF NOT EXISTS "idx_pub_keyword_keyword" ON "PublicationKeywordRelation" ("KeywordId");

CREATE TABLE IF NOT EXISTS "Comments" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "NewsId" TEXT NOT NULL REFERENCES "News" ("Id") ON DELETE CASCADE,
  "AuthorName" TEXT,
  "Content" TEXT NOT NULL,
  "Token" TEXT,
  "IsDeleted" INTEGER DEFAULT 0,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX IF NOT EXISTS "idx_comments_news" ON "Comments" ("NewsId");

CREATE TABLE IF NOT EXISTS "Replies" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "CommentId" TEXT NOT NULL REFERENCES "Comments" ("Id") ON DELETE CASCADE,
  "AuthorName" TEXT,
  "Content" TEXT NOT NULL,
  "Token" TEXT,
  "IsDeleted" INTEGER DEFAULT 0,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX IF NOT EXISTS "idx_replies_comment" ON "Replies" ("CommentId");

CREATE TABLE IF NOT EXISTS "Reactions" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "NewsId" TEXT NOT NULL REFERENCES "News" ("Id") ON DELETE CASCADE,
  "ReactionType" TEXT NOT NULL,
  "Token" TEXT,
  "IsDeleted" INTEGER DEFAULT 0,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX IF NOT EXISTS "idx_reactions_news" ON "Reactions" ("NewsId");

CREATE TABLE IF NOT EXISTS "CommentReactions" (
  "Id" TEXT PRIMARY KEY NOT NULL,
  "CommentId" TEXT NOT NULL REFERENCES "Comments" ("Id") ON DELETE CASCADE,
  "ReactionType" TEXT NOT NULL,
  "Token" TEXT,
  "IsDeleted" INTEGER DEFAULT 0,
  "CreatedAt" TEXT DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX IF NOT EXISTS "idx_comment_reactions_comment" ON "CommentReactions" ("CommentId");
