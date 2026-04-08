namespace MDADomain.Dtos;

/// <summary>
/// Enveloppe générique pour les résultats paginés.
/// </summary>
/// <typeparam name="T">Type des éléments de la page</typeparam>
public class PaginatedResultsDto<T>
{
    /// <summary>Éléments de la page courante</summary>
    public List<T> Items { get; init; } = [];

    /// <summary>Nombre total d'éléments (toutes pages confondues)</summary>
    public int TotalCount { get; init; }

    /// <summary>Numéro de la page courante (1-indexé)</summary>
    public int Page { get; init; }

    /// <summary>Nombre d'éléments par page</summary>
    public int PageSize { get; init; }

    /// <summary>Nombre total de pages</summary>
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}
