using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Domain.Entities.Identity;

public class UserLogin : IdentityUserLogin<Guid>
{
    public User User { get; set; } = null!;
}