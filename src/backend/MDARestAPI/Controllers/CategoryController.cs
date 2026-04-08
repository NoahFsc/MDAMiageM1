using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.UseCases.CategoryUseCases;
using MDADomain.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

/// <summary>
/// Contrôleur pour la gestion des catégories
/// </summary>
[Route("api/categories")]
[ApiController]
public class CategoryController(IRepositoryFactory repositoryFactory) : ControllerBase
{
    /// <summary>
    /// Retourne la liste de toutes les catégories
    /// </summary>
    /// <returns>Liste des catégories avec leur identifiant, libellé et nombre d'annonces actives</returns>
    [ProducesResponseType(200)]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var uc = new GetCategoryUseCase(repositoryFactory);
        var categories = await uc.ExecuteAsync();
        var listings = await repositoryFactory.ListingRepository().FindAllAsync();

        var listingCountByCategoryId = listings
            .GroupBy(l => l.CategoryId)
            .ToDictionary(g => g.Key, g => g.Count());

        var response = categories
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Label = c.Label,
                ListingCount = listingCountByCategoryId.TryGetValue(c.Id, out var count) ? count : 0
            })
            .ToList();

        return Ok(response);
    }
}
