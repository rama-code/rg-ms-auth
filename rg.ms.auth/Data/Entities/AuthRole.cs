using Microsoft.AspNetCore.Identity;
using rg.ms.auth.Contracts.Interfaces;

namespace rg.ms.auth.Data.Entities
{
    public class AuthRole : IdentityRole<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
    }
}
