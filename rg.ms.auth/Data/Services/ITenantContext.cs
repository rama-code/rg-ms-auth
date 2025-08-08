namespace rg.ms.auth.Data.Services
{
    public interface ITenantContext
    {
        Guid? TenantId { get; set; }
    }
}
