using MediaLib.Shared;

namespace MediaLib.Api.Services;

public interface ILivreService
{
    Task<PageResultat<LivreDto>> ListerAsync(string? recherche, int? categorieId,
        string? tri, bool desc, int page, int taillePage);
    Task<LivreDetailDto?> ObtenirAsync(int id);
}