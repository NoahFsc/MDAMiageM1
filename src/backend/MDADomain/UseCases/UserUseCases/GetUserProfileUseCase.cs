using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.BookingUseCases;

namespace MDADomain.UseCases.UserUseCases;

public class GetUserProfileUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<UserProfileDto> ExecuteAsync(long userId)
    {
        var userRepository = repositoryFactory.UserRepository();
        var user = await userRepository.FindAsync(userId);

        CheckBusinessRules(user);

        var average = await repositoryFactory.BookingRepository().GetAverageRatingForUserAsync(userId);

        return new UserProfileDto
        {
            Id = user!.Id,
            Username = user.Username,
            AvatarPhotoUrl = user.AvatarPhoto?.Url,
            AverageRating = average
        };
    }

    private static void CheckBusinessRules(User? user)
    {
        if (user == null)
            throw new UserNotFoundException();
    }
}
