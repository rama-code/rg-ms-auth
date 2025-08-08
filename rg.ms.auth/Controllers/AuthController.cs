using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Server.AspNetCore;
using rg.ms.auth.Data.Entities;
using static OpenIddict.Abstractions.OpenIddictConstants;
using OpenIddict.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore;

namespace rg.ms.auth.Controllers
{
    [ApiController]
    public class AuthController : Controller
    {
        private readonly SignInManager<Auth> _signInManager;
        private readonly UserManager<Auth> _userManager;

        public AuthController(SignInManager<Auth> signInManager, UserManager<Auth> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpPost("~/connect/token"), Produces("application/json")]
        public async Task<IActionResult> Exchange()
        {
            var request = HttpContext.GetOpenIddictServerRequest();

            if (request == null)
                throw new InvalidOperationException("OpenIddict request cannot be retrieved.");

            ClaimsPrincipal principal;

            // Grant Type: Password
            if (request.IsPasswordGrantType())
            {
                var user = await _userManager.FindByNameAsync(request.Username!);
                if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password!))
                    return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

                var identity = new ClaimsIdentity(
                    OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                    Claims.Name, Claims.Role);

                identity.AddClaim(Claims.Subject, user.Id.ToString());
                identity.AddClaim(Claims.Name, user.UserName!);

                // Add roles (optional)
                var roles = await _userManager.GetRolesAsync(user);
                foreach (var role in roles)
                    identity.AddClaim(Claims.Role, role);

                // Set scopes
                identity.SetScopes(request.GetScopes());
                identity.SetResources("resource_api");

                principal = new ClaimsPrincipal(identity);
            }

            // Grant Type: Refresh Token
            else if (request.IsRefreshTokenGrantType())
            {
                var result = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
                principal = result.Principal!;

                if (principal == null)
                    return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

                // Optional: re-check user status, expiry, etc.
                var userId = principal.GetClaim(Claims.Subject);
                var user = await _userManager.FindByIdAsync(userId!);
                if (user == null || !await _userManager.IsEmailConfirmedAsync(user))
                    return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            else
            {
                throw new NotSupportedException("The specified grant type is not supported.");
            }

            return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }
    }


}
