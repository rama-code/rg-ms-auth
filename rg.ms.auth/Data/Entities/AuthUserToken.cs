using Microsoft.AspNetCore.Identity;
using rg.ms.auth.Contracts.Interfaces;

namespace rg.ms.auth.Data.Entities
{
    public class AuthUserToken : IdentityUserToken<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
    }
}
