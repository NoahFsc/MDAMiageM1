using MDADomain.Dtos;
using MDADomain.Entities;

namespace MDADomain.DataAdapters;

/// <summary>
/// Interface du repository pour l'entité Booking
/// </summary>
public interface IBookingRepository : IRepository<Booking>
{
        /// <summary>
        /// Récupère la note moyenne des bookings d'un utilisateur
        /// </summary>
        /// <param name="userId">L'ID de l'utilisateur</param>
        /// <returns>La note moyenne ou null si aucun booking avec note</returns>
        Task<double?> GetAverageRatingForUserAsync(long userId);

        /// <summary>
        /// Recherche paginée des bookings ayant un avis (Note non nulle).
        /// Inclut les navigations Borrower et Listing.Owner.
        /// </summary>
        Task<(List<Booking> Items, int TotalCount)> SearchReviewsAsync(ReviewFilterDto filter);
}
