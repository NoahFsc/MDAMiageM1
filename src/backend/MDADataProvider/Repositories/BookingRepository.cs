using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Dtos;
using MDADomain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité Booking
/// </summary>
public class BookingRepository(MDADbContext context) : Repository<Booking>(context), IBookingRepository

{
    public async Task<double?> GetAverageRatingForUserAsync(long userId)
    {
        var ratings = await Context.Bookings!
            .Where(b => b.Listing.OwnerId == userId && b.Note.HasValue)
            .Select(b => b.Note!.Value)
            .ToListAsync();

        if (ratings.Count == 0)
            return null;

        return ratings.Average();
    }

    public async Task<(List<Booking> Items, int TotalCount)> SearchReviewsAsync(ReviewFilterDto filter)
    {
        var query = Context.Bookings!
            .Include(b => b.Borrower)
            .Include(b => b.Listing)
                .ThenInclude(l => l.Owner)
            .Where(b => b.Note.HasValue)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Query))
        {
            var search = filter.Query.Trim().ToLower();
            query = query.Where(b =>
                (b.Comment != null && EF.Functions.Like(b.Comment.ToLower(), $"%{search}%")) ||
                EF.Functions.Like(b.Borrower.FirstName.ToLower(), $"%{search}%") ||
                EF.Functions.Like(b.Borrower.LastName.ToLower(), $"%{search}%") ||
                EF.Functions.Like(b.Listing.Owner.FirstName.ToLower(), $"%{search}%") ||
                EF.Functions.Like(b.Listing.Owner.LastName.ToLower(), $"%{search}%"));
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(b => b.ReviewDate)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
