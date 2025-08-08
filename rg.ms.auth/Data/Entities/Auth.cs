using Microsoft.AspNetCore.Identity;
using rg.ms.auth.Contracts.Interfaces;

namespace rg.ms.auth.Data.Entities
{
    public class Auth : IdentityUser<Guid>, IMultiTenant
    {
        public string? FullName { get; set; }
        public Guid? TenantId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
    }
}
