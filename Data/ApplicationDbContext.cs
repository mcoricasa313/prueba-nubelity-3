using Microsoft.EntityFrameworkCore;
using pruebatecnica.nubelity.Models;
using pruebatecnica.nubelity.Services;

namespace pruebatecnica.nubelity.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<AppUser> Users => Set<AppUser>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AssignGuidsForNewEntities();
        NormalizeCatalogFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        AssignGuidsForNewEntities();
        NormalizeCatalogFields();
        return base.SaveChanges();
    }

    private void NormalizeCatalogFields()
    {
        foreach (var entry in ChangeTracker.Entries<Author>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Entity.Name = CatalogFieldNormalizer.Normalize(entry.Entity.Name);
        }

        foreach (var entry in ChangeTracker.Entries<Book>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Entity.Title = CatalogFieldNormalizer.Normalize(entry.Entity.Title);
        }
    }

    private void AssignGuidsForNewEntities()
    {
        foreach (var entry in ChangeTracker.Entries<Author>())
        {
            if (entry.State == EntityState.Added && entry.Entity.Id == Guid.Empty)
                entry.Entity.Id = Guid.NewGuid();
        }

        foreach (var entry in ChangeTracker.Entries<Book>())
        {
            if (entry.State == EntityState.Added && entry.Entity.Id == Guid.Empty)
                entry.Entity.Id = Guid.NewGuid();
        }

        foreach (var entry in ChangeTracker.Entries<AppUser>())
        {
            if (entry.State == EntityState.Added && entry.Entity.Id == Guid.Empty)
                entry.Entity.Id = Guid.NewGuid();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Username).IsRequired();
            entity.Property(u => u.HashedPassword).IsRequired();
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired();
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Isbn).IsRequired();
            entity.Property(b => b.Title).IsRequired();
            entity.Property(b => b.CoverUrl).IsRequired();
            entity.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
