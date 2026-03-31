namespace BookManagerWinForms.Models;

internal sealed class BookCreateModel
{
    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int PublishedYear { get; set; }

    public int Quantity { get; set; }

    public string? Description { get; set; }

    public int CategoryId { get; set; }

    public string? ImageFilePath { get; set; }
}
