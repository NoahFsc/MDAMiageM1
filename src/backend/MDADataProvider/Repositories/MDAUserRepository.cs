using MDADataProviders.Data;
using MDADataProviders.Entities;
using MDADomain.DataAdapters;
using MDADomain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace MDADataProviders.Repositories;

public class MDAUserRepository(MDADbContext context, UserManager<MDAUser> userManager, ILogger<MDAUserRepository> logger)  : Repository<IMDAUser>(context), IMDAUserRepository
{
    public async Task<IMDAUser?> AddUserAsync(string email, string userName, string password, User? user)
    {
        MDAUser mdaUser = new MDAUser { UserName = userName, Email = email, User = user };
        IdentityResult result = await userManager.CreateAsync(mdaUser, password);

        if (!result.Succeeded)
        {
            logger.LogError("Échec de création MDAUser pour {Email}. Erreurs: {Errors}",
                email, string.Join(", ", result.Errors.Select(e => $"{e.Code}: {e.Description}")));
            return null;
        }

        await Context.SaveChangesAsync();
        return mdaUser;
    }

    public async Task<IMDAUser?> FindByEmailAsync(string email)
    {
        return await userManager.FindByEmailAsync(email);
    }

    public async Task UpdateAsync(IMDAUser entity, string userName, string email)
    {
        MDAUser user = (MDAUser)entity;
        user.UserName = userName;
        user.Email = email;
        await userManager.UpdateAsync(user);
        await Context.SaveChangesAsync();
    }

    public new async Task<int> DeleteAsync(long id)
    {
        User? user = Context.Users!.Find(id);
        MDAUser? mdaUser = await userManager.FindByEmailAsync(user!.Email);
        if (mdaUser!=null)
        {
            await userManager.DeleteAsync(mdaUser);
            int res=await Context.SaveChangesAsync();
            return 1;
        }
        return 0;
    }

    public async Task<bool> CheckPasswordAsync(IMDAUser user, string password)
    {
        MDAUser u = (MDAUser)user;
        return await userManager.CheckPasswordAsync(u, password);
    }

    public async Task<string> GeneratePasswordResetTokenAsync(IMDAUser user)
    {
        MDAUser u = (MDAUser)user;
        return await userManager.GeneratePasswordResetTokenAsync(u);
    }

    public async Task<bool> ResetPasswordAsync(IMDAUser user, string token, string newPassword)
    {
        MDAUser u = (MDAUser)user;
        IdentityResult result = await userManager.ResetPasswordAsync(u, token, newPassword);
        return result.Succeeded;
    }
}
