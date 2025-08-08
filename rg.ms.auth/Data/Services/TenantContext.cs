namespace rg.ms.auth.Data.Services
{
    public class TenantContext : ITenantContext
    {
        public Guid? TenantId { get; set; }
    }
}
