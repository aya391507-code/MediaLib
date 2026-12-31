using MediaLib.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Data;

public class AppDbContext : IdentityDbContext<Utilisateur>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Livre> Livres => Set<Livre>();
    public DbSet<Auteur> Auteurs => Set<Auteur>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Emprunt> Emprunts => Set<Emprunt>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Livre>().HasIndex(l => l.ISBN).IsUnique();

        builder.Entity<Livre>().HasOne(l => l.Auteur).WithMany(a => a.Livres)
            .HasForeignKey(l => l.AuteurId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Livre>().HasOne(l => l.Categorie).WithMany(c => c.Livres)
            .HasForeignKey(l => l.CategorieId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Emprunt>().HasOne(e => e.Livre).WithMany(l => l.Emprunts)
            .HasForeignKey(e => e.LivreId).OnDelete(DeleteBehavior.Restrict);
    }
}