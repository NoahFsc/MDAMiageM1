using System.Linq.Expressions;
using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité Conversation
/// </summary>
public class ConversationRepository(MDADbContext context) : Repository<Conversation>(context), IConversationRepository
{
    /// <summary>
    /// Surcharge FindAsync pour inclure les propriétés de navigation
    /// </summary>
    public new async Task<Conversation?> FindAsync(long id)
    {
        return await Context.Set<Conversation>()
            .Include(c => c.Listing)
                .ThenInclude(l => l.Owner)
                    .ThenInclude(o => o.AvatarPhoto)
            .Include(c => c.Listing)
                .ThenInclude(l => l.Photos)
            .Include(c => c.Borrower)
                .ThenInclude(b => b.AvatarPhoto)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    /// <summary>
    /// Surcharge FindByConditionAsync pour inclure les propriétés de navigation
    /// </summary>
    public new async Task<List<Conversation>> FindByConditionAsync(Expression<Func<Conversation, bool>> condition)
    {
        return await Context.Set<Conversation>()
            .Include(c => c.Listing)
                .ThenInclude(l => l.Owner)
                    .ThenInclude(o => o.AvatarPhoto)
            .Include(c => c.Listing)
                .ThenInclude(l => l.Photos)
            .Include(c => c.Borrower)
                .ThenInclude(b => b.AvatarPhoto)
            .Where(condition)
            .ToListAsync();
    }
}
