using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UnavailabilityExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.UnavailabilityUseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

/// <summary>
/// Contrôleur pour la gestion des indisponibilités d'annonces
/// </summary>
[Route("api/unavailabilities")]
[ApiController]
[Authorize]
public class UnavailabilityController(
    IRepositoryFactory repositoryFactory,
    IJwtService jwtService,
    IAvailabilityService availabilityService) : ControllerBase
{
    private static UnavailabilityResponseDto MapToDto(Unavailability u) => new()
    {
        Id = u.Id,
        ListingId = u.ListingId,
        StartDate = u.StartDate,
        EndDate = u.EndDate
    };

    /// <summary>
    /// Créer une nouvelle indisponibilité
    /// </summary>
    /// <param name="dto">Identifiant de l'annonce, date de début et date de fin de l'indisponibilité</param>
    /// <returns>Indisponibilité créée</returns>
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpPost]
    public async Task<IActionResult> CreateUnavailability([FromBody] CreateUnavailabilityDto dto)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();
            var uc = new CreateUnavailabilityUseCase(repositoryFactory);
            var unavailability = await uc.ExecuteAsync(currentUserId, dto);

            return CreatedAtAction(nameof(GetUnavailabilitiesByListing), new { listingId = unavailability.ListingId }, MapToDto(unavailability));
        }
        catch (Exception e) when (e is UserNotFoundException or ListingNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedUnavailabilityAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
        catch (InvalidUnavailabilityDatesException e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Récupérer les jours d'indisponibilité d'une annonce sur les 3 prochains mois
    /// (combine les réservations et les indisponibilités manuelles)
    /// </summary>
    /// <param name="listingId">Identifiant de l'annonce</param>
    /// <returns>Liste de toutes les dates indisponibles sur la période couverte</returns>
    [ProducesResponseType(200)]
    [HttpGet("listings/{listingId}/allUnavailabilities")]
    [AllowAnonymous]
    public async Task<IActionResult> GetListingAvailabilities([FromRoute] long listingId)
    {
        var today = DateTime.UtcNow;
        var startOfMonth = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endOfPeriod = startOfMonth.AddMonths(3).AddDays(-1);

        var unavailableDates = await availabilityService.GetUnavailableDatesAsync(listingId, startOfMonth, endOfPeriod);

        return Ok(new { listingId = listingId, startDate = startOfMonth, endDate = endOfPeriod, unavailableDates });
    }

    /// <summary>
    /// Récupérer les indisponibilités manuelles d'une annonce (réservé au propriétaire)
    /// </summary>
    /// <param name="listingId">Identifiant de l'annonce</param>
    /// <returns>Liste des périodes d'indisponibilité saisies manuellement</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpGet("listings/{listingId}/manualUnavailabilities")]
    public async Task<IActionResult> GetUnavailabilitiesByListing([FromRoute] long listingId)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();
            var uc = new GetUnavailabilitiesByListingUseCase(repositoryFactory);
            var unavailabilities = await uc.ExecuteAsync(listingId, currentUserId);

            return Ok(unavailabilities.Select(MapToDto));
        }
        catch (Exception e) when (e is UserNotFoundException or ListingNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedUnavailabilityAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
    }

    /// <summary>
    /// Mettre à jour une indisponibilité
    /// </summary>
    /// <param name="id">Identifiant de l'indisponibilité à modifier</param>
    /// <param name="dto">Nouvelles dates de début et de fin</param>
    /// <returns>Indisponibilité mise à jour</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUnavailability([FromRoute] long id, [FromBody] UpdateUnavailabilityDto dto)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();
            var uc = new UpdateUnavailabilityUseCase(repositoryFactory);
            var unavailability = await uc.ExecuteAsync(id, currentUserId, dto);

            return Ok(MapToDto(unavailability));
        }
        catch (Exception e) when (e is UserNotFoundException or UnavailabilityNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedUnavailabilityAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
        catch (InvalidUnavailabilityDatesException e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Supprimer une indisponibilité
    /// </summary>
    /// <param name="id">Identifiant de l'indisponibilité à supprimer</param>
    /// <returns>Message de confirmation</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUnavailability([FromRoute] long id)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();
            var uc = new DeleteUnavailabilityUseCase(repositoryFactory);
            await uc.ExecuteAsync(id, currentUserId);

            return Ok(new { message = "Indisponibilité supprimée avec succès" });
        }
        catch (Exception e) when (e is UserNotFoundException or UnavailabilityNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedUnavailabilityAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
    }
}
