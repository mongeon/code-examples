using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace BlogSearch.Api;

public class Post
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Url { get; set; }
    public required Vector Embedding { get; set; }
}

public class BlogDb(DbContextOptions<BlogDb> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasPostgresExtension("vector");

        model.Entity<Post>()
            .Property(p => p.Embedding)
            .HasColumnType("vector(768)");
    }
}
