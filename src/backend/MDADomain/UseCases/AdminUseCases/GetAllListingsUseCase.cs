using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;

namespace MDADomain.UseCases.AdminUseCases;

/// <summary>
/// Cas d'utilisation pour récupérer toutes les annonces.
/// Destiné aux administrateurs. La recherche et le filtrage sont gérés côté frontend.
/// </summary>
public class GetAllListingsUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<List<ListingResponseDto>> ExecuteAsync()
    {
        var listings = await repositoryFactory.ListingRepository().FindAllAsync();

        return listings
            .OrderBy(l => l.Status == ListingStatus.PENDING ? 0 : 1)
            .ThenByDescending(l => l.CreatedAt)
            .Select(l => new ListingResponseDto
        {
            Id      = l.Id,
            Title   = l.Title,
            Details = l.Details,
            Owner = new UserPublicDto
            {
                Id             = l.Owner.Id,
                Username       = l.Owner.Username,
                FirstName      = l.Owner.FirstName,
                LastName       = l.Owner.LastName,
                AvatarPhotoUrl = l.Owner.AvatarPhoto?.Url,
                Longitude      = l.Owner.Longitude,
                Latitude       = l.Owner.Latitude,
            },
            Category = new CategoryDto
            {
                Id    = l.Category.Id,
                Label = l.Category.Label,
            },
            CreatedAt = l.CreatedAt,
            Status    = l.Status.ToString(),
            Type      = l.Type.ToString(),
            Photos    = l.Photos?.Select(p => new PhotoDto
            {
                Id    = p.Id,
                Url   = p.Url,
                Index = p.Index,
            }).OrderBy(p => p.Index).ToList() ?? [],
            Depots    = l.Depots.Select(d => d.ToString()).ToList(),
            Timeslots = l.Timeslots.Select(t => t.ToString()).ToList(),
            DistanceKm = null,
        }).ToList();
    }
}
