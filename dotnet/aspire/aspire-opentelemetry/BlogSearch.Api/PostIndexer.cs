using System.Diagnostics;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Pgvector;

namespace BlogSearch.Api;

// Ajoute les articles dans la base de données au premier démarrage.
public class PostIndexer(
    IServiceScopeFactory scopes,
    IEmbeddingGenerator<string, Embedding<float>> generator,
    ILogger<PostIndexer> logger) : BackgroundService
{
    private static readonly ActivitySource Source = new("BlogSearch.Api");

    private record PostFile(string Title, string Description, string Url);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var activity = Source.StartActivity("Indexer les articles");

        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<BlogDb>();

        await db.Database.EnsureCreatedAsync(ct);
        if (await db.Posts.AnyAsync(ct))
        {
            return;
        }

        var json = await File.ReadAllTextAsync("posts.json", ct);
        var posts = JsonSerializer.Deserialize<PostFile[]>(json, JsonSerializerOptions.Web)!;

        foreach (var batch in posts.Chunk(20))
        {
            var embeddings = await generator.GenerateAsync(
                batch.Select(p => $"{p.Title}. {p.Description}"), cancellationToken: ct);

            db.Posts.AddRange(batch.Zip(embeddings, (post, embedding) => new Post
            {
                Title = post.Title,
                Description = post.Description,
                Url = post.Url,
                Embedding = new Vector(embedding.Vector)
            }));

            await db.SaveChangesAsync(ct);
        }

        activity?.SetTag("blog.posts", posts.Length);
        logger.LogInformation("{Count} articles indexés", posts.Length);
    }
}
