using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions;

namespace MDADomain.UseCases.Security;

public class CreateMdaUserUseCase(IRepositoryFactory factory)
{
    public async Task<IMDAUser?> ExecuteAsync(string email, string username, string password, User? user)
    {
        await CheckBusinessRules(username, password, user);
        IMDAUser? userCree = await factory.MDAUserRepository().AddUserAsync(email, username, password, user);
        await factory.SaveChangesAsync();
        return userCree;
    }
    private async Task CheckBusinessRules(string username, string password, User? user)
    {
        ArgumentNullException.ThrowIfNull(username);
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(factory);

        // On vérifie que l'utilisateur existe
        if (user != null)
        {
            IUserRepository userRepository = factory.UserRepository();
            ArgumentNullException.ThrowIfNull(userRepository);
            List<User> existe = await userRepository.FindByConditionAsync(u => u.Id.Equals(user.Id));
            if (existe is { Count: 0 }) throw new MdaUserNotFoundException(user.Id+" - non trouvé");
        }
    }
}
