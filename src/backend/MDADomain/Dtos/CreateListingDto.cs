using MDADomain.Entities;
using Microsoft.AspNetCore.Http;

namespace MDADomain.Dtos;

/// <summary>
/// DTO pour la création d'une annonce
/// </summary>
public class CreateListingDto
{
    /// <summary>
    /// Titre de l'annonce
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// Description détaillée de l'annonce
    /// </summary>
    public required string Details { get; init; }

    /// <summary>
    /// ID de la catégorie de l'annonce
    /// </summary>
    public required long CategoryId { get; init; }

    /// <summary>
    /// Type d'annonce (CLASSIC ou SEARCH)
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// Photos de l'annonce (optionnel)
    /// </summary>
    public IFormFile[]? Photos { get; init; }

    /// <summary>
    /// Points de dépôt préférés pour l'échange
    /// </summary>
    public required List<DepotType> Depots { get; init; }

    /// <summary>
    /// Créneaux horaires préférés pour l'échange
    /// </summary>
    public required List<TimeslotType> Timeslots { get; init; }
}

