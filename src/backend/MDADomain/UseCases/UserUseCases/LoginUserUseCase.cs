using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UserUseCases;

public class LoginUserUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<User> ExecuteAsync(LoginUserDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var userRepository = repositoryFactory.UserRepository();
        var user = await userRepository.FindByEmailAsync(dto.Email);

        CheckBusinessRules(dto, user);

        // Vérification du mot de passe via Identity
        var mdaUser = await repositoryFactory.MDAUserRepository().FindByEmailAsync(dto.Email);
        if (mdaUser == null)
            throw new InvalidCredentialsException();

        var passwordValid = await repositoryFactory.MDAUserRepository().CheckPasswordAsync(mdaUser, dto.Password);
        return (!passwordValid ? throw new InvalidCredentialsException() : user)!;
    }

    private static void CheckBusinessRules(LoginUserDto dto, User? user)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(dto.Email);
        ArgumentNullException.ThrowIfNull(dto.Password);

        if (user == null)
            throw new InvalidCredentialsException();

        if (user.Status == UserStatus.BLOCKED)
            throw new UserBlockedException();
    }
}
