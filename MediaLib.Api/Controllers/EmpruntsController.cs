using System.Security.Claims;
using MediaLib.Api.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/emprunts")]
[Authorize(Policy = "PeutEmprunter")]
public class EmpruntsController(IEmpruntService service) : ControllerBase
{
    private string UserId => User.FindFirstValue("sub")!;

    [HttpPost(Name = "Emprunter")]
    [EndpointSummary("Emprunter un livre")]
    [ProducesResponseType(201), ProducesResponseType(401),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<IActionResult> Emprunter(CreerEmpruntDto dto)
    {
        var r = await service.EmprunterAsync(dto.LivreId, UserId);
        return r.Code == 201
            ? CreatedAtRoute("ObtenirEmprunt", new { id = r.Id }, null)
            : Problem(statusCode: r.Code, title: r.Erreur);
    }

    [HttpGet("moi", Name = "MesEmprunts")]
    [EndpointSummary("Mes emprunts en cours et historique")]
    [ProducesResponseType(200), ProducesResponseType(401)]
    public async Task<ActionResult<List<EmpruntDto>>> Moi() =>
        await service.ListerAsync(UserId, false);

    [HttpGet("{id:int}", Name = "ObtenirEmprunt")]
    [EndpointSummary("Détail d'un emprunt")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(404)]
    public async Task<ActionResult<EmpruntDto>> Obtenir(int id)
    {
        var gestionnaire = User.IsInRole("Bibliothecaire") || User.IsInRole("Admin");
        var emprunt = await service.ObtenirAsync(id, UserId, gestionnaire);
        return emprunt is null ? NotFound() : emprunt;
    }

    [HttpGet(Name = "ListerEmprunts")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [EndpointSummary("Tous les emprunts, filtrables par retard")]
    [ProducesResponseType(200), ProducesResponseType(401), ProducesResponseType(403)]
    public async Task<ActionResult<List<EmpruntDto>>> Lister(bool enRetard = false) =>
        await service.ListerAsync(null, enRetard);

    [HttpPost("{id:int}/retour", Name = "RetournerLivre")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [EndpointSummary("Enregistrer un retour")]
    [ProducesResponseType(204), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<IActionResult> Retourner(int id)
    {
        var r = await service.RetournerAsync(id);
        return r.Code == 204 ? NoContent() : Problem(statusCode: r.Code, title: r.Erreur);
    }
}