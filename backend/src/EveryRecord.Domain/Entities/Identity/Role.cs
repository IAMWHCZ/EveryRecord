using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Domain.Entities.Identity;

public class Role : IdentityRole<Guid>
{
    public ICollection<UserRole> UserRoles { get; set; } = [];
    public ICollection<RoleClaim> RoleClaims { get; set; } = [];
}