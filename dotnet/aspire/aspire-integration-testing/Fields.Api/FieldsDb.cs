using Microsoft.EntityFrameworkCore;

namespace Fields.Api;

public class Field
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public class FieldsDb(DbContextOptions<FieldsDb> options) : DbContext(options)
{
    public DbSet<Field> Fields => Set<Field>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Field>().HasIndex(f => f.Name).IsUnique();
}
