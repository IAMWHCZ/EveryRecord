using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Domain.Entities.Identity;

public class UserToken : IdentityUserToken<Guid>
{
    public User User { get; set; } = null!;
}