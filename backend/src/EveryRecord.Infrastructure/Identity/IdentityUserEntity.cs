using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Infrastructure.Identity
{
    public class IdentityUserEntity : IdentityUser<Guid>
    {
        public string Nickname { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
