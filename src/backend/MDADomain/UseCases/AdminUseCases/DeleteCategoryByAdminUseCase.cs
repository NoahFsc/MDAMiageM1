using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.AdminUseCases;

/// <summary>
/// Use case admin pour supprimer une catégorie
/// </summary>
public class DeleteCategoryByAdminUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task ExecuteAsync(long adminId, long categoryId)
    {
        var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
        var category = await repositoryFactory.CategoryRepository().FindAsync(categoryId);

        await CheckBusinessRulesAsync(admin, adminId, category, categoryId);

        await repositoryFactory.CategoryRepository().DeleteAsync(categoryId);
        await repositoryFactory.SaveChangesAsync();
    }

    private async Task CheckBusinessRulesAsync(
        MDADomain.Entities.User? admin, long adminId,
        MDADomain.Entities.Category? category, long categoryId)
    {
        if (adminId <= 0 || admin == null)
            throw new UserNotFoundException();

        if (categoryId <= 0 || category == null)
            throw new CategoryNotFoundException();

        var listingCount = await repositoryFactory.ListingRepository().CountAsync(l => l.CategoryId == categoryId);
        if (listingCount > 0)
            throw new CategoryHasListingsException();
    }
}
