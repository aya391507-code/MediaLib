using System.Data;
using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public class CatalogueService(AppDbContext db)
{
    // ----- Livres -----
    public async Task<ResultatOperation> EnregistrerLivreAsync(int? id, LivreSaisieDto dto)
    {
        await using var transaction =
            await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var livre = id is null ? new Livre() : await db.Livres.FindAsync(id);
        if (livre is null) return new(404, "Livre introuvable.");

        if (!await db.Auteurs.AnyAsync(a => a.Id == dto.AuteurId)
            || !await db.Categories.AnyAsync(c => c.Id == dto.CategorieId))
            return new(400, "Auteur ou catégorie inexistant.");

        if (await db.Livres.AnyAsync(l => l.ISBN == dto.ISBN && l.Id != livre.Id))
            return new(409, "Cet ISBN existe déjà.");

        var enCours = id is null ? 0 : await db.Emprunts.CountAsync(e =>
            e.LivreId == id && e.DateRetourEffective == null);
        if (dto.NombreExemplaires < enCours)
            return new(409, $"{enCours} exemplaire(s) sont actuellement empruntés.");

        livre.Titre = dto.Titre;
        livre.ISBN = dto.ISBN;
        livre.Resume = dto.Resume;
        livre.AnneePublication = dto.AnneePublication;
        livre.NombreExemplaires = dto.NombreExemplaires;
        livre.NombreDisponibles = dto.NombreExemplaires - enCours;
        livre.CouvertureUrl = dto.CouvertureUrl;
        livre.AuteurId = dto.AuteurId;
        livre.CategorieId = dto.CategorieId;

        if (id is null) db.Livres.Add(livre);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return new(id is null ? 201 : 204, Id: livre.Id);
    }

    public async Task<ResultatOperation> SupprimerLivreAsync(int id)
    {
        var livre = await db.Livres.FindAsync(id);
        if (livre is null) return new(404, "Livre introuvable.");
        if (await db.Emprunts.AnyAsync(e => e.LivreId == id))
            return new(409, "Ce livre a un historique d'emprunts.");

        db.Livres.Remove(livre);
        await db.SaveChangesAsync();
        return new(204);
    }

    // ----- Auteurs -----
    public Task<List<AuteurDto>> AuteursAsync() =>
        db.Auteurs.OrderBy(a => a.Nom)
            .Select(a => new AuteurDto(a.Id, a.Nom, a.Prenom, a.Biographie)).ToListAsync();

    public Task<AuteurDto?> AuteurAsync(int id) =>
        db.Auteurs.Where(a => a.Id == id)
            .Select(a => new AuteurDto(a.Id, a.Nom, a.Prenom, a.Biographie))
            .FirstOrDefaultAsync();

    public async Task<ResultatOperation> EnregistrerAuteurAsync(int? id, AuteurSaisieDto dto)
    {
        var auteur = id is null ? new Auteur() : await db.Auteurs.FindAsync(id);
        if (auteur is null) return new(404, "Auteur introuvable.");

        auteur.Nom = dto.Nom;
        auteur.Prenom = dto.Prenom;
        auteur.Biographie = dto.Biographie;
        if (id is null) db.Auteurs.Add(auteur);
        await db.SaveChangesAsync();
        return new(id is null ? 201 : 204, Id: auteur.Id);
    }

    public async Task<ResultatOperation> SupprimerAuteurAsync(int id)
    {
        var auteur = await db.Auteurs.FindAsync(id);
        if (auteur is null) return new(404, "Auteur introuvable.");
        if (await db.Livres.AnyAsync(l => l.AuteurId == id))
            return new(409, "Cet auteur est lié à des livres.");

        db.Auteurs.Remove(auteur);
        await db.SaveChangesAsync();
        return new(204);
    }

    // ----- Catégories -----
    public Task<List<CategorieDto>> CategoriesAsync() =>
        db.Categories.OrderBy(c => c.Libelle)
            .Select(c => new CategorieDto(c.Id, c.Libelle)).ToListAsync();

    public Task<CategorieDto?> CategorieAsync(int id) =>
        db.Categories.Where(c => c.Id == id)
            .Select(c => new CategorieDto(c.Id, c.Libelle)).FirstOrDefaultAsync();

    public async Task<ResultatOperation> EnregistrerCategorieAsync(int? id, CategorieSaisieDto dto)
    {
        var categorie = id is null ? new Categorie() : await db.Categories.FindAsync(id);
        if (categorie is null) return new(404, "Catégorie introuvable.");

        categorie.Libelle = dto.Libelle;
        if (id is null) db.Categories.Add(categorie);
        await db.SaveChangesAsync();
        return new(id is null ? 201 : 204, Id: categorie.Id);
    }

    public async Task<ResultatOperation> SupprimerCategorieAsync(int id)
    {
        var categorie = await db.Categories.FindAsync(id);
        if (categorie is null) return new(404, "Catégorie introuvable.");
        if (await db.Livres.AnyAsync(l => l.CategorieId == id))
            return new(409, "Cette catégorie est liée à des livres.");

        db.Categories.Remove(categorie);
        await db.SaveChangesAsync();
        return new(204);
    }
}