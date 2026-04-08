using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UserUseCases;

public class GetUserByIdUseCase (IRepositoryFactory repositoryFactory)
{
    public async Task<UserPublicDto> ExecuteAsync(long userId, bool isAdmin = false)
    {
        var userRepository = repositoryFactory.UserRepository();
        var user = await userRepository.FindAsync(userId);

        CheckBusinessRules(user, isAdmin);

        var average = await repositoryFactory.BookingRepository().GetAverageRatingForUserAsync(userId);

        return new UserPublicDto
        {
            Id = user!.Id,
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName,
            AvatarPhotoUrl = user.AvatarPhoto?.Url,
            Phone = user.Phone,
            Longitude = user.Longitude,
            Latitude = user.Latitude,
            City = user.City,
            CreatedAt = user.CreatedAt,
            AverageRating = average
        };
    }

    private static void CheckBusinessRules(User? user, bool isAdmin = false)
    {
        if (user == null)
            throw new UserNotFoundException();

        if (user.Status == UserStatus.BLOCKED && !isAdmin)
            throw new UserBlockedException();
    }

}
