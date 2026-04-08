using MDADomain.Entities;

namespace MDADomain.DataAdapters;

public interface IMDAUserRepository
{
    // Manque le lien vers l'entité User (de l'appli) la fin du AddUserAsync
    Task<IMDAUser?> AddUserAsync(string email, string userName, string password, User? user);
    Task<IMDAUser?> FindByEmailAsync(string email);
    Task UpdateAsync(IMDAUser entity, string userName, string email);
    public Task<bool> CheckPasswordAsync(IMDAUser user, string password);
    Task<string> GeneratePasswordResetTokenAsync(IMDAUser user);
    Task<bool> ResetPasswordAsync(IMDAUser user, string token, string newPassword);
}
