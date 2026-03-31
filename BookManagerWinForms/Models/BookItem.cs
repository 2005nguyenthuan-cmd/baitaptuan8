namespace BookManagerWinForms.Models;

internal sealed class BookItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int PublishedYear { get; set; }

    public int Quantity { get; set; }

    public string? Description { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public string? ImageUrl { get; set; }
}
