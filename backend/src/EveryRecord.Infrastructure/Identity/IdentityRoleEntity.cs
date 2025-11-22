using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Infrastructure.Identity
{
    public class IdentityRoleEntity : IdentityRole<Guid>
    {
        public string Description { get; set; }
    }
}
