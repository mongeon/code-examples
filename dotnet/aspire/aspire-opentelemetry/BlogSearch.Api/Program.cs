using System.Diagnostics;
using BlogSearch.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Pgvector;
using Pgvector.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<BlogDb>("blog",
    configureDbContextOptions: options => options.UseNpgsql(npgsql => npgsql.UseVector()));
builder.AddOllamaApiClient("embeddings").AddEmbeddingGenerator();
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource("Experimental.Microsoft.Extensions.AI"));
builder.Services.AddSingleton<SearchMetrics>();
builder.Services.AddHostedService<PostIndexer>();

var app = builder.Build();

app.MapGet("/search", async (
    string q,
    BlogDb db,
    IEmbeddingGenerator<string, Embedding<float>> generator,
    SearchMetrics metrics) =>
{
    var query = new Vector(await generator.GenerateVectorAsync(q));

    var results = await db.Posts
        .OrderBy(p => p.Embedding.CosineDistance(query))
        .Take(3)
        .Where(p => p.Embedding.CosineDistance(query) < 0.6)
        .Select(p => new SearchResult(p.Title, p.Url, p.Embedding.CosineDistance(query)))
        .ToListAsync();

    Activity.Current?.SetTag("blog.search.results", results.Count);
    metrics.AddSearch(found: results.Count > 0);

    if (results.Count == 0)
    {
        app.Logger.LogInformation("Aucun article trouvé pour {Query}", q);
    }

    return results;
});

app.MapDefaultEndpoints();
app.Run();

public record SearchResult(string Title, string Url, double Distance);
