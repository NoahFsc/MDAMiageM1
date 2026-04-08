using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.UserUseCases;

public class UpdatePasswordUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Réinitialise le mot de passe d'un utilisateur via le token reçu par email.
    /// </summary>
    public async Task ExecuteAsync(UpdatePasswordDto dto)
    {
        CheckBusinessRules(dto);
        var mdaUser = await repositoryFactory.MDAUserRepository().FindByEmailAsync(dto.Email);
        if (mdaUser == null)
            throw new UserNotFoundException("Aucun utilisateur trouvé avec cet email.");

        var decodedToken = Uri.UnescapeDataString(dto.Token);
        var success = await repositoryFactory.MDAUserRepository().ResetPasswordAsync(mdaUser, decodedToken, dto.NewPassword);
        if (!success)
            throw new InvalidTokenException("Token invalide ou expiré.");
    }

    private void CheckBusinessRules(UpdatePasswordDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(dto.Email);
        ArgumentNullException.ThrowIfNull(dto.Token);
        ArgumentNullException.ThrowIfNull(dto.NewPassword);
        ArgumentNullException.ThrowIfNull(dto.ConfirmPassword);

        if (dto.NewPassword != dto.ConfirmPassword)
            throw new ArgumentException("Le mot de passe et sa confirmation ne correspondent pas.");
    }
}
