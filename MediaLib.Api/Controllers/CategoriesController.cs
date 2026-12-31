using MediaLib.Api.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(CatalogueService service) : ControllerBase
{
    [HttpGet(Name = "ListerCategories"), EndpointSummary("Liste des catégories")]
    [ProducesResponseType(200)]
    public async Task<ActionResult<List<CategorieDto>>> Lister() =>
        await service.CategoriesAsync();

    [HttpGet("{id:int}", Name = "ObtenirCategorie"), EndpointSummary("Détail d'une catégorie")]
    [ProducesResponseType(200), ProducesResponseType(404)]
    public async Task<ActionResult<CategorieDto>> Obtenir(int id)
    {
        var categorie = await service.CategorieAsync(id);
        return categorie is null ? NotFound() : categorie;
    }

    [HttpPost(Name = "CreerCategorie"), EndpointSummary("Créer une catégorie")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [ProducesResponseType(201), ProducesResponseType(400),
     ProducesResponseType(401), ProducesResponseType(403)]
    public async Task<IActionResult> Creer(CategorieSaisieDto dto)
    {
        var r = await service.EnregistrerCategorieAsync(null, dto);
        return CreatedAtRoute("ObtenirCategorie", new { id = r.Id }, null);
    }

    [HttpPut("{id:int}", Name = "ModifierCategorie"), EndpointSummary("Modifier une catégorie")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [ProducesResponseType(204), ProducesResponseType(400), ProducesResponseType(401),
     ProducesResponseType(403), ProducesResponseType(404)]
    public async Task<IActionResult> Modifier(int id, CategorieSaisieDto dto)
    {
        var r = await service.EnregistrerCategorieAsync(id, dto);
        return r.Code == 204 ? NoContent() : Problem(statusCode: r.Code, title: r.Erreur);
    }

    [HttpDelete("{id:int}", Name = "SupprimerCategorie"), EndpointSummary("Supprimer une catégorie")]
    [Authorize(Policy = "PeutGererCatalogue")]
    [ProducesResponseType(204), ProducesResponseType(401), ProducesResponseType(403),
     ProducesResponseType(404), ProducesResponseType(409)]
    public async Task<IActionResult> Supprimer(int id)
    {
        var r = await service.SupprimerCategorieAsync(id);
        return r.Code == 204 ? NoContent() : Problem(statusCode: r.Code, title: r.Erreur);
    }
}