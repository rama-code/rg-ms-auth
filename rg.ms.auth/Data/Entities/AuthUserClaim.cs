using Microsoft.AspNetCore.Identity;
using rg.ms.auth.Contracts.Interfaces;

namespace rg.ms.auth.Data.Entities
{
    public class AuthUserClaim : IdentityUserClaim<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
    }
}
