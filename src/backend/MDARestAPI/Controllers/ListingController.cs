using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.ListingUseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

/// <summary>
///  Contrôleur pour la gestion des annonces
/// </summary>
[Route("api/listings")]
[ApiController]
public class ListingController(
    IRepositoryFactory repositoryFactory,
    IJwtService jwtService,
    IImageService imageService,
    IEmailService emailService,
    IDistanceCalculatorService distanceCalculatorService) : ControllerBase
{
    /// <summary>
    /// Crée une nouvelle annonce
    /// </summary>
    /// <param name="dto">Titre, description, catégorie, type (CLASSIC/SEARCH), points de dépôt, créneaux et photos</param>
    /// <returns>Annonce créée</returns>
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateListing([FromForm] CreateListingDto dto)
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();

            if (!Enum.TryParse<ListingType>(dto.Type, true, out var type))
                return BadRequest(new { message = "Type d'annonce invalide. Utilisez 'CLASSIC' ou 'SEARCH'." });

            // Valider les depots et timeslots
            if (dto.Depots.Count == 0)
                return BadRequest(new { message = "Au moins un point de dépôt doit être sélectionné" });

            if (dto.Timeslots.Count == 0)
                return BadRequest(new { message = "Au moins un créneau horaire doit être sélectionné" });

            var uc = new CreateListingUseCase(repositoryFactory, imageService);
            var listing = await uc.ExecuteAsync(
                dto.Title,
                dto.Details,
                userId,
                dto.CategoryId,
                type,
                dto.Depots,
                dto.Timeslots,
                dto.Photos
            );

            return CreatedAtAction(nameof(GetListingById), new { id = listing.Id }, MapToDto(listing));
        }
        catch (Exception e) when (e is InvalidListingTitleException or InvalidListingDetailsException or InvalidListingOwnerException or InvalidListingCategoryException)
        {
            return BadRequest(new { message = e.Message });
        }
        catch (Exception e) when (e is UserNotFoundException or CategoryNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
    }

    /// <summary>
    /// Met à jour une annonce existante
    /// </summary>
    /// <param name="id">Identifiant de l'annonce à modifier</param>
    /// <param name="dto">Champs à mettre à jour (titre, description, catégorie, statut, photos, etc.)</param>
    /// <returns>Annonce mise à jour</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateListing(long id, [FromForm] UpdateListingDto dto)
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();

            ListingStatus? status = null;
            if (dto.Status != null)
            {
                if (!Enum.TryParse<ListingStatus>(dto.Status, true, out var parsedStatus))
                    return BadRequest(new { message = "Statut invalide. Utilisez 'ACTIVE' ou 'BLOCKED'." });
                status = parsedStatus;
            }

            var uc = new UpdateListingUseCase(repositoryFactory, imageService);
            var listing = await uc.ExecuteAsync(
                id,
                userId,
                dto.Title,
                dto.Details,
                dto.CategoryId,
                status,
                dto.Depots,
                dto.Timeslots,
                dto.Photos,
                dto.PhotoIdsToDelete,
                jwtService.GetCurrentUserIsAdmin()
            );

            if (!jwtService.GetCurrentUserIsAdmin()) return Ok(MapToDto(listing));
            var emailUc = new SendListingAdminActionEmailUseCase(repositoryFactory, emailService);
            await emailUc.ExecuteAsync(listing, ListingAdminAction.UPDATED);

            return Ok(MapToDto(listing));
        }
        catch (Exception e) when (e is ListingNotFoundException or CategoryNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedListingAccessException e){ return StatusCode(403, new { message = e.Message }); }
        catch (Exception e) when (e is InvalidListingTitleException or InvalidListingDetailsException or InvalidListingCategoryException)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Supprime une annonce
    /// </summary>
    /// <param name="id">Identifiant de l'annonce à supprimer</param>
    /// <returns>Message de confirmation</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteListing(long id)
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();
            var isAdmin = jwtService.GetCurrentUserIsAdmin();

            // Récupérer l'annonce avant suppression pour l'email (elle n'existera plus après)
            var listingToDelete = isAdmin
                ? await repositoryFactory.ListingRepository().FindAsync(id)
                : null;

            var uc = new DeleteListingUseCase(repositoryFactory, imageService);
            await uc.ExecuteAsync(id, userId, isAdmin);

            if (isAdmin && listingToDelete != null)
            {
                var emailUc = new SendListingAdminActionEmailUseCase(repositoryFactory, emailService);
                await emailUc.ExecuteAsync(listingToDelete, ListingAdminAction.DELETED);
            }

            return Ok(new { message = "Annonce supprimée avec succès" });
        }
        catch (ListingNotFoundException e)          { return NotFound(new { message = e.Message }); }
        catch (UnauthorizedListingAccessException e){ return StatusCode(403, new { message = e.Message }); }
    }

    /// <summary>
    /// Récupère les annonces publiques d'un utilisateur par son ID
    /// </summary>
    /// <param name="id">Identifiant de l'utilisateur</param>
    /// <returns>Liste des annonces actives (ou toutes si c'est son propre profil)</returns>
    [ProducesResponseType(200)]
    [HttpGet("user/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetListingsByUserId(long id)
    {
        try
        {
            var isOwner = User.Identity?.IsAuthenticated == true && jwtService.GetCurrentUserId() == id;
            var uc = new GetListingsByUserUseCase(repositoryFactory);
            var listings = await uc.ExecuteAsync(id, isOwner);
            return Ok(listings.Select(l => MapToDto(l, null)).ToList());
        }
        catch (Exception e)
        {
            return StatusCode(500, new { message = "Erreur lors de la récupération des annonces", error = e.Message });
        }
    }

    /// <summary>
    /// Récupère une annonce par son ID
    /// </summary>
    /// <param name="id">Identifiant de l'annonce</param>
    /// <returns>Détails de l'annonce avec distance si l'utilisateur est connecté</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetListingById(long id)
    {
        try
        {
            var uc = new GetListingByIdUseCase(repositoryFactory);
            var listing = await uc.ExecuteAsync(id);

            var ownerRating = await repositoryFactory.BookingRepository().GetAverageRatingForUserAsync(listing.OwnerId);

            double? distanceKm = null;
            if (User.Identity?.IsAuthenticated != true) return Ok(MapToDto(listing, distanceKm, ownerRating));
            var userId = jwtService.GetCurrentUserId();
            var currentUser = await repositoryFactory.UserRepository().FindAsync(userId);
            if (currentUser != null)
            {
                distanceKm = distanceCalculatorService.CalculateDistanceBetweenUsers(currentUser, listing.Owner);
            }

            return Ok(MapToDto(listing, distanceKm, ownerRating));
        }
        catch (ListingNotFoundException e) { return NotFound(new { message = e.Message }); }
    }

    /// <summary>
    /// Récupère les annonces de l'utilisateur connecté
    /// </summary>
    /// <returns>Toutes les annonces de l'utilisateur (actives, en attente, etc.) avec distance calculée</returns>
    [ProducesResponseType(200)]
    [HttpGet("user/me")]
    [Authorize]
    public async Task<IActionResult> GetMyListings()
    {
        try
        {
            var userId = jwtService.GetCurrentUserId();
            var uc = new GetListingsByUserUseCase(repositoryFactory);
            var (listings, currentUser) = (await uc.ExecuteAsync(userId, includeNonActive: true), await repositoryFactory.UserRepository().FindAsync(userId));

            return Ok(listings.Select(l => MapToDto(l,
                currentUser != null ? distanceCalculatorService.CalculateDistanceBetweenUsers(currentUser, l.Owner) : null
            )).ToList());
        }
        catch (Exception e)
        {
            return StatusCode(500, new { message = "Erreur lors de la récupération des annonces", error = e.Message });
        }
    }

    /// <summary>
    /// Rechercher des annonces avec filtres et pagination
    /// </summary>
    /// <param name="q">Terme de recherche textuel (titre, description)</param>
    /// <param name="categoryId">Filtrer par identifiant de catégorie</param>
    /// <param name="distance">Distance maximale en km depuis l'utilisateur (ou depuis Amiens si non connecté)</param>
    /// <param name="sortBy">Tri : date_asc, date_desc, distance_asc (défaut : date_desc)</param>
    /// <param name="page">Numéro de page (défaut : 1)</param>
    /// <param name="pageSize">Nombre de résultats par page (défaut : 12)</param>
    /// <returns>Résultats paginés avec les annonces correspondantes et leur distance</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> SearchListings(
        [FromQuery] string? q,
        [FromQuery] int? categoryId,
        [FromQuery] double? distance,
        [FromQuery] string? sortBy,
        [FromQuery] int page     = 1,
        [FromQuery] int pageSize = 12)
    {
        const double amiensLat = 49.8941;
        const double amiensLon = 2.2957;

        try
        {
            var filter = new ListingFilterDto
            {
                Query         = q,
                CategoryId    = categoryId,
                MaxDistanceKm = distance,
                SortBy        = sortBy,
                Page          = page,
                PageSize      = pageSize,
            };

            double? userLat = amiensLat;
            double? userLon = amiensLon;

            if (User.Identity?.IsAuthenticated == true)
            {
                var currentUser = await repositoryFactory.UserRepository().FindAsync(jwtService.GetCurrentUserId());
                userLat = currentUser?.Latitude;
                userLon = currentUser?.Longitude;
            }

            var uc    = new SearchListingsUseCase(repositoryFactory, distanceCalculatorService);
            var paged = await uc.ExecuteAsync(filter, userLat, userLon);

            return Ok(new PaginatedResultsDto<ListingResponseDto>
            {
                Items      = paged.Items.Select(t => MapToDto(t.Listing, t.DistanceKm)).ToList(),
                TotalCount = paged.TotalCount,
                Page       = paged.Page,
                PageSize   = paged.PageSize,
            });
        }
        catch (InvalidListingFilterException e) { return BadRequest(new { message = e.Message }); }
    }

    /// <summary>
    /// Mappe une entité Listing vers un DTO.
    /// Le paramètre <paramref name="distanceKm"/> est optionnel : il est renseigné
    /// uniquement lors d'une recherche géolocalisée.
    /// </summary>
    private static ListingResponseDto MapToDto(Listing listing, double? distanceKm = null, double? ownerAverageRating = null)
    {
        return new ListingResponseDto
        {
            Id      = listing.Id,
            Title   = listing.Title,
            Details = listing.Details,
            Owner = new UserPublicDto
            {
                Id             = listing.Owner.Id,
                Username       = listing.Owner.Username,
                FirstName      = listing.Owner.FirstName,
                LastName       = listing.Owner.LastName,
                AvatarPhotoUrl = listing.Owner.AvatarPhoto?.Url,
                Longitude      = listing.Owner.Longitude,
                Latitude       = listing.Owner.Latitude,
                AverageRating  = ownerAverageRating
            },
            Category = new CategoryDto
            {
                Id    = listing.Category.Id,
                Label = listing.Category.Label
            },
            CreatedAt  = listing.CreatedAt,
            Status     = listing.Status.ToString(),
            Type       = listing.Type.ToString(),
            Photos     = listing.Photos?.Select(p => new PhotoDto
            {
                Id    = p.Id,
                Url   = p.Url,
                Index = p.Index
            }).OrderBy(p => p.Index).ToList() ?? [],
            Depots = listing.Depots.Select(d => d.ToString()).ToList(),
            Timeslots = listing.Timeslots.Select(t => t.ToString()).ToList(),
            DistanceKm = distanceKm
        };
    }
}

