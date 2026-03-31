IF DB_ID(N'QUANLYSACH') IS NULL
BEGIN
    CREATE DATABASE [QUANLYSACH];
END
GO

USE [QUANLYSACH];
GO

IF OBJECT_ID(N'dbo.[category]', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[category]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(120) NOT NULL,
        [Description] NVARCHAR(500) NULL
    );

    CREATE UNIQUE INDEX IX_category_Name ON dbo.[category]([Name]);
END
GO

IF OBJECT_ID(N'dbo.[book]', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[book]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Title] NVARCHAR(200) NOT NULL,
        [Author] NVARCHAR(120) NOT NULL,
        [Price] DECIMAL(18, 2) NOT NULL CONSTRAINT DF_book_Price DEFAULT(0),
        [PublishedYear] INT NOT NULL,
        [Quantity] INT NOT NULL CONSTRAINT DF_book_Quantity DEFAULT(0),
        [Description] NVARCHAR(1000) NULL,
        [ImagePath] NVARCHAR(260) NULL,
        [CategoryId] INT NOT NULL
    );

    ALTER TABLE dbo.[book]
    ADD CONSTRAINT FK_book_category_CategoryId
    FOREIGN KEY ([CategoryId]) REFERENCES dbo.[category]([Id]);

    CREATE INDEX IX_book_CategoryId ON dbo.[book]([CategoryId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.[category])
BEGIN
    INSERT INTO dbo.[category] ([Name], [Description])
    VALUES
        (N'Khoa hoc may tinh', N'Sach lap trinh va cong nghe.'),
        (N'Kinh te', N'Sach quan tri va kinh doanh.'),
        (N'Van hoc', N'Tieu thuyet va tac pham van hoc.');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.[book])
BEGIN
    DECLARE @ComputerScienceId INT = (SELECT TOP 1 [Id] FROM dbo.[category] WHERE [Name] = N'Khoa hoc may tinh');
    DECLARE @EconomicsId INT = (SELECT TOP 1 [Id] FROM dbo.[category] WHERE [Name] = N'Kinh te');
    DECLARE @LiteratureId INT = (SELECT TOP 1 [Id] FROM dbo.[category] WHERE [Name] = N'Van hoc');

    INSERT INTO dbo.[book] ([Title], [Author], [Price], [PublishedYear], [Quantity], [Description], [ImagePath], [CategoryId])
    VALUES
        (N'Clean Code', N'Robert C. Martin', 180000, 2008, 8, N'Sach huong dan viet ma nguon sach va de bao tri.', NULL, @ComputerScienceId),
        (N'Cha Giau Cha Ngheo', N'Robert T. Kiyosaki', 120000, 2017, 12, N'Sach nhap mon ve tu duy tai chinh ca nhan.', NULL, @EconomicsId),
        (N'Nha Gia Kim', N'Paulo Coelho', 95000, 2013, 15, N'Tieu thuyet noi tieng ve hanh trinh tim kho bau.', NULL, @LiteratureId);
END
GO
