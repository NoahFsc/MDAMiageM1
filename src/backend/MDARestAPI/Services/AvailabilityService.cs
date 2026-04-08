using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Services;

namespace MDARestAPI.Services;

/// <summary>
/// Implémentation du service de gestion de la disponibilité des annonces
/// </summary>
public class AvailabilityService(IRepositoryFactory repositoryFactory) : IAvailabilityService
{
    /// <summary>
    /// Vérifie si un créneau horaire est disponible pour une annonce donnée
    /// Un créneau est considéré comme indisponible s'il chevauche :
    /// - Une réservation (Booking) avec statut CONFIRMED ou PENDING
    /// - Une période d'indisponibilité manuelle (Unavailability)
    /// </summary>
    public async Task<bool> IsTimeSlotAvailableAsync(long listingId, DateTime startDate, DateTime endDate)
    {
        if (startDate >= endDate)
        {
            throw new ArgumentException("La date de début doit être antérieure à la date de fin.");
        }

        // Récupérer les bookings actifs liés à ce listing
        var bookingRepository = repositoryFactory.BookingRepository();
        var bookings = await bookingRepository.FindByConditionAsync(b =>
            b.ListingId == listingId &&
            b.Status != BookingStatus.CANCELED &&
            b.Status != BookingStatus.REFUSED &&
            b.Status != BookingStatus.FINISHED);

        var hasBookingConflict = bookings.Any(b =>
            IsOverlapping(startDate, endDate, b.StartDate, b.EndDate));

        if (hasBookingConflict)
        {
            return false;
        }

        // Vérifier les indisponibilités manuelles pour ce listing uniquement
        var unavailabilityRepository = repositoryFactory.UnavailabilityRepository();
        var unavailabilities = await unavailabilityRepository
            .FindByConditionAsync(u => u.ListingId == listingId);

        var hasUnavailabilityConflict = unavailabilities.Any(u =>
            IsOverlapping(startDate, endDate, u.StartDate, u.EndDate));

        return !hasUnavailabilityConflict;
    }

    /// <summary>
    /// Vérifie si deux périodes se chevauchent
    /// Deux périodes se chevauchent si :
    /// - La première commence avant la fin de la seconde ET
    /// - La première se termine après le début de la seconde
    /// </summary>
    private static bool IsOverlapping(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
    {
        return start1 < end2 && end1 > start2;
    }

    /// <summary>
    /// Récupère les jours indisponibles pour une annonce sur une période donnée
    /// en combinant les réservations (CONFIRMED/PENDING) et les indisponibilités manuelles
    /// </summary>
    public async Task<List<DateTime>> GetUnavailableDatesAsync(long listingId, DateTime startDate, DateTime endDate)
    {
        var unavailableDates = new HashSet<DateTime>();

        // Récupérer les bookings actifs liés à ce listing
        var bookingRepository = repositoryFactory.BookingRepository();
        var bookings = await bookingRepository.FindByConditionAsync(b =>
            b.ListingId == listingId &&
            b.Status != BookingStatus.CANCELED &&
            b.Status != BookingStatus.REFUSED &&
            b.Status != BookingStatus.FINISHED);

        foreach (var booking in bookings.Where(b => IsOverlapping(startDate, endDate, b.StartDate, b.EndDate)))
        {
            var start = booking.StartDate < startDate ? startDate : booking.StartDate;
            var end = booking.EndDate > endDate ? endDate : booking.EndDate;
            for (var date = start.Date; date <= end.Date; date = date.AddDays(1))
            {
                unavailableDates.Add(date);
            }
        }

        // Indisponibilités manuelles
        var unavailabilityRepository = repositoryFactory.UnavailabilityRepository();
        var unavailabilities = await unavailabilityRepository
            .FindByConditionAsync(u => u.ListingId == listingId);

        foreach (var u in unavailabilities.Where(u => IsOverlapping(startDate, endDate, u.StartDate, u.EndDate)))
        {
            var start = u.StartDate < startDate ? startDate : u.StartDate;
            var end = u.EndDate > endDate ? endDate : u.EndDate;
            for (var date = start.Date; date <= end.Date; date = date.AddDays(1))
            {
                unavailableDates.Add(date);
            }
        }

        return unavailableDates.OrderBy(d => d).ToList();
    }
}
