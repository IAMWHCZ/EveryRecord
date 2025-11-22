using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Domain.Entities.Identity;

public class UserClaim : IdentityUserClaim<Guid>
{
    public User User { get; set; } = null!;
}