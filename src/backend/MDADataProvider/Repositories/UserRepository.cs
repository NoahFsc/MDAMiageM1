using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Dtos;
using MDADomain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité User
/// </summary>
public class UserRepository(MDADbContext context) : Repository<User>(context), IUserRepository
{
    /// <inheritdoc />
    public async Task<(List<User> Items, int TotalCount)> SearchUsersAsync(UserFilterDto filter)
    {
        var query = Context.Set<User>().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Query))
        {
            var search = filter.Query.Trim().ToLower();
            query = query.Where(u =>
                EF.Functions.Like(u.FirstName.ToLower(), $"%{search}%") ||
                EF.Functions.Like(u.LastName.ToLower(), $"%{search}%") ||
                EF.Functions.Like(u.Email.ToLower(), $"%{search}%"));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(u => u.Status == UserStatus.PENDING ? 0 : 1)
            .ThenBy(u => u.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <inheritdoc />
    public async Task<User?> FindByUsernameAsync(string username)
    {
        var users = await FindByConditionAsync(u => u.Username == username);
        return users.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<User?> FindByEmailAsync(string email)
    {
        var users = await FindByConditionAsync(u => u.Email == email);
        return users.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<bool> UsernameExistsAsync(string username)
    {
        var users = await FindByConditionAsync(u => u.Username == username);
        return users.Count > 0;
    }

    /// <inheritdoc />
    public async Task<bool> EmailExistsAsync(string email)
    {
        var users = await FindByConditionAsync(u => u.Email == email);
        return users.Count > 0;
    }
}
