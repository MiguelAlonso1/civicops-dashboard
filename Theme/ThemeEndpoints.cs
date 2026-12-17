namespace CivicOps.Web.Theme;

public static class ThemeEndpoints
{
    /// <summary>Parent domain shared with the live demos (ops., inventory.), so one theme choice applies to all of them.</summary>
    public const string SharedCookieDomain = "alonsomiguel.com";

    /// <summary>GET /theme/{mode}?returnUrl=/ stores the explicit choice in a cookie, then redirects (local URLs only).</summary>
    public static void MapThemeEndpoint(this WebApplication app) =>
        app.MapGet("/theme/{mode}", (string mode, string? returnUrl, HttpContext ctx) =>
        {
            if (mode is "light" or "dark")
            {
                var domain = CookieDomainFor(ctx.Request.Host.Host);
                if (domain is not null)
                {
                    // Drop the older host-only cookie so it can't shadow the shared one.
                    ctx.Response.Cookies.Delete(AppTheme.CookieName, new CookieOptions { Path = "/" });
                }
                ctx.Response.Cookies.Append(AppTheme.CookieName, mode, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    Path = "/",
                    Domain = domain,
                    SameSite = SameSiteMode.Lax,
                    Secure = ctx.Request.IsHttps,
                    IsEssential = true
                });
            }
            var target = !string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith('/')
                && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\") ? returnUrl : "/";
            return Results.LocalRedirect(target);
        }).AllowAnonymous().ExcludeFromDescription(); // the login page toggle must work before sign-in (fallback policy requires a user)

    /// <summary>The shared parent domain on alonsomiguel.com and its subdomains; null (host-only cookie) anywhere else, such as localhost.</summary>
    public static string? CookieDomainFor(string host) =>
        host.Equals(SharedCookieDomain, StringComparison.OrdinalIgnoreCase)
        || host.EndsWith("." + SharedCookieDomain, StringComparison.OrdinalIgnoreCase)
            ? SharedCookieDomain
            : null;
}
