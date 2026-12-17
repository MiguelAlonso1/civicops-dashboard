using System.Net;
using CivicOps.Web.Theme;

namespace CivicOps.Web.Tests;

public class ThemeTests(TestApp app) : IClassFixture<TestApp>
{
    private async Task<string> LoginHtml(string? cookie = null)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/login");
        if (cookie is not null) req.Headers.TryAddWithoutValidation("Cookie", cookie);
        var res = await app.NewClient().SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        return await res.Content.ReadAsStringAsync();
    }

    [Fact]
    public async Task No_choice_follows_the_system_from_the_first_paint()
    {
        var html = await LoginHtml();
        Assert.Contains("class=\"theme-system\"", html);
        Assert.Contains("mud-theme-provider-system-light", html);
        Assert.Contains("@media (prefers-color-scheme: light)", html);
        Assert.Contains("media=\"(prefers-color-scheme: light)\" content=\"#F8FAFC\"", html);
        Assert.Contains("href=\"/theme/light?returnUrl=%2Flogin\"", html);
        Assert.Contains("href=\"/theme/dark?returnUrl=%2Flogin\"", html);
        Assert.Contains("system-dark-only", html);
        Assert.Contains("system-light-only", html);
    }

    [Theory]
    [InlineData("light", "#F8FAFC", "/theme/dark?returnUrl=%2Flogin")]
    [InlineData("dark", "#0B1120", "/theme/light?returnUrl=%2Flogin")]
    public async Task Saved_choice_is_fixed(string mode, string color, string toggleHref)
    {
        var html = await LoginHtml($"theme={mode}");
        Assert.DoesNotContain("theme-system", html);
        Assert.DoesNotContain("mud-theme-provider-system-light", html);
        Assert.DoesNotContain("system-dark-only", html);
        Assert.Contains($"<meta name=\"theme-color\" content=\"{color}\"", html);
        Assert.Contains($"color-scheme:{mode}", html);
        Assert.Contains($"href=\"{toggleHref}\"", html);
    }

    [Fact]
    public async Task Endpoint_on_localhost_sets_a_host_only_cookie()
    {
        var res = await app.NewClient().GetAsync("/theme/dark?returnUrl=%2Flogin");
        Assert.Equal(HttpStatusCode.Redirect, res.StatusCode);
        Assert.Equal("/login", res.Headers.Location?.OriginalString);
        var cookie = Assert.Single(res.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("theme=dark", cookie);
        Assert.DoesNotContain("domain=", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Endpoint_on_the_site_domain_shares_the_cookie_with_the_portfolio()
    {
        var res = await app.NewClient().GetAsync("https://ops.alonsomiguel.com/theme/light?returnUrl=%2Flogin");
        var cookies = res.Headers.GetValues("Set-Cookie").ToList();
        Assert.Contains(cookies, c => c.StartsWith("theme=light") && c.Contains("domain=alonsomiguel.com", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(cookies, c => c.StartsWith("theme=;") && !c.Contains("domain=", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("ops.alonsomiguel.com", "alonsomiguel.com")]
    [InlineData("alonsomiguel.com", "alonsomiguel.com")]
    [InlineData("localhost", null)]
    [InlineData("notalonsomiguel.com", null)]
    public void Cookie_domain_only_for_the_site_and_its_subdomains(string host, string? expected) =>
        Assert.Equal(expected, ThemeEndpoints.CookieDomainFor(host));
}
