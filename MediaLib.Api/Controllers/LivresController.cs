using MediaLib.Api.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/livres")]
public class LivresController(ILivreService service, CatalogueService catalogue)
    : ControllerBase
{
    [HttpGet(Name = "ListerLivres")]
    [EndpointSummary("Liste paginée avec recherche, filtre et tri")]
    [ProducesResponseType(200)]
    public async Task<ActionResult<PageResultat<LivreDto>>> Lister(
        string? recherche, int? categorieId, string? tri,
        bool desc = false, int page = 1, int taillePage = 10) =>
        await service.ListerAsync(recherche, categorieId, tri, desc, page, taillePage);

    [HttpGet("{id:int}", Name = "ObtenirLivre")]
    [EndpointSummary("Détail d'un livre")]
    [ProducesResponseType(200), ProducesResponseType(404)]
    public async Task<ActionResult<LivreDetailDto>> Obtenir(int id)
    {
        var livre = await service.ObtenirAsync(id);
        return livre is null ? NotFound() : livre;
    }

    [HttpPost(Name = "CreerLivre")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [EndpointSummary("Créer un livre")]
    [ProducesResponseType(201), ProducesResponseType(400), ProducesResponseType(401),
     ProducesResponseType(403), ProducesResponseType(409)]
    public async Task<IActionResult> Creer(LivreSaisieDto dto)
    {
        var r = await catalogue.EnregistrerLivreAsync(null, dto);
        return r.Code == 201
            ? CreatedAtRoute("ObtenirLivre", new { id = r.Id }, null)
            : Problem(statusCode: r.Code, title: r.Erreur);
    }

    [HttpPut("{id:int}", Name = "ModifierLivre")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [EndpointSummary("Modifier un livre")]
    [ProducesResponseType(204), ProducesResponseType(400), ProducesResponseType(401),
     ProducesResponseType(403), ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<IActionResult> Modifier(int id, LivreSaisieDto dto)
    {
        var r = await catalogue.EnregistrerLivreAsync(id, dto);
        return r.Code == 204 ? NoContent() : Problem(statusCode: r.Code, title: r.Erreur);
    }

    [HttpDelete("{id:int}", Name = "SupprimerLivre")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [EndpointSummary("Supprimer un livre")]
    [ProducesResponseType(204), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<IActionResult> Supprimer(int id)
    {
        var r = await catalogue.SupprimerLivreAsync(id);
        return r.Code == 204 ? NoContent() : Problem(statusCode: r.Code, title: r.Erreur);
    }
}