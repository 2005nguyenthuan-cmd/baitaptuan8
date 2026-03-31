using System.ComponentModel.DataAnnotations;

namespace BookAPI.Models;

public sealed class Book
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Author { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(1000, 3000)]
    public int PublishedYear { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(260)]
    public string? ImagePath { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
