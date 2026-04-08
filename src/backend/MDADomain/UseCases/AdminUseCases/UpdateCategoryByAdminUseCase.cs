using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.AdminUseCases;

/// <summary>
/// Use case admin pour mettre à jour le label d'une catégorie
/// </summary>
public class UpdateCategoryByAdminUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Category> ExecuteAsync(long adminId, long categoryId, string label)
    {
        var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
        var categoryRepository = repositoryFactory.CategoryRepository();
        var category = await categoryRepository.FindAsync(categoryId);

        await CheckBusinessRulesAsync(admin, adminId, categoryRepository, category, categoryId, label);

        category!.Label = label;
        await categoryRepository.UpdateAsync(category);
        await repositoryFactory.SaveChangesAsync();
        return category;
    }

    private static async Task CheckBusinessRulesAsync(User? admin, long adminId,
        MDADomain.DataAdapters.ICategoryRepository categoryRepository,
        Category? category, long categoryId, string label)
    {
        if (adminId <= 0 || admin == null)
            throw new UserNotFoundException();

        if (categoryId <= 0 || category == null)
            throw new CategoryNotFoundException();

        if (string.IsNullOrWhiteSpace(label))
            throw new InvalidCategoryLabelException();

        var existing = await categoryRepository.FindByConditionAsync(c => c.Label == label && c.Id != categoryId);
        if (existing.Any())
            throw new DuplicateCategoryLabelException($"Une catégorie avec le label '{label}' existe déjà.");
    }
}
