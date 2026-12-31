using System.Data;
using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public class EmpruntService(AppDbContext db) : IEmpruntService
{
    private const int MaxEmprunts = 5;
    private const int DureeJours = 21;

    public async Task<ResultatOperation> EmprunterAsync(int livreId, string userId)
    {
        // Transaction : empêche deux demandes simultanées de contourner les règles
        await using var transaction =
            await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        if (!await db.Livres.AnyAsync(l => l.Id == livreId))
            return new(404, "Livre introuvable.");

        var enCours = await db.Emprunts.CountAsync(e =>
            e.UtilisateurId == userId && e.DateRetourEffective == null);
        if (enCours >= MaxEmprunts)
            return new(409, "Vous avez déjà 5 emprunts en cours.");

        var modifies = await db.Livres
            .Where(l => l.Id == livreId && l.NombreDisponibles > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(
                l => l.NombreDisponibles, l => l.NombreDisponibles - 1));
        if (modifies == 0)
            return new(409, "Aucun exemplaire disponible.");

        var maintenant = DateTime.UtcNow;
        var emprunt = new Emprunt
        {
            LivreId = livreId,
            UtilisateurId = userId,
            DateEmprunt = maintenant,
            DateRetourPrevue = maintenant.AddDays(DureeJours)
        };
        db.Emprunts.Add(emprunt);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new(201, Id: emprunt.Id);
    }

    public async Task<ResultatOperation> RetournerAsync(int id)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var livreId = await db.Emprunts.Where(e => e.Id == id)
            .Select(e => (int?)e.LivreId).FirstOrDefaultAsync();
        if (livreId is null) return new(404, "Emprunt introuvable.");

        var modifies = await db.Emprunts
            .Where(e => e.Id == id && e.DateRetourEffective == null)
            .ExecuteUpdateAsync(s => s.SetProperty(
                e => e.DateRetourEffective, DateTime.UtcNow));
        if (modifies == 0) return new(409, "Ce livre a déjà été retourné.");

        await db.Livres.Where(l => l.Id == livreId)
            .ExecuteUpdateAsync(s => s.SetProperty(
                l => l.NombreDisponibles, l => l.NombreDisponibles + 1));

        await transaction.CommitAsync();
        return new(204);
    }

    public Task<List<EmpruntDto>> ListerAsync(string? userId, bool enRetard)
    {
        var requete = db.Emprunts.AsNoTracking();

        if (userId is not null)
            requete = requete.Where(e => e.UtilisateurId == userId);

        if (enRetard)
            requete = requete.Where(e => e.DateRetourEffective == null
                && e.DateRetourPrevue < DateTime.UtcNow);

        return Projeter(requete.OrderByDescending(e => e.DateEmprunt)).ToListAsync();
    }

    public Task<EmpruntDto?> ObtenirAsync(int id, string userId, bool gestionnaire) =>
        Projeter(db.Emprunts.AsNoTracking()
                .Where(e => e.Id == id && (gestionnaire || e.UtilisateurId == userId)))
            .FirstOrDefaultAsync();

    private static IQueryable<EmpruntDto> Projeter(IQueryable<Emprunt> requete) =>
        requete.Select(e => new EmpruntDto(e.Id, e.LivreId, e.Livre!.Titre,
            e.Utilisateur!.Prenom + " " + e.Utilisateur.Nom,
            e.DateEmprunt, e.DateRetourPrevue, e.DateRetourEffective,
            e.DateRetourEffective == null && e.DateRetourPrevue < DateTime.UtcNow));
}