using System;
using System.Reflection;
using System.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using rg.ms.auth.Contracts.Interfaces;
using rg.ms.auth.Data.Entities;
using rg.ms.auth.Data.Services;

namespace rg.ms.auth.Data
{
    public class AuthDbContext : 
    IdentityDbContext<
    Auth,
    AuthRole,
    Guid,
    AuthUserClaim,
    AuthUserRole,
    AuthUserLogin,
    AuthRoleClaim,
    AuthUserToken
    >
    {
        private readonly ITenantContext _tenantContext;
        public AuthDbContext(DbContextOptions<AuthDbContext> options, ITenantContext tenantContext)
        : base(options)
        {
            _tenantContext = tenantContext;
        }

        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
            
        }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Auth>().ToTable("Users");
            builder.Entity<AuthRole>().ToTable("Roles");
            builder.Entity<AuthUserRole>().ToTable("UserRoles");
            builder.Entity<AuthUserClaim>().ToTable("UserClaims");
            builder.Entity<AuthUserLogin>().ToTable("UserLogins");
            builder.Entity<AuthRoleClaim>().ToTable("RoleClaims");
            builder.Entity<AuthUserToken>().ToTable("UserTokens");
            builder.Entity<AuthPermission>().ToTable("Permissions");
            builder.Entity<AuthRolePermission>().ToTable("RolePermissions");
            builder.Entity<AuthUserPermission>().ToTable("UserPermissions");
            builder.UseOpenIddict();

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(IMultiTenant).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(AuthDbContext)
                        .GetMethod(nameof(SetTenantFilter), BindingFlags.NonPublic | BindingFlags.Instance)
                        ?.MakeGenericMethod(entityType.ClrType);

                    method?.Invoke(this, new object[] { builder });
                }
            }
        }

        private void SetTenantFilter<T>(ModelBuilder builder) where T : class, IMultiTenant
        {
            builder.Entity<T>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        }

    }
}
