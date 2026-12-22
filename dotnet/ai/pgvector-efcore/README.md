# Vector search with PostgreSQL, pgvector and EF Core

A console app that searches the posts of a blog by meaning. The titles and descriptions of the posts are in `posts.json`, the embeddings come from Ollama, and PostgreSQL stores them with the [pgvector](https://github.com/pgvector/pgvector) extension.

Companion code for the blog post [Vector search in .NET with PostgreSQL and pgvector](https://gabrielmongeon.ca/en/2027/01/dotnet-vector-search-postgresql-pgvector/), also available [in French](https://gabrielmongeon.ca/2027/01/recherche-vectorielle-dotnet-postgresql-pgvector/) (published on January 19, 2027).

## Project Structure

```
pgvector-efcore/
  compose.yaml         # PostgreSQL with pgvector
  BlogSearch.csproj
  BlogDb.cs            # Post entity with a vector(768) column, and the DbContext
  Program.cs           # Imports the posts on the first run, then searches
  posts.json           # 134 blog posts in French
```

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- Docker
- [Ollama](https://ollama.com/)

## Running

```bash
docker compose up -d
ollama pull embeddinggemma
dotnet run -- "jeu de lettres"
```

The first run creates the database and generates the embeddings. The number before each title is the cosine distance: a smaller distance means a closer meaning.

## Configuration

Set the `BLOG_DB` environment variable to use another database. The default is `Host=localhost;Database=blog;Username=postgres;Password=postgres`.

## Notes

- To use .NET 10, change the target framework to `net10.0` and `Npgsql.EntityFrameworkCore.PostgreSQL` to version 10.0.4 in `BlogSearch.csproj`.
- There is no index, because PostgreSQL doesn't need one for 134 rows. For a large table, add an HNSW index in `OnModelCreating`:

  ```csharp
  model.Entity<Post>()
      .HasIndex(p => p.Embedding)
      .HasMethod("hnsw")
      .HasOperators("vector_cosine_ops");
  ```

- The size of the column (768) must match the embedding model. If you change the model, update the column and generate the embeddings again.
