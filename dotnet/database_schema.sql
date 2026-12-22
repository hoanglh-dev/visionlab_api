-- Tạo database
CREATE DATABASE IF NOT EXISTS lab_management;
USE lab_management;

-- Bảng Member chung cho tất cả các loại thành viên
CREATE TABLE Member (
    Id CHAR(36) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    ResearchInterests TEXT,
    ProfileImageUrl VARCHAR(255),
    MemberType ENUM('Student', 'Faculty', 'Alumni') NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP
);

-- Bảng Student - lưu thông tin sinh viên (PostDoc, Ph.D, M.S)
CREATE TABLE Student (
    Id CHAR(36) PRIMARY KEY,
    StudentType ENUM('PostDoc', 'Ph.D. Courses', 'M.S. Courses') NOT NULL,
    Education TEXT,  -- Lưu thông tin về học vấn (B.S, M.S, Ph.D)
    CurrentUniversity VARCHAR(100),
    Department VARCHAR(100),
    FOREIGN KEY (Id) REFERENCES Member(Id) ON DELETE CASCADE
);

-- Bảng Faculty - lưu thông tin giảng viên
CREATE TABLE Faculty (
    Id CHAR(36) PRIMARY KEY,
    Title VARCHAR(50),  -- Professor, Ph.D, etc.
    Department VARCHAR(100),
    University VARCHAR(100),
    Address TEXT,
    Phone VARCHAR(50),
    Fax VARCHAR(50),
    ScholarProfileUrl VARCHAR(255),  -- Google Scholar profile link
    FOREIGN KEY (Id) REFERENCES Member(Id) ON DELETE CASCADE
);

-- Bảng Alumni - lưu thông tin cựu sinh viên
CREATE TABLE Alumni (
    Id CHAR(36) PRIMARY KEY,
    GraduationType VARCHAR(50), -- Ph.D, M.S., etc.
    GraduationDate DATE,
    CurrentAffiliation VARCHAR(100), -- Công ty/tổ chức hiện tại
    Education TEXT,
    FOREIGN KEY (Id) REFERENCES Member(Id) ON DELETE CASCADE
);

-- Bảng News - lưu thông tin tin tức
CREATE TABLE News (
    Id CHAR(36) PRIMARY KEY,
    Title VARCHAR(200) NOT NULL,
    Content TEXT NOT NULL,
    ShortDescription TEXT,
    AuthorId CHAR(36),
    AuthorName VARCHAR(100), -- Có thể là "webmaster" hoặc tên người đăng
    PublishedDate DATETIME NOT NULL,
    Category VARCHAR(50) DEFAULT 'Uncategorized',
    EventDate DATE, -- Ngày diễn ra sự kiện (nếu có)
    EventLocation VARCHAR(200), -- Địa điểm sự kiện (nếu có)
    ImageUrl VARCHAR(255),
    CommentsCount INT DEFAULT 0,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (AuthorId) REFERENCES Member(Id) ON DELETE SET NULL
);

-- Bảng PublicationType - các loại công bố khoa học
CREATE TABLE PublicationType (
    Id CHAR(36) PRIMARY KEY,
    TypeName VARCHAR(50) NOT NULL, -- 'International', 'Domestic'
    Description TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP
);

-- Bảng Publication - lưu thông tin các bài báo/công bố khoa học
CREATE TABLE Publication (
    Id CHAR(36) PRIMARY KEY,
    Code VARCHAR(20), -- [C291], [136] etc.
    Title VARCHAR(300) NOT NULL,
    Authors TEXT NOT NULL, -- Danh sách tác giả
    Conference VARCHAR(200), -- Hội nghị công bố (CVPR, etc.)
    ConferenceFullName VARCHAR(300), -- Computer Vision and Pattern Recognition
    ConferenceYear INT,
    PublicationTypeId CHAR(36) NOT NULL, -- International/Domestic
    PublishedDate DATE,
    Abstract TEXT,
    PaperUrl VARCHAR(255),
    CodeUrl VARCHAR(255), -- Link to code/github
    NewsId CHAR(36), -- Liên kết với tin tức (nếu có)
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (PublicationTypeId) REFERENCES PublicationType(Id) ON DELETE RESTRICT,
    FOREIGN KEY (NewsId) REFERENCES News(Id) ON DELETE SET NULL
);

