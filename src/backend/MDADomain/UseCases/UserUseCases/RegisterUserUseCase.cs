using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Helpers;
using MDADomain.Services;

namespace MDADomain.UseCases.UserUseCases;

public class RegisterUserUseCase(IRepositoryFactory repositoryFactory, IGeoCodingService geoCodingService, IEmailService emailService)
{
    public async Task<User> ExecuteAsync(RegisterUserDto dto)
    {
        var userRepository = repositoryFactory.UserRepository();

        await CheckBusinessRules(userRepository, dto);

        // Géocodage de l'adresse — retourne (0, 0) si indisponible
        var (latitude, longitude) = await geoCodingService.GeocodeAsync(dto.Street, dto.City, dto.PostalCode);

        var user = new User
        {
            Username  = dto.Username,
            Email     = dto.Email,
            FirstName = dto.FirstName,
            LastName  = dto.LastName,
            Phone     = dto.Phone,
            Street    = dto.Street,
            City      = dto.City,
            PostalCode = dto.PostalCode,
            Latitude  = latitude,
            Longitude = longitude
        };

        var createdUser = await userRepository.CreateAsync(user);
        await repositoryFactory.SaveChangesAsync();

        await repositoryFactory.MDAUserRepository()
            .AddUserAsync(dto.Email, dto.Username, dto.Password, createdUser);
        await repositoryFactory.SaveChangesAsync();

        await emailService.SendEmailAsync(new ContactRequestDto
        {
            Email   = createdUser.Email,
            Object  = "Bienvenue sur Main dans l'Amiens !",
            Message = EmailTemplateBuilder.Build(
                pageTitle:      "Bienvenue sur Main dans l'Amiens",
                firstName:      createdUser.FirstName,
                bodyText:       "Votre compte a bien été créé. Nous sommes ravis de vous accueillir sur la plateforme Main dans l'Amiens, où vous pouvez proposer et emprunter du matériel entre voisins.",
                infoBoxTitle:   "Votre compte",
                infoBoxContent: $"Nom d'utilisateur : <strong>{createdUser.Username}</strong><br/>Email : <strong>{createdUser.Email}</strong>",
                closingText:    "À très bientôt sur la plateforme !"
            )
        });

        return createdUser;
    }

    private static async Task CheckBusinessRules(IUserRepository userRepository, RegisterUserDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(dto.Username);
        ArgumentNullException.ThrowIfNull(dto.Email);
        ArgumentNullException.ThrowIfNull(dto.Password);

        if (await userRepository.EmailExistsAsync(dto.Email))
            throw new DuplicateEmailException();

        if (await userRepository.UsernameExistsAsync(dto.Username))
            throw new DuplicateUsernameException();
    }
}
