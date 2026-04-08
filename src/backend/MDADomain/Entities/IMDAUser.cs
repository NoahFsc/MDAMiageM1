namespace MDADomain.Entities;

public interface IMDAUser
{
    long ? UserId { get; set; }
    User? User { get; set; }
}
