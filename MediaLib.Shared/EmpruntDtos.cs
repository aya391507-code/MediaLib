using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared;

public class CreerEmpruntDto
{
    [Range(1, int.MaxValue)]
    public int LivreId { get; set; }
}

public record EmpruntDto(int Id, int LivreId, string TitreLivre, string Utilisateur,
    DateTime DateEmprunt, DateTime DateRetourPrevue,
    DateTime? DateRetourEffective, bool EnRetard);