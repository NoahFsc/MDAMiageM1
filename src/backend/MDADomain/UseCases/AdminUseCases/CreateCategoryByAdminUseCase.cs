using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.AdminUseCases;

/// <summary>
/// Use case admin pour créer une catégorie
/// </summary>
public class CreateCategoryByAdminUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Category> ExecuteAsync(long adminId, string label)
    {
        var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
        var categoryRepository = repositoryFactory.CategoryRepository();

        await CheckBusinessRulesAsync(admin, adminId, categoryRepository, label);

        var category = new Category { Label = label };
        var created = await categoryRepository.CreateAsync(category);
        await repositoryFactory.SaveChangesAsync();
        return created;
    }

    private static async Task CheckBusinessRulesAsync(User? admin, long adminId,
        MDADomain.DataAdapters.ICategoryRepository categoryRepository, string label)
    {
        if (adminId <= 0 || admin == null)
            throw new UserNotFoundException();

        if (string.IsNullOrWhiteSpace(label))
            throw new InvalidCategoryLabelException();

        var existing = await categoryRepository.FindByConditionAsync(c => c.Label == label);
        if (existing.Any())
            throw new DuplicateCategoryLabelException($"Une catégorie avec le label '{label}' existe déjà.");
    }
}
