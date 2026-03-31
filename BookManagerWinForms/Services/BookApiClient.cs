using BookManagerWinForms.Models;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace BookManagerWinForms.Services;

internal sealed class BookApiClient : IDisposable
{
    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("http://localhost:9999/")
    };

    public async Task<List<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/categories", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<List<CategoryItem>>(cancellationToken: cancellationToken)
               ?? [];
    }

    public async Task<List<BookItem>> SearchBooksAsync(string? keyword, int? categoryId, CancellationToken cancellationToken = default)
    {
        var queryParts = new List<string>();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            queryParts.Add($"keyword={Uri.EscapeDataString(keyword.Trim())}");
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            queryParts.Add($"categoryId={categoryId.Value}");
        }

        var relativeUrl = "api/books/search";
        if (queryParts.Count > 0)
        {
            relativeUrl = $"{relativeUrl}?{string.Join("&", queryParts)}";
        }

        using var response = await _httpClient.GetAsync(relativeUrl, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<List<BookItem>>(cancellationToken: cancellationToken)
               ?? [];
    }

    public async Task AddBookAsync(BookCreateModel model, CancellationToken cancellationToken = default)
    {
        using var formData = CreateBookFormData(model, out var fileStream);

        try
        {
            using var response = await _httpClient.PostAsync("api/books", formData, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);
        }
        finally
        {
            fileStream?.Dispose();
        }
    }

    public async Task UpdateBookAsync(int id, BookCreateModel model, CancellationToken cancellationToken = default)
    {
        using var formData = CreateBookFormData(model, out var fileStream);

        try
        {
            using var response = await _httpClient.PutAsync($"api/books/{id}", formData, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);
        }
        finally
        {
            fileStream?.Dispose();
        }
    }

    public async Task DeleteBookAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"api/books/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static MultipartFormDataContent CreateBookFormData(BookCreateModel model, out FileStream? fileStream)
    {
        var formData = new MultipartFormDataContent();
        formData.Add(new StringContent(model.Title, Encoding.UTF8), "title");
        formData.Add(new StringContent(model.Author, Encoding.UTF8), "author");
        formData.Add(new StringContent(model.Price.ToString(CultureInfo.InvariantCulture)), "price");
        formData.Add(new StringContent(model.PublishedYear.ToString(CultureInfo.InvariantCulture)), "publishedYear");
        formData.Add(new StringContent(model.Quantity.ToString(CultureInfo.InvariantCulture)), "quantity");
        formData.Add(new StringContent(model.CategoryId.ToString(CultureInfo.InvariantCulture)), "categoryId");
        formData.Add(new StringContent(model.Description ?? string.Empty, Encoding.UTF8), "description");

        fileStream = null;
        if (!string.IsNullOrWhiteSpace(model.ImageFilePath))
        {
            fileStream = File.OpenRead(model.ImageFilePath);
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            formData.Add(fileContent, "imageFile", Path.GetFileName(model.ImageFilePath));
        }

        return formData;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new InvalidOperationException($"BookAPI tra ve loi {(int)response.StatusCode} ({response.ReasonPhrase}).");
        }

        throw new InvalidOperationException(body);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
