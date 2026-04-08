using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UserUseCases;

public class GetUserAccountUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<UserAccountDto> ExecuteAsync(long userId)
    {
        var userRepository = repositoryFactory.UserRepository();
        var user = await userRepository.FindAsync(userId);

        var average = await repositoryFactory.BookingRepository().GetAverageRatingForUserAsync(userId);

        CheckBusinessRules(user);

        return new UserAccountDto
        {
            Id = user!.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Phone = user.Phone,
            Street = user.Street,
            City = user.City,
            PostalCode = user.PostalCode,
            Status = user.Status,
            AvatarPhotoUrl = user.AvatarPhoto?.Url,
            Longitude = user.Longitude,
            Latitude = user.Latitude,
            AverageRating = average,
            CreatedAt = user.CreatedAt
        };
    }

    private static void CheckBusinessRules(User? user)
    {
        if (user == null)
            throw new UserNotFoundException();

        if (user.Status == UserStatus.BLOCKED)
            throw new UserBlockedException();
    }
}
