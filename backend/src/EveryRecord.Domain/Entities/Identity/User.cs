using System.ComponentModel.DataAnnotations;
using EveryRecord.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Domain.Entities.Identity;

public class User:IdentityUser<Guid>
{
    [MaxLength(150)]
    public string? Nickname { get; set; }
    
    public ICollection<UserClaim> Claims { get; set; } = [];

    public ICollection<UserRole> UserRoles { get; set; } = [];

    public ICollection<UserLogin> UserLogins { get; set; } = [];

    public ICollection<UserToken> UserTokens { get; set; } = [];
}