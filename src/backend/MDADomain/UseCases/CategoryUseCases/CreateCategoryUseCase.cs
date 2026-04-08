using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;

namespace MDADomain.UseCases.CategoryUseCases;

/// <summary>
/// Use case pour créer une catégorie
/// </summary>
public class CreateCategoryUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Crée une nouvelle catégorie
    /// </summary>
    /// <param name="label">Le label de la catégorie</param>
    /// <returns>La catégorie créée</returns>
    public async Task<Category> ExecuteAsync(string label)
    {
        ICategoryRepository categoryRepository = repositoryFactory.CategoryRepository();

        await CheckBusinessRules(categoryRepository, label);

        var category = new Category
        {
            Label = label
        };

        var createdCategory = await categoryRepository.CreateAsync(category);
        await repositoryFactory.SaveChangesAsync();

        return createdCategory;
    }

    private static async Task CheckBusinessRules(ICategoryRepository categoryRepository, string label)
    {
        if (string.IsNullOrWhiteSpace(label))
            throw new InvalidCategoryLabelException();

        // Vérifier si une catégorie avec ce label existe déjà
        var existingCategories = await categoryRepository.FindByConditionAsync(c => c.Label == label);
        if (existingCategories.Any())
            throw new DuplicateCategoryLabelException($"Une catégorie avec le label '{label}' existe déjà");
    }
}



