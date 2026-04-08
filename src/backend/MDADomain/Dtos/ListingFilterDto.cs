namespace MDADomain.Dtos;

public class ListingFilterDto
{
    public string? Query { get; set; }          // Recherche textuelle
    public int? CategoryId { get; set; }        // Filtre par catégorie

    /// <summary>Rayon de recherche en kilomètres autour de l'utilisateur (optionnel)</summary>
    public double? MaxDistanceKm { get; set; }

    /// <summary>
    /// Critère de tri : date_desc (défaut), date_asc, title_asc, title_desc
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>Numéro de page (1-indexé, défaut : 1)</summary>
    public int Page { get; set; } = 1;

    /// <summary>Nombre d'éléments par page (défaut : 12)</summary>
    public int PageSize { get; set; } = 12;
}
