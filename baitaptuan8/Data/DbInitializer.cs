using BookAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(BookDbContext context)
    {
        await EnsureSchemaAsync(context);

        if (!await context.Categories.AnyAsync())
        {
            var categories = new[]
            {
                new Category { Name = "Khoa hoc may tinh", Description = "Sach lap trinh va cong nghe." },
                new Category { Name = "Kinh te", Description = "Sach quan tri va kinh doanh." },
                new Category { Name = "Van hoc", Description = "Tieu thuyet va tac pham van hoc." }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        if (await context.Books.AnyAsync())
        {
            return;
        }

        var categoriesByName = await context.Categories
            .ToDictionaryAsync(category => category.Name);

        var books = new[]
        {
            new Book
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Price = 180000,
                PublishedYear = 2008,
                Quantity = 8,
                CategoryId = categoriesByName["Khoa hoc may tinh"].Id,
                Description = "Sach huong dan viet ma nguon sach va de bao tri."
            },
            new Book
            {
                Title = "Cha Giau Cha Ngheo",
                Author = "Robert T. Kiyosaki",
                Price = 120000,
                PublishedYear = 2017,
                Quantity = 12,
                CategoryId = categoriesByName["Kinh te"].Id,
                Description = "Sach nhap mon ve tu duy tai chinh ca nhan."
            },
            new Book
            {
                Title = "Nha Gia Kim",
                Author = "Paulo Coelho",
                Price = 95000,
                PublishedYear = 2013,
                Quantity = 15,
                CategoryId = categoriesByName["Van hoc"].Id,
                Description = "Tieu thuyet noi tieng ve hanh trinh tim kho bau."
            }
        };

        await context.Books.AddRangeAsync(books);
        await context.SaveChangesAsync();
    }

    private static async Task EnsureSchemaAsync(BookDbContext context)
    {
        const string createCategoryTableSql = """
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
            """;

        const string createBookTableSql = """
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
            """;

        await context.Database.ExecuteSqlRawAsync(createCategoryTableSql);
        await context.Database.ExecuteSqlRawAsync(createBookTableSql);
    }
}
