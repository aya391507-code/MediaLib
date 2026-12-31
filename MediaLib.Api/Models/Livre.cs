using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models;

public class Livre
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Titre { get; set; } = string.Empty;

    [Required, StringLength(13, MinimumLength = 10)]
    [RegularExpression(@"^(\d{9}[\dX]|\d{13})$", ErrorMessage = "ISBN invalide.")]
    public string ISBN { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Resume { get; set; } = string.Empty;

    public int AnneePublication { get; set; }
    public int NombreExemplaires { get; set; }
    public int NombreDisponibles { get; set; }
    public string? CouvertureUrl { get; set; }

    public int AuteurId { get; set; }
    public Auteur? Auteur { get; set; }

    public int CategorieId { get; set; }
    public Categorie? Categorie { get; set; }

    public ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();
}