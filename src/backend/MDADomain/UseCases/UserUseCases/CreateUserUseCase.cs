using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;

namespace MDADomain.UseCases.UserUseCases;

public class CreateUserUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<User> ExecuteAsync(string email, string username, string password, User user)
    {
        IUserRepository userRepository = repositoryFactory.UserRepository();
        User createdUser = await userRepository.CreateAsync(user);
        await repositoryFactory.SaveChangesAsync();
        return createdUser;
    }
}
