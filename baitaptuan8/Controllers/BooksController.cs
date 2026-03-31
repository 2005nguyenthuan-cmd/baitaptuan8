using BookAPI.Contracts;
using BookAPI.Data;
using BookAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BooksController(BookDbContext context, IWebHostEnvironment environment) : ControllerBase
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"];

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<BookResponse>>> Search([FromQuery] string? keyword, [FromQuery] int? categoryId)
    {
        var books = await BuildSearchQuery(keyword, categoryId)
            .ToListAsync();

        return Ok(books.Select(MapBook));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponse>> GetById(int id)
    {
        var book = await context.Books
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (book is null)
        {
            return NotFound(new { message = $"Khong tim thay sach co id = {id}." });
        }

        return Ok(MapBook(book));
    }

    [HttpPost]
    public async Task<ActionResult<BookResponse>> Create([FromForm] BookUpsertRequest request)
    {
        if (!await context.Categories.AnyAsync(category => category.Id == request.CategoryId))
        {
            return BadRequest(new { message = "CategoryId khong hop le." });
        }

        var imagePathResult = await SaveImageAsync(request.ImageFile);
        if (imagePathResult.ErrorMessage is not null)
        {
            return BadRequest(new { message = imagePathResult.ErrorMessage });
        }

        var book = new Book
        {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Price = request.Price,
            PublishedYear = request.PublishedYear,
            Quantity = request.Quantity,
            Description = request.Description?.Trim(),
            CategoryId = request.CategoryId,
            ImagePath = imagePathResult.StoredFileName
        };

        context.Books.Add(book);
        await context.SaveChangesAsync();
        await context.Entry(book).Reference(item => item.Category).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, MapBook(book));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookResponse>> Update(int id, [FromForm] BookUpsertRequest request)
    {
        var book = await context.Books
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (book is null)
        {
            return NotFound(new { message = $"Khong tim thay sach co id = {id}." });
        }

        if (!await context.Categories.AnyAsync(category => category.Id == request.CategoryId))
        {
            return BadRequest(new { message = "CategoryId khong hop le." });
        }

        if (request.ImageFile is not null)
        {
            var imagePathResult = await SaveImageAsync(request.ImageFile);
            if (imagePathResult.ErrorMessage is not null)
            {
                return BadRequest(new { message = imagePathResult.ErrorMessage });
            }

            DeleteImage(book.ImagePath);
            book.ImagePath = imagePathResult.StoredFileName;
        }

        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Price = request.Price;
        book.PublishedYear = request.PublishedYear;
        book.Quantity = request.Quantity;
        book.Description = request.Description?.Trim();
        book.CategoryId = request.CategoryId;

        await context.SaveChangesAsync();
        await context.Entry(book).Reference(item => item.Category).LoadAsync();

        return Ok(MapBook(book));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await context.Books.FirstOrDefaultAsync(item => item.Id == id);

        if (book is null)
        {
            return NotFound(new { message = $"Khong tim thay sach co id = {id}." });
        }

        DeleteImage(book.ImagePath);
        context.Books.Remove(book);
        await context.SaveChangesAsync();

        return Ok(new { message = $"Da xoa sach co id = {id}." });
    }

    private IQueryable<Book> BuildSearchQuery(string? keyword, int? categoryId)
    {
        var query = context.Books
            .AsNoTracking()
            .Include(item => item.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var trimmedKeyword = keyword.Trim();
            var searchPattern = $"%{trimmedKeyword}%";
            query = query.Where(item =>
                EF.Functions.Like(item.Title, searchPattern) ||
                EF.Functions.Like(item.Author, searchPattern) ||
                EF.Functions.Like(item.Category!.Name, searchPattern));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(item => item.CategoryId == categoryId.Value);
        }

        return query.OrderBy(item => item.Title);
    }

    private BookResponse MapBook(Book book)
    {
        return new BookResponse
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            Quantity = book.Quantity,
            Description = book.Description,
            CategoryId = book.CategoryId,
            CategoryName = book.Category?.Name ?? string.Empty,
            ImagePath = book.ImagePath is null ? null : $"/Content/ImageBooks/{book.ImagePath}",
            ImageUrl = book.ImagePath is null ? null : $"{Request.Scheme}://{Request.Host}/Content/ImageBooks/{Uri.EscapeDataString(book.ImagePath)}"
        };
    }

    private async Task<ImageSaveResult> SaveImageAsync(IFormFile? imageFile)
    {
        if (imageFile is null || imageFile.Length == 0)
        {
            return new ImageSaveResult(null, null);
        }

        var extension = Path.GetExtension(imageFile.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            return new ImageSaveResult(null, "Chi chap nhan file anh co duoi jpg, jpeg, png, gif, bmp, webp.");
        }

        var storedFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var targetDirectory = Path.Combine(environment.ContentRootPath, "Content", "ImageBooks");
        Directory.CreateDirectory(targetDirectory);

        var filePath = Path.Combine(targetDirectory, storedFileName);
        await using var fileStream = System.IO.File.Create(filePath);
        await imageFile.CopyToAsync(fileStream);

        return new ImageSaveResult(storedFileName, null);
    }

    private void DeleteImage(string? storedFileName)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
        {
            return;
        }

        var filePath = Path.Combine(environment.ContentRootPath, "Content", "ImageBooks", storedFileName);
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }

    private sealed record ImageSaveResult(string? StoredFileName, string? ErrorMessage);
}
