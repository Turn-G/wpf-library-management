USE LibraryManagementDb;
GO

IF OBJECT_ID(N'dbo.Readers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Readers (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        CardCode    NVARCHAR(32)  NOT NULL UNIQUE,
        FullName    NVARCHAR(150) NOT NULL,
        Phone       NVARCHAR(20)  NULL,
        Email       NVARCHAR(150) NULL,
        IsActive    BIT           NOT NULL DEFAULT 1
    );
END
GO

IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Loans (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        BookId      INT           NOT NULL FOREIGN KEY REFERENCES dbo.Books(Id),
        ReaderId    INT           NOT NULL FOREIGN KEY REFERENCES dbo.Readers(Id),
        LoanDate    DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
        DueDate     DATETIME2     NOT NULL,
        ReturnDate  DATETIME2     NULL,
        Status      NVARCHAR(20)  NOT NULL DEFAULT N'Borrowing' -- Borrowing | Returned
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Readers)
BEGIN
    INSERT INTO dbo.Readers (CardCode, FullName, Phone, Email)
    VALUES
        (N'DG-001', N'Nguyễn Văn An', N'0901234567', N'an.nguyen@example.com'),
        (N'DG-002', N'Trần Thị Bình', N'0912345678', N'binh.tran@example.com');
END
GO