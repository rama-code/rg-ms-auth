using rg.ms.auth.Data.Services;

namespace rg.ms.auth
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
        {
            var tenantClaim = context.User?.FindFirst("tenant")?.Value;

            if (Guid.TryParse(tenantClaim, out var tenantId))
            {
                tenantContext.TenantId = tenantId;
            }

            await _next(context);
        }
    }

}
