IF DB_ID(N'LibraryManagementDb') IS NULL
    CREATE DATABASE LibraryManagementDb;
GO
USE LibraryManagementDb;
GO

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        Code            NVARCHAR(32)  NOT NULL UNIQUE,
        Title           NVARCHAR(200) NOT NULL,
        Author          NVARCHAR(150) NOT NULL,
        Category        NVARCHAR(100) NOT NULL,
        TotalCopies     INT           NOT NULL CHECK (TotalCopies >= 0),
        AvailableCopies INT           NOT NULL CHECK (AvailableCopies >= 0),
        IsDeleted       BIT           NOT NULL DEFAULT 0,
        CONSTRAINT CK_Books_Available_LE_Total CHECK (AvailableCopies <= TotalCopies)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Books)
BEGIN
    INSERT INTO dbo.Books (Code, Title, Author, Category, TotalCopies, AvailableCopies)
    VALUES
        (N'BK-001', N'Clean Code', N'Robert C. Martin', N'Software Engineering', 5, 5),
        (N'BK-002', N'CLR via C#', N'Jeffrey Richter', N'C# / .NET', 3, 1),
        (N'BK-003', N'Database System Concepts', N'Abraham Silberschatz', N'Database', 4, 0);
END
GO

SELECT * FROM Books