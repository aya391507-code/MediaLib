using MediaLib.Api.Data;
using MediaLib.Shared;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public class LivreService(AppDbContext db) : ILivreService
{
    public async Task<PageResultat<LivreDto>> ListerAsync(string? recherche,
        int? categorieId, string? tri, bool desc, int page, int taillePage)
    {
        page = Math.Max(page, 1);
        taillePage = Math.Clamp(taillePage, 1, 50);

        var requete = db.Livres.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(recherche))
            requete = requete.Where(l => l.Titre.Contains(recherche)
                || (l.Auteur!.Prenom + " " + l.Auteur.Nom).Contains(recherche));

        if (categorieId is not null)
            requete = requete.Where(l => l.CategorieId == categorieId);

        var triee = tri?.ToLower() switch
        {
            "annee" => desc ? requete.OrderByDescending(l => l.AnneePublication)
                            : requete.OrderBy(l => l.AnneePublication),
            "auteur" => desc ? requete.OrderByDescending(l => l.Auteur!.Nom)
                             : requete.OrderBy(l => l.Auteur!.Nom),
            "recent" => requete.OrderByDescending(l => l.Id),
            _ => desc ? requete.OrderByDescending(l => l.Titre)
                      : requete.OrderBy(l => l.Titre)
        };

        var total = await requete.CountAsync();

        var elements = await triee.ThenBy(l => l.Id)
            .Skip((page - 1) * taillePage)
            .Take(taillePage)
            .Select(l => new LivreDto(l.Id, l.Titre,
                l.Auteur!.Prenom + " " + l.Auteur.Nom, l.Categorie!.Libelle,
                l.AnneePublication, l.NombreDisponibles, l.CouvertureUrl))
            .ToListAsync();

        return new PageResultat<LivreDto>(elements, page, taillePage, total);
    }

    public Task<LivreDetailDto?> ObtenirAsync(int id) =>
        db.Livres.AsNoTracking()
            .Where(l => l.Id == id)
            .Select(l => new LivreDetailDto(l.Id, l.Titre, l.ISBN, l.Resume,
                l.AnneePublication, l.NombreExemplaires, l.NombreDisponibles,
                l.CouvertureUrl, l.AuteurId,
                l.Auteur!.Prenom + " " + l.Auteur.Nom,
                l.CategorieId, l.Categorie!.Libelle))
            .FirstOrDefaultAsync();
}