using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Entities;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité Category
/// </summary>
public class CategoryRepository(MDADbContext context) : Repository<Category>(context), ICategoryRepository;
