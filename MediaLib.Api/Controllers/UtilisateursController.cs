using System.Security.Claims;
using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/utilisateurs")]
[Authorize(Policy = "EstAdmin")]
public class UtilisateursController(UserManager<Utilisateur> users, AppDbContext db)
    : ControllerBase
{
    [HttpGet(Name = "ListerUtilisateurs"), EndpointSummary("Liste des utilisateurs")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(403)]
    public async Task<ActionResult<List<UtilisateurDto>>> Lister()
    {
        var resultat = new List<UtilisateurDto>();
        foreach (var u in await users.Users.OrderBy(u => u.Nom).ToListAsync())
        {
            resultat.Add(new UtilisateurDto(u.Id, u.Email!, u.Nom, u.Prenom,
                await users.GetRolesAsync(u), !await users.IsLockedOutAsync(u)));
        }
        return resultat;
    }

    [HttpPut("{id}/role", Name = "ChangerRole"), EndpointSummary("Changer le rôle")]
    [ProducesResponseType(204), ProducesResponseType(400), ProducesResponseType(401),
     ProducesResponseType(403), ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<IActionResult> ChangerRole(string id, RoleDto dto)
    {
        if (id == User.FindFirstValue("sub"))
            return Problem(statusCode: 409, title: "Vous ne pouvez pas changer votre rôle.");

        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();

        await users.RemoveFromRolesAsync(user, await users.GetRolesAsync(user));
        await users.AddToRoleAsync(user, dto.Role);
        await RevoquerJetons(id);
        return NoContent();
    }

    [HttpPut("{id}/activation", Name = "ChangerActivation")]
    [EndpointSummary("Activer ou désactiver un compte")]
    [ProducesResponseType(204), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<IActionResult> Activation(string id, ActivationDto dto)
    {
        if (id == User.FindFirstValue("sub"))
            return Problem(statusCode: 409, title: "Vous ne pouvez pas désactiver votre compte.");

        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();

        await users.SetLockoutEndDateAsync(user,
            dto.Actif ? null : DateTimeOffset.MaxValue);
        await users.ResetAccessFailedCountAsync(user);
        if (!dto.Actif) await RevoquerJetons(id);
        return NoContent();
    }

    private Task RevoquerJetons(string userId) =>
        db.RefreshTokens
            .Where(t => t.UtilisateurId == userId && t.RevoqueLe == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevoqueLe, DateTime.UtcNow));
}