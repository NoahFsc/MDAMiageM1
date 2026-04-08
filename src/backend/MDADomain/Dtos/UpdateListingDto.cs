using MDADomain.Entities;
using Microsoft.AspNetCore.Http;

namespace MDADomain.Dtos;

/// <summary>
/// DTO pour la mise à jour d'une annonce
/// </summary>
public class UpdateListingDto
{
    /// <summary>
    /// Titre de l'annonce (optionnel)
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Description détaillée de l'annonce (optionnel)
    /// </summary>
    public string? Details { get; init; }

    /// <summary>
    /// ID de la catégorie de l'annonce (optionnel)
    /// </summary>
    public long? CategoryId { get; init; }

    /// <summary>
    /// Statut de l'annonce (optionnel)
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Photos à ajouter à l'annonce (optionnel)
    /// </summary>
    public IFormFile[]? Photos { get; init; }

    /// <summary>
    /// IDs des photos à supprimer (optionnel)
    /// </summary>
    public long[]? PhotoIdsToDelete { get; init; }

    /// <summary>
    /// Points de dépôt préférés pour l'échange (optionnel)
    /// </summary>
    public List<DepotType>? Depots { get; init; }

    /// <summary>
    /// Créneaux horaires préférés pour l'échange (optionnel)
    /// </summary>
    public List<TimeslotType>? Timeslots { get; init; }

}

