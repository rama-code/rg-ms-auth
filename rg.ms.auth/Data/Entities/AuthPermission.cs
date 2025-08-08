using rg.ms.auth.Contracts.Interfaces;

namespace rg.ms.auth.Data.Entities
{
    public class AuthPermission : IMultiTenant
    {
        public Guid Id { get; set; }
        public required string Name { get; set; } 
        public required string DisplayName { get; set; }
        public Guid? TenantId { get; set; }
    }
}
