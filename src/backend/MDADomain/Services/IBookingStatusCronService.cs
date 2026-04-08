using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace MDADomain.Services
{

    /// <summary>
    /// Service de traitement des transitions automatiques de statut des réservations.
    /// </summary>
    public interface IBookingStatusCronService
    {
        /// <summary>
        /// Traite les transitions automatiques de statut des réservations
        /// (par exemple : CONFIRMED → CONFIRMED_PHOTO_REQUIRED puis IN_PROGRESS → IN_PROGRESS_PHOTO_REQUIRED)
        /// en fonction des dates et des règles métier.
        /// </summary>
        /// <returns>Une tâche représentant l'exécution asynchrone du traitement.</returns>
        Task ProcessBookingTransitionsAsync();
    }

}
