namespace MDADomain.Dtos;

public class UserFilterDto
{
    /// <summary>Recherche textuelle sur le nom, prénom ou email</summary>
    public string? Query { get; init; }

    /// <summary>Numéro de page (1-indexé, défaut : 1)</summary>
    public int Page { get; init; } = 1;

    /// <summary>Nombre d'éléments par page (défaut : 12)</summary>
    public int PageSize { get; init; } = 12;
}
