var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddPostgres("postgres")
    .WithImage("pgvector/pgvector", "1.0.0-pg18")
    .AddDatabase("blog");

var embeddings = builder.AddOllama("ollama")
    .WithDataVolume("blog-search-ollama")
    .AddModel("embeddings", "embeddinggemma");

var api = builder.AddDotnetProject("api", "../BlogSearch.Api/BlogSearch.Api.csproj")
    .WithReference(db)
    .WithReference(embeddings)
    .WaitFor(db)
    .WaitFor(embeddings)
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("web", "../BlogSearch.Web/BlogSearch.Web.csproj")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
