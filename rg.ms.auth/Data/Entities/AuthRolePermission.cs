using System.Security;
using rg.ms.auth.Contracts.Interfaces;

namespace rg.ms.auth.Data.Entities
{
    public class AuthRolePermission : IMultiTenant
    {
        public Guid Id { get; set; }
        public Guid RoleId { get; set; }
        public Guid PermissionId { get; set; }

        public Guid? TenantId { get; set; }

        public required AuthRole Role { get; set; }
        public required AuthPermission Permission { get; set; }
    }
}
