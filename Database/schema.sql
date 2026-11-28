CREATE DATABASE YazilimMuhPortalDb;
GO
USE YazilimMuhPortalDb;
GO

-- 1. Duyuru Kategorileri Tablosu
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Slug NVARCHAR(100) NOT NULL UNIQUE,
    BadgeColor NVARCHAR(30) NOT NULL DEFAULT 'primary'
);

-- 2. Duyurular Tablosu
CREATE TABLE Announcements (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Summary NVARCHAR(500) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    ImageUrl NVARCHAR(300) NULL,
    CategoryId INT NOT NULL,
    IsImportant BIT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    PublishDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ExpiryDate DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Announcements_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);

-- 3. Akademik Etkinlikler ve Takvim Tablosu
CREATE TABLE AcademicEvents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    EventType NVARCHAR(50) NOT NULL, -- 'Sinav', 'Tatil', 'Etkinlik', 'Kayit'
    StartDate DATETIME2 NOT NULL,
    EndDate DATETIME2 NOT NULL,
    Location NVARCHAR(150) NULL,
    CONSTRAINT CK_Event_Dates CHECK (EndDate >= StartDate)
);

-- 4. Dersler / Müfredat Tablosu
CREATE TABLE Courses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL UNIQUE,
    Name NVARCHAR(150) NOT NULL,
    Semester INT NOT NULL CHECK (Semester BETWEEN 1 AND 8),
    Credits INT NOT NULL CHECK (Credits > 0),
    Ects INT NOT NULL CHECK (Ects > 0),
    Instructor NVARCHAR(150) NOT NULL,
    CourseType NVARCHAR(30) NOT NULL DEFAULT 'Zorunlu' -- 'Zorunlu' | 'Secmeli'
);

-- 5. Ýletiþim / Geri Bildirim Mesajlarý Tablosu
CREATE TABLE ContactMessages (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(120) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Subject NVARCHAR(200) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);