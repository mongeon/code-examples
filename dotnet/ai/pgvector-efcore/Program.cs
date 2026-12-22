using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OllamaSharp;
using Pgvector;
using Pgvector.EntityFrameworkCore;

var connectionString = Environment.GetEnvironmentVariable("BLOG_DB")
    ?? "Host=localhost;Database=blog;Username=postgres;Password=postgres";

IEmbeddingGenerator<string, Embedding<float>> generator =
    new OllamaApiClient(new Uri("http://localhost:11434"), "embeddinggemma");

await using var db = new BlogDb(connectionString);
await db.Database.EnsureCreatedAsync();

if (!await db.Posts.AnyAsync())
{
    await ImportAsync();
}

var question = args.Length > 0 ? string.Join(' ', args) : "jeu de lettres";
var query = new Vector(await generator.GenerateVectorAsync(question));

var results = await db.Posts
    .OrderBy(p => p.Embedding.CosineDistance(query))
    .Take(3)
    .Select(p => new { p.Title, p.Url, Distance = p.Embedding.CosineDistance(query) })
    .ToListAsync();

foreach (var result in results)
{
    Console.WriteLine($"{result.Distance:F2}  {result.Title}");
    Console.WriteLine($"      {result.Url}");
}

async Task ImportAsync()
{
    var path = Path.Combine(AppContext.BaseDirectory, "posts.json");
    var posts = JsonSerializer.Deserialize<BlogPost[]>(
        await File.ReadAllTextAsync(path), JsonSerializerOptions.Web)!;

    var embeddings = await generator.GenerateAsync(
        posts.Select(p => $"{p.Title}. {p.Description}"));

    db.Posts.AddRange(posts.Zip(embeddings, (post, embedding) => new Post
    {
        Title = post.Title,
        Description = post.Description,
        Url = post.Url,
        Year = post.Year,
        Embedding = new Vector(embedding.Vector)
    }));

    await db.SaveChangesAsync();
    Console.WriteLine($"{posts.Length} articles importés");
}

record BlogPost(string Title, string Description, string Url, int Year);
