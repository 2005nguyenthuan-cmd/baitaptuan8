using BookAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:9999");

builder.Services.AddControllers();
builder.Services.AddDbContext<BookDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BookDb")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

var imageDirectory = Path.Combine(app.Environment.ContentRootPath, "Content", "ImageBooks");
Directory.CreateDirectory(imageDirectory);

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BookDbContext>();
    await DbInitializer.SeedAsync(dbContext);
}

app.UseRouting();
app.UseCors("AllowAll");
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imageDirectory),
    RequestPath = "/Content/ImageBooks"
});

app.MapGet("/", () => Results.Ok(new
{
    name = "BookAPI",
    status = "running",
    baseUrl = "http://localhost:9999",
    endpoints = new[]
    {
        "GET    /api/categories",
        "GET    /api/books/search?keyword=&categoryId=",
        "GET    /api/books/{id}",
        "POST   /api/books",
        "PUT    /api/books/{id}",
        "DELETE /api/books/{id}"
    }
}));

app.MapControllers();

app.Run();
