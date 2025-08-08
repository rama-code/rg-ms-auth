using System.Security;
using rg.ms.auth.Contracts.Interfaces;

namespace rg.ms.auth.Data.Entities
{
    public class AuthUserPermission : IMultiTenant
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid PermissionId { get; set; }

        public Guid? TenantId { get; set; }

        public required Auth User { get; set; }
        public required AuthPermission Permission { get; set; }
    }
}
