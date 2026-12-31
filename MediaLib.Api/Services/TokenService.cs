using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MediaLib.Api.Services;

public class TokenService(AppDbContext db, UserManager<Utilisateur> users,
    IConfiguration config)
{
    public async Task<AuthReponse> CreerAsync(Utilisateur user)
    {
        var claims = new List<Claim>
        {
            new("sub", user.Id),
            new("email", user.Email!)
        };
        foreach (var role in await users.GetRolesAsync(user))
            claims.Add(new Claim("role", role));

        var expiration = DateTime.UtcNow.AddMinutes(15);
        var cle = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

        var accessToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"],
            Subject = new ClaimsIdentity(claims),
            Expires = expiration,
            SigningCredentials = new SigningCredentials(cle, SecurityAlgorithms.HmacSha256)
        });

        var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        db.RefreshTokens.Add(new RefreshToken
        {
            TokenHash = Hacher(refresh),
            UtilisateurId = user.Id,
            Expiration = DateTime.UtcNow.AddDays(7)
        });
        await db.SaveChangesAsync();

        return new AuthReponse(accessToken, refresh, expiration);
    }

    // Révoque le jeton et retourne son propriétaire (null s'il est invalide)
    public async Task<Utilisateur?> RevoquerAsync(string refresh)
    {
        var hash = Hacher(refresh);
        var jeton = await db.RefreshTokens.Include(t => t.Utilisateur)
            .FirstOrDefaultAsync(t => t.TokenHash == hash
                && t.RevoqueLe == null && t.Expiration > DateTime.UtcNow);
        if (jeton is null) return null;

        jeton.RevoqueLe = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return jeton.Utilisateur;
    }

    private static string Hacher(string valeur) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(valeur)));
}