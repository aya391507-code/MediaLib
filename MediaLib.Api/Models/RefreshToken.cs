namespace MediaLib.Api.Models;

public class RefreshToken
{
    public int Id { get; set; }
    public string TokenHash { get; set; } = "";
    public string UtilisateurId { get; set; } = "";
    public Utilisateur? Utilisateur { get; set; }
    public DateTime Expiration { get; set; }
    public DateTime? RevoqueLe { get; set; }
}