using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models;

public class Auteur
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Biographie { get; set; } = string.Empty;

    public ICollection<Livre> Livres { get; set; } = new List<Livre>();
}