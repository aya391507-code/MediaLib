using MediaLib.Shared;

namespace MediaLib.Api.Services;

public record ResultatOperation(int Code, string? Erreur = null, int Id = 0);

public interface IEmpruntService
{
    Task<ResultatOperation> EmprunterAsync(int livreId, string userId);
    Task<ResultatOperation> RetournerAsync(int id);
    Task<List<EmpruntDto>> ListerAsync(string? userId, bool enRetard);
    Task<EmpruntDto?> ObtenirAsync(int id, string userId, bool gestionnaire);
}