-- Bảng PublicationAuthorRelation - quan hệ nhiều-nhiều giữa Publication và Member
CREATE TABLE PublicationAuthorRelation (
    PublicationId CHAR(36) NOT NULL,
    MemberId CHAR(36) NOT NULL,
    AuthorOrder INT NOT NULL, -- Thứ tự tác giả
    IsCorrespondingAuthor BOOLEAN DEFAULT FALSE,
    IsEqualContribution BOOLEAN DEFAULT FALSE, -- Đánh dấu tác giả có đóng góp như nhau (*)
    PRIMARY KEY (PublicationId, MemberId),
    FOREIGN KEY (PublicationId) REFERENCES Publication(Id) ON DELETE CASCADE,
    FOREIGN KEY (MemberId) REFERENCES Member(Id) ON DELETE CASCADE
);

-- Bảng NewsCategory - lưu thông tin các danh mục tin tức
CREATE TABLE NewsCategory (
    Id CHAR(36) PRIMARY KEY,
    Name VARCHAR(50) NOT NULL,
    Slug VARCHAR(50) NOT NULL,
    Description TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP
);

-- Bảng NewsCategoryRelation - quan hệ nhiều-nhiều giữa News và Category
CREATE TABLE NewsCategoryRelation (
    NewsId CHAR(36) NOT NULL,
    CategoryId CHAR(36) NOT NULL,
    PRIMARY KEY (NewsId, CategoryId),
    FOREIGN KEY (NewsId) REFERENCES News(Id) ON DELETE CASCADE,
    FOREIGN KEY (CategoryId) REFERENCES NewsCategory(Id) ON DELETE CASCADE
);

-- Bảng NewsComment - lưu thông tin bình luận tin tức
CREATE TABLE NewsComment (
    Id CHAR(36) PRIMARY KEY,
    NewsId CHAR(36) NOT NULL,
    AuthorName VARCHAR(100) NOT NULL,
    AuthorEmail VARCHAR(100),
    Content TEXT NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (NewsId) REFERENCES News(Id) ON DELETE CASCADE
);

-- Bảng PublicationKeyword - lưu trữ từ khóa nghiên cứu
CREATE TABLE PublicationKeyword (
    Id CHAR(36) PRIMARY KEY,
    KeywordName VARCHAR(100) NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Bảng PublicationKeywordRelation - quan hệ nhiều-nhiều giữa Publication và Keyword
CREATE TABLE PublicationKeywordRelation (
    PublicationId CHAR(36) NOT NULL,
    KeywordId CHAR(36) NOT NULL,
    PRIMARY KEY (PublicationId, KeywordId),
    FOREIGN KEY (PublicationId) REFERENCES Publication(Id) ON DELETE CASCADE,
    FOREIGN KEY (KeywordId) REFERENCES PublicationKeyword(Id) ON DELETE CASCADE
);

-- Index cho các trường tìm kiếm thường xuyên
CREATE INDEX idx_member_type ON Member(MemberType);
CREATE INDEX idx_student_type ON Student(StudentType);
CREATE INDEX idx_alumni_graduation ON Alumni(GraduationDate);
CREATE INDEX idx_news_date ON News(PublishedDate);
CREATE INDEX idx_news_category ON News(Category);
CREATE INDEX idx_publication_conference ON Publication(Conference, ConferenceYear);
CREATE INDEX idx_publication_type ON Publication(PublicationTypeId);
CREATE INDEX idx_publication_year ON Publication(ConferenceYear);
CREATE INDEX idx_publication_code ON Publication(Code);

-- Dữ liệu mẫu cho PublicationType
INSERT INTO PublicationType (Id, TypeName, Description) 
VALUES 
(UUID(), 'International', 'International conference and journal publications'),
(UUID(), 'Domestic', 'Domestic conference and journal publications in Korean language'); 