using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Helpers;
using MDADomain.Services;

namespace MDADomain.UseCases.UserUseCases;

public class DeleteUserUseCase(IRepositoryFactory repositoryFactory, IEmailService? emailService = null)
{
    public async Task ExecuteAsync(long userId, DeleteUserDto dto, bool isAdmin = false)
    {
        var userRepository = repositoryFactory.UserRepository();
        var user = await userRepository.FindAsync(userId);

        var passwordValid = false;
        if (!isAdmin && user != null)
        {
            var mdaUser = await repositoryFactory.MDAUserRepository().FindByEmailAsync(user.Email);
            passwordValid = mdaUser != null
                            && await repositoryFactory.MDAUserRepository()
                                .CheckPasswordAsync(mdaUser, dto.Password);
        }

        CheckBusinessRules(user, isAdmin, passwordValid);

        user!.Status = UserStatus.BLOCKED;

        if (isAdmin && !string.IsNullOrWhiteSpace(dto.Reason))
            user.DeletionReason = dto.Reason;

        await userRepository.UpdateAsync(user);
        await repositoryFactory.SaveChangesAsync();

        if (isAdmin && emailService != null)
            await emailService.SendEmailAsync(new ContactRequestDto
            {
                Email   = user.Email,
                Object  = "Votre compte a été suspendu – Main dans l'Amiens",
                Message = EmailTemplateBuilder.Build(
                    pageTitle:      "Suspension de votre compte",
                    firstName:      user.FirstName,
                    bodyText:       "Un administrateur a suspendu votre compte sur la plateforme Main dans l'Amiens.",
                    infoBoxTitle:   "Compte suspendu",
                    infoBoxContent: "Votre accès à la plateforme a été bloqué. Si vous pensez qu'il s'agit d'une erreur, veuillez contacter notre support.",
                    closingText:    "L'équipe Main dans l'Amiens"
                )
            });
    }

    private static void CheckBusinessRules(User? user, bool isAdmin, bool passwordValid)
    {
        if (user == null)
            throw new UserNotFoundException();

        if (!isAdmin && !passwordValid)
            throw new InvalidCredentialsException();
    }
}
