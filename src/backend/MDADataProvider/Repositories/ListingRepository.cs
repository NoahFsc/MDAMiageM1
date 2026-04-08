using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Dtos;
using MDADomain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité Listing
/// </summary>
public class ListingRepository(MDADbContext context) : Repository<Listing>(context), IListingRepository
{
    /// <summary>
    /// Méthode privée pour appliquer les includes nécessaires aux requêtes Listing
    /// </summary>
    private IQueryable<Listing> GetQueryWithIncludes()
    {
        return Context.Set<Listing>()
            .Include(l => l.Owner)
                .ThenInclude(u => u.AvatarPhoto)
            .Include(l => l.Category)
            .Include(l => l.Photos);
    }

    /// <summary>
    /// Surcharge FindAsync pour inclure les propriétés de navigation
    /// </summary>
    public new async Task<Listing?> FindAsync(long id)
    {
        return await GetQueryWithIncludes()
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    /// <summary>
    /// Trouve une annonce sans tracking pour permettre les modifications
    /// </summary>
    public async Task<Listing?> FindAsNoTrackingAsync(long id)
    {
        return await GetQueryWithIncludes()
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<List<Listing>> GetByUserIdAsync(long userId)
    {
        return await GetQueryWithIncludes()
            .Where(l => l.OwnerId == userId)
            .ToListAsync();
    }

    /// <summary>
    /// Surcharge FindAllAsync pour inclure les propriétés de navigation
    /// </summary>
    public new async Task<List<Listing>> FindAllAsync()
    {
        return await GetQueryWithIncludes().ToListAsync();
    }

    public async Task<List<Listing>> GetActiveListingsAsync()
    {
        return await GetQueryWithIncludes()
            .Where(l => l.Status == ListingStatus.ACTIVE)
            .ToListAsync();
    }

    public async Task<List<Listing>> GetByCategoryIdAsync(long categoryId)
    {
        return await GetQueryWithIncludes()
            .Where(l => l.CategoryId == categoryId)
            .ToListAsync();
    }

    public async Task<List<Listing>> GetSearchListingsAsync()
    {
        return await GetQueryWithIncludes()
            .Where(l => l.Type == ListingType.SEARCH)
            .ToListAsync();
    }

    public async Task<List<Listing>> GetClassicListingsAsync()
    {
        return await GetQueryWithIncludes()
            .Where(l => l.Type == ListingType.CLASSIC)
            .ToListAsync();
    }

    public async Task<List<Listing>> GetActiveByUserIdAsync(long userId)
    {
        return await GetQueryWithIncludes()
            .Where(l => l.OwnerId == userId && l.Status == ListingStatus.ACTIVE)
            .ToListAsync();
    }

    public async Task<List<Listing>> SearchListingsAsync(ListingFilterDto filter)
    {
        var query = GetQueryWithIncludes().AsQueryable().Where(l => l.Status == ListingStatus.ACTIVE);

        // Filtrage sur le titre et les détails de l'annonce
        if (filter.Query != null)
        {
            var keywords = filter.Query?.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];
            foreach (var kw in keywords)
            {
                var keyword = kw;
                query = query.Where(l =>
                    EF.Functions.Like(l.Title.ToLower(), $"%{keyword}%") ||
                    EF.Functions.Like(l.Details.ToLower(), $"%{keyword}%")
                );
            }
        }

        if (filter.CategoryId.HasValue)
        {
            // Filtrage par catégorie
            query = query.Where(l => l.CategoryId == filter.CategoryId.Value);
        }

        // Tri en base de données
        query = filter.SortBy switch
        {
            "date_asc"   => query.OrderBy(l => l.CreatedAt),
            "title_asc"  => query.OrderBy(l => l.Title),
            "title_desc" => query.OrderByDescending(l => l.Title),
            _            => query.OrderByDescending(l => l.CreatedAt), // date_desc par défaut
        };

        return await query.ToListAsync();
    }


}
