using MDADomain.Entities;
using Microsoft.AspNetCore.Identity;

namespace MDADataProviders.Entities;

public class MDAUser : IdentityUser, IMDAUser
{
    [PersonalData]
    public User? User { get; set; }
    [PersonalData]
    public long? UserId { get; set; }
}
