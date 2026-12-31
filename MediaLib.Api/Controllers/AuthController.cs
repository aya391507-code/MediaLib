using System.Security.Claims;
using MediaLib.Api.Models;
using MediaLib.Api.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public class AuthController(UserManager<Utilisateur> users, TokenService tokens)
    : ControllerBase
{
    [HttpPost("inscription", Name = "Inscription")]
    [EndpointSummary("Créer un compte Membre")]
    [ProducesResponseType(201), ProducesResponseType(400), ProducesResponseType(409)]
    public async Task<IActionResult> Inscription(InscriptionDto dto)
    {
        if (await users.FindByEmailAsync(dto.Email) is not null)
            return Problem(statusCode: 409, title: "Cet e-mail est déjà utilisé.");

        var user = new Utilisateur
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nom = dto.Nom,
            Prenom = dto.Prenom
        };
        var resultat = await users.CreateAsync(user, dto.MotDePasse);
        if (!resultat.Succeeded)
        {
            foreach (var e in resultat.Errors)
                ModelState.AddModelError(e.Code, e.Description);
            return ValidationProblem(ModelState);
        }

        await users.AddToRoleAsync(user, "Membre");
        return Created("/api/auth/moi", null);
    }

    [HttpPost("connexion", Name = "Connexion")]
    [EndpointSummary("Se connecter")]
    [ProducesResponseType(200), ProducesResponseType(401)]
    public async Task<ActionResult<AuthReponse>> Connexion(ConnexionDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);
        if (user is null || await users.IsLockedOutAsync(user))
            return Unauthorized();

        if (!await users.CheckPasswordAsync(user, dto.MotDePasse))
        {
            await users.AccessFailedAsync(user);
            return Unauthorized();
        }

        await users.ResetAccessFailedCountAsync(user);
        return await tokens.CreerAsync(user);
    }

    [HttpPost("refresh", Name = "Rafraichir")]
    [EndpointSummary("Renouveler l'access token")]
    [ProducesResponseType(200), ProducesResponseType(401)]
    public async Task<ActionResult<AuthReponse>> Refresh(RefreshDto dto)
    {
        var user = await tokens.RevoquerAsync(dto.RefreshToken);
        if (user is null || await users.IsLockedOutAsync(user))
            return Unauthorized();

        return await tokens.CreerAsync(user);
    }

    [HttpPost("deconnexion", Name = "Deconnexion")]
    [EndpointSummary("Révoquer le refresh token")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Deconnexion(RefreshDto dto)
    {
        await tokens.RevoquerAsync(dto.RefreshToken);
        return NoContent();
    }

    [Authorize]
    [HttpGet("moi", Name = "MonProfil")]
    [EndpointSummary("Profil de l'utilisateur connecté")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(404)]
    public async Task<ActionResult<ProfilDto>> Moi()
    {
        var user = await users.FindByIdAsync(User.FindFirstValue("sub")!);
        if (user is null) return NotFound();

        return new ProfilDto(user.Id, user.Email!, user.Nom, user.Prenom,
            await users.GetRolesAsync(user));
    }

    [Authorize]
    [HttpPut("moi", Name = "ModifierProfil")]
    [EndpointSummary("Modifier mon profil")]
    [ProducesResponseType(204), ProducesResponseType(400),
     ProducesResponseType(401), ProducesResponseType(404)]
    public async Task<IActionResult> ModifierProfil(ProfilSaisieDto dto)
    {
        var user = await users.FindByIdAsync(User.FindFirstValue("sub")!);
        if (user is null) return NotFound();

        user.Nom = dto.Nom;
        user.Prenom = dto.Prenom;
        await users.UpdateAsync(user);
        return NoContent();
    }
}