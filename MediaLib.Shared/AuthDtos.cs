using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared;

public class InscriptionDto
{
    [Required, StringLength(100)] public string Nom { get; set; } = "";
    [Required, StringLength(100)] public string Prenom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string MotDePasse { get; set; } = "";
}

public class ConnexionDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string MotDePasse { get; set; } = "";
}

public class RefreshDto
{
    [Required] public string RefreshToken { get; set; } = "";
}

public record AuthReponse(string AccessToken, string RefreshToken, DateTime Expiration);

public record ProfilDto(string Id, string Email, string Nom, string Prenom,
    IList<string> Roles);