namespace MDADomain.Entities;

/// <summary>
/// Représente une catégorie d'annonce dans le système
/// </summary>
public class Category
{
    /// <summary>
    /// Identifiant unique de la catégorie
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Label de la catégorie
    /// </summary>
    public required string Label { get; set; }
}
