using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared;

public record UtilisateurDto(string Id, string Email, string Nom, string Prenom,
    IList<string> Roles, bool Actif);

public class RoleDto
{
    [Required, RegularExpression("^(Membre|Bibliothecaire|Admin)$")]
    public string Role { get; set; } = "";
}

public class ActivationDto
{
    public bool Actif { get; set; }
}

public class ProfilSaisieDto
{
    [Required, StringLength(100)] public string Nom { get; set; } = "";
    [Required, StringLength(100)] public string Prenom { get; set; } = "";
}