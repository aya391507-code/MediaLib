using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared;

public class LivreSaisieDto
{
    [Required, StringLength(200)] public string Titre { get; set; } = "";
    [Required, RegularExpression(@"^(\d{9}[\dX]|\d{13})$", ErrorMessage = "ISBN invalide.")]
    public string ISBN { get; set; } = "";
    [StringLength(2000)] public string Resume { get; set; } = "";
    [Range(1, 2100)] public int AnneePublication { get; set; }
    [Range(0, 1000)] public int NombreExemplaires { get; set; }
    public string? CouvertureUrl { get; set; }
    [Range(1, int.MaxValue)] public int AuteurId { get; set; }
    [Range(1, int.MaxValue)] public int CategorieId { get; set; }
}

public class AuteurSaisieDto
{
    [Required, StringLength(100)] public string Nom { get; set; } = "";
    [Required, StringLength(100)] public string Prenom { get; set; } = "";
    [StringLength(2000)] public string Biographie { get; set; } = "";
}

public class CategorieSaisieDto
{
    [Required, StringLength(100)] public string Libelle { get; set; } = "";
}

public record AuteurDto(int Id, string Nom, string Prenom, string Biographie);
public record CategorieDto(int Id, string Libelle);