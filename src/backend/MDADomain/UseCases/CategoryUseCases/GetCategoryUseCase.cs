using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;

namespace MDADomain.UseCases.CategoryUseCases;

public class GetCategoryUseCase (IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Récupère toute les catégories
    /// </summary>
    public async Task<IEnumerable<Category>> ExecuteAsync()
    {
        var categoryRepository = repositoryFactory.CategoryRepository();
        await CheckBusinessRules(categoryRepository);
        return await categoryRepository.FindAllAsync();
    }

    private static async Task CheckBusinessRules(ICategoryRepository categoryRepository)
    {
        var categories = await categoryRepository.FindAllAsync();
        if (!categories.Any())
            throw new CategoryNotFoundException();
    }

}
