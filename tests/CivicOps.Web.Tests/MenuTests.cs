using CivicOps.Web.Data;

namespace CivicOps.Web.Tests;

public class MenuTests(TestApp app) : IClassFixture<TestApp>
{
    // MudNavLink renders a div with no href when OnClick is set, which left the phone menu open after a tap.
    // Real links let the Responsive drawer close itself on navigation below its breakpoint.
    private static void AssertNavLink(string html, string href) =>
        Assert.Matches($"<a[^>]*href=\"{href}\"[^>]*mud-nav-link|<a[^>]*mud-nav-link[^>]*href=\"{href}\"", html);

    [Fact]
    public async Task Menu_items_are_real_links()
    {
        var client = await app.SignInAsync(Roles.Admin);
        var html = await client.GetStringAsync("/requests");
        AssertNavLink(html, "/");
        AssertNavLink(html, "/requests");
        AssertNavLink(html, "/districts");
        AssertNavLink(html, "/admin");
        Assert.DoesNotContain("CloseDrawer", html);
    }
}
