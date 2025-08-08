namespace rg.ms.auth.Contracts.Interfaces
{
    public interface IMultiTenant
    {
        public Guid? TenantId { get; set; }
    }
}
