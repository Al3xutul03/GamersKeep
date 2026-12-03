using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Repository.Enums.Behaviours;
using Repository.Repositories.Abstractions;
using System.Security.Claims;

namespace Application.Security;

/// <summary>
/// Server-side cookie authentication event handlers ensuring user existence,
/// soft-delete checks, live synchronization of the Admin role claim, and proper 403 responses.
/// </summary>
public static class AdminCookieValidator
{
    public static async Task ValidatePrincipalAsync(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var userIdClaim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!ulong.TryParse(userIdClaim, out var userId))
        {
            await RejectAndSignOutAsync(context);
            return;
        }

        var userRepository = context.HttpContext.RequestServices.GetService<IUserRepository>();
        if (userRepository == null)
        {
            return;
        }

        var user = await userRepository.GetByIdAsync(userId, IncludeBehaviour.NoInclude);
        if (user == null || user.DeletedAt != null)
        {
            await RejectAndSignOutAsync(context);
            return;
        }

        var cookieIsAdmin = principal.IsInRole(AdminAuthorizationPolicies.AdminRole);
        var currentName = principal.FindFirstValue(ClaimTypes.Name);
        var currentEmail = principal.FindFirstValue(ClaimTypes.Email);

        if (cookieIsAdmin != user.IsAdmin || currentName != user.Name || currentEmail != user.Email)
        {
            var updatedClaims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.Email, user.Email),
            };

            if (user.IsAdmin)
            {
                updatedClaims.Add(new Claim(ClaimTypes.Role, AdminAuthorizationPolicies.AdminRole));
            }

            var updatedIdentity = new ClaimsIdentity(updatedClaims, CookieAuthenticationDefaults.AuthenticationScheme);
            context.ReplacePrincipal(new ClaimsPrincipal(updatedIdentity));
            context.ShouldRenew = true;
        }
    }

    public static Task HandleAccessDeniedAsync(RedirectContext<CookieAuthenticationOptions> context)
    {
        var request = context.Request;
        var isNonGetOrHead = !HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method);
        var acceptsJson = request.Headers.Accept.Any(h => h != null && h.Contains("application/json", StringComparison.OrdinalIgnoreCase));
        var isAjax = string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

        if (isNonGetOrHead || acceptsJson || isAjax)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    }

    private static async Task RejectAndSignOutAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
