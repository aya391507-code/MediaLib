using MediaLib.Api.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/auteurs")]
public class AuteursController(CatalogueService service) : ControllerBase
{
    [HttpGet(Name = "ListerAuteurs"), EndpointSummary("Liste des auteurs")]
    [ProducesResponseType(200)]
    public async Task<ActionResult<List<AuteurDto>>> Lister() =>
        await service.AuteursAsync();

    [HttpGet("{id:int}", Name = "ObtenirAuteur"), EndpointSummary("Détail d'un auteur")]
    [ProducesResponseType(200), ProducesResponseType(404)]
    public async Task<ActionResult<AuteurDto>> Obtenir(int id)
    {
        var auteur = await service.AuteurAsync(id);
        return auteur is null ? NotFound() : auteur;
    }

    [HttpPost(Name = "CreerAuteur"), EndpointSummary("Créer un auteur")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [ProducesResponseType(201), ProducesResponseType(400),
     ProducesResponseType(401), ProducesResponseType(403)]
    public async Task<IActionResult> Creer(AuteurSaisieDto dto)
    {
        var r = await service.EnregistrerAuteurAsync(null, dto);
        return CreatedAtRoute("ObtenirAuteur", new { id = r.Id }, null);
    }

    [HttpPut("{id:int}", Name = "ModifierAuteur"), EndpointSummary("Modifier un auteur")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [ProducesResponseType(204), ProducesResponseType(400), ProducesResponseType(401),
     ProducesResponseType(403), ProducesResponseType(404)]
    public async Task<IActionResult> Modifier(int id, AuteurSaisieDto dto)
    {
        var r = await service.EnregistrerAuteurAsync(id, dto);
        return r.Code == 204 ? NoContent() : Problem(statusCode: r.Code, title: r.Erreur);
    }

    [HttpDelete("{id:int}", Name = "SupprimerAuteur"), EndpointSummary("Supprimer un auteur")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [ProducesResponseType(204), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<IActionResult> Supprimer(int id)
    {
        var r = await service.SupprimerAuteurAsync(id);
        return r.Code == 204 ? NoContent() : Problem(statusCode: r.Code, title: r.Erreur);
    }
}