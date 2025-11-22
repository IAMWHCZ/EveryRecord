using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Domain.Entities.Identity;

public class RoleClaim : IdentityRoleClaim<Guid>
{
    public Role? Role { get; set; }
}