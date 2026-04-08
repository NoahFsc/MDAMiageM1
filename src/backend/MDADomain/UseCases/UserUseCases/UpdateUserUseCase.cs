using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Helpers;
using MDADomain.Services;

namespace MDADomain.UseCases.UserUseCases;

public class UpdateUserUseCase(IRepositoryFactory repositoryFactory, IGeoCodingService geoCodingService, IEmailService? emailService = null)
{
    public async Task<User> ExecuteAsync(long userId, UpdateUserDto dto, bool isAdmin = false)
    {
        var userRepository = repositoryFactory.UserRepository();
        var existingUser = await userRepository.FindAsync(userId);

        CheckBusinessRules(dto, existingUser, isAdmin);

        var oldEmail = existingUser!.Email;

        existingUser!.FirstName = dto.FirstName ?? existingUser.FirstName;
        existingUser.LastName   = dto.LastName   ?? existingUser.LastName;
        existingUser.Phone      = dto.Phone      ?? existingUser.Phone;
        existingUser.Email      = dto.Email      ?? existingUser.Email;

        if (isAdmin && dto.Status.HasValue)
            existingUser.Status = dto.Status.Value;

        // Recalcul des coordonnées si au moins un champ d'adresse est modifié
        bool addressChanged = dto.Street != null || dto.City != null || dto.PostalCode != null;

        existingUser.Street     = dto.Street     ?? existingUser.Street;
        existingUser.City       = dto.City       ?? existingUser.City;
        existingUser.PostalCode = dto.PostalCode ?? existingUser.PostalCode;

        if (addressChanged)
        {
            var (lat, lon) = await geoCodingService.GeocodeAsync(
                existingUser.Street, existingUser.City, existingUser.PostalCode);
            existingUser.Latitude  = lat != 0 || lon != 0 ? lat : null;
            existingUser.Longitude = lat != 0 || lon != 0 ? lon : null;
        }

        await userRepository.UpdateAsync(existingUser);
        await repositoryFactory.SaveChangesAsync();

        if (dto.Email != null && dto.Email != oldEmail)
        {
            var mdaUser = await repositoryFactory.MDAUserRepository().FindByEmailAsync(oldEmail);
            if (mdaUser != null)
                await repositoryFactory.MDAUserRepository().UpdateAsync(mdaUser, existingUser.Username, existingUser.Email);
        }

        if (isAdmin && emailService != null)
            await SendAdminUpdateEmailAsync(existingUser, dto);

        return existingUser;
    }

    private async Task SendAdminUpdateEmailAsync(User user, UpdateUserDto dto)
    {
        var changes = new List<string>();
        if (dto.FirstName != null)  changes.Add($"Prénom : <strong>{user.FirstName}</strong>");
        if (dto.LastName != null)   changes.Add($"Nom : <strong>{user.LastName}</strong>");
        if (dto.Phone != null)      changes.Add($"Téléphone : <strong>{user.Phone}</strong>");
        if (dto.Street != null || dto.City != null || dto.PostalCode != null)
            changes.Add($"Adresse : <strong>{user.Street}, {user.PostalCode} {user.City}</strong>");
        if (dto.Status.HasValue)    changes.Add($"Statut : <strong>{user.Status}</strong>");

        var infoBoxContent = changes.Count > 0
            ? string.Join("<br/>", changes)
            : "Les informations de votre compte ont été mises à jour.";

        await emailService!.SendEmailAsync(new ContactRequestDto
        {
            Email   = user.Email,
            Object  = "Votre compte a été modifié – Main dans l'Amiens",
            Message = EmailTemplateBuilder.Build(
                pageTitle:      "Modification de votre compte",
                firstName:      user.FirstName,
                bodyText:       "Un administrateur a apporté des modifications à votre compte sur la plateforme Main dans l'Amiens.",
                infoBoxTitle:   "Modifications effectuées",
                infoBoxContent: infoBoxContent,
                closingText:    "Si vous n'êtes pas à l'origine de cette demande ou si vous avez des questions, veuillez contacter notre support."
            )
        });
    }

    private static void CheckBusinessRules(UpdateUserDto dto, User? existingUser, bool isAdmin)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (existingUser == null)
            throw new UserNotFoundException();

        if (!isAdmin && dto.Status.HasValue)
            throw new UnauthorizedAccessException("Seul un administrateur peut modifier le statut d'un utilisateur.");
    }
}
