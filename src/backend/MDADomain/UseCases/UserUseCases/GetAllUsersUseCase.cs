using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UserUseCases;

/// <summary>
/// Cas d'utilisation pour lister tous les utilisateurs avec pagination et recherche.
/// Destiné aux administrateurs.
/// </summary>
public class GetAllUsersUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<PaginatedResultsDto<UserAccountDto>> ExecuteAsync(UserFilterDto filter)
    {
        CheckBusinessRules(filter);

        var (users, totalCount) = await repositoryFactory.UserRepository().SearchUsersAsync(filter);
        var bookingRepository = repositoryFactory.BookingRepository();

        var items = new List<UserAccountDto>();
        foreach (var u in users)
        {
            var average = await bookingRepository.GetAverageRatingForUserAsync(u.Id);
            items.Add(new UserAccountDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Phone = u.Phone,
                Street = u.Street,
                City = u.City,
                PostalCode = u.PostalCode,
                Status = u.Status,
                AvatarPhotoUrl = u.AvatarPhoto?.Url,
                Longitude = u.Longitude,
                Latitude = u.Latitude,
                AverageRating = average,
            });
        }

        return new PaginatedResultsDto<UserAccountDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize,
        };
    }

    private static void CheckBusinessRules(UserFilterDto filter)
    {
        if (filter == null)
            throw new InvalidUserFilterException("Le filtre de recherche ne peut pas être null.");

        if (filter.Query != null && filter.Query.Trim().Length < 1)
            throw new InvalidUserFilterException("La recherche textuelle doit contenir au moins 1 caractère.");

        if (filter.Query != null && filter.Query.Length > 100)
            throw new InvalidUserFilterException("La recherche textuelle ne peut pas dépasser 100 caractères.");

        if (filter.Page < 1)
            throw new InvalidUserFilterException("Le numéro de page doit être supérieur ou égal à 1.");

        if (filter.PageSize is < 1 or > 100)
            throw new InvalidUserFilterException("La taille de page doit être comprise entre 1 et 100.");
    }
}
