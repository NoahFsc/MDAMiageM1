using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.AdminUseCases;

/// <summary>
/// Cas d'utilisation pour lister tous les avis avec pagination et recherche.
/// Destiné aux administrateurs.
/// </summary>
public class GetAllReviewsUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<PaginatedResultsDto<AdminReviewDto>> ExecuteAsync(ReviewFilterDto filter)
    {
        CheckBusinessRules(filter);

        var (bookings, totalCount) = await repositoryFactory.BookingRepository().SearchReviewsAsync(filter);

        var items = bookings.Select(b => new AdminReviewDto
        {
            BookingId = b.Id,
            Note = b.Note!.Value,
            Comment = b.Comment,
            ReviewDate = b.ReviewDate,
            OwnerId = b.Listing.Owner.Id,
            OwnerFirstName = b.Listing.Owner.FirstName,
            OwnerLastName = b.Listing.Owner.LastName,
            BorrowerId = b.BorrowerId,
            BorrowerFirstName = b.Borrower.FirstName,
            BorrowerLastName = b.Borrower.LastName,
        }).ToList();

        return new PaginatedResultsDto<AdminReviewDto>
        {
            Items      = items,
            TotalCount = totalCount,
            Page       = filter.Page,
            PageSize   = filter.PageSize,
        };
    }

    private static void CheckBusinessRules(ReviewFilterDto filter)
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
