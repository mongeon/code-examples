using Microsoft.EntityFrameworkCore;
using Pgvector;

public class Post
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Url { get; set; }
    public int Year { get; set; }
    public required Vector Embedding { get; set; }
}

public class BlogDb(string connectionString) : DbContext
{
    public DbSet<Post> Posts => Set<Post>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseNpgsql(connectionString, npgsql => npgsql.UseVector());

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasPostgresExtension("vector");

        model.Entity<Post>()
            .Property(p => p.Embedding)
            .HasColumnType("vector(768)");
    }
}
