using MDADomain.Dtos;
using MDADomain.Entities;

namespace MDADomain.DataAdapters;

/// <summary>
/// Interface du repository pour l'entité User
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>
    /// Recherche les utilisateurs avec filtrage et pagination côté base de données.
    /// </summary>
    Task<(List<User> Items, int TotalCount)> SearchUsersAsync(UserFilterDto filter);

    /// <summary>
    /// Trouve un utilisateur par son nom d'utilisateur
    /// </summary>
    /// <param name="username">Nom d'utilisateur</param>
    /// <returns>L'utilisateur trouvé ou null</returns>
    Task<User?> FindByUsernameAsync(string username);

    /// <summary>
    /// Trouve un utilisateur par son email
    /// </summary>
    /// <param name="email">Email de l'utilisateur</param>
    /// <returns>L'utilisateur trouvé ou null</returns>
    Task<User?> FindByEmailAsync(string email);

    /// <summary>
    /// Vérifie si un nom d'utilisateur existe déjà
    /// </summary>
    /// <param name="username">Nom d'utilisateur à vérifier</param>
    /// <returns>True si le nom d'utilisateur existe</returns>
    Task<bool> UsernameExistsAsync(string username);

    /// <summary>
    /// Vérifie si un email existe déjà
    /// </summary>
    /// <param name="email">Email à vérifier</param>
    /// <returns>True si l'email existe</returns>
    Task<bool> EmailExistsAsync(string email);
}
