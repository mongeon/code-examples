using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace Arbitres.Web.EndToEndTests;

public class AccessibilityTests(AppFixture app) : AppTest(app)
{
    [Theory]
    [InlineData("/", ColorScheme.Light)]
    [InlineData("/", ColorScheme.Dark)]
    [InlineData("/connexion", ColorScheme.Light)]
    [InlineData("/connexion", ColorScheme.Dark)]
    public async Task Aucune_erreur_d_accessibilite(string path, ColorScheme colorScheme)
    {
        await Page.EmulateMediaAsync(new() { ColorScheme = colorScheme });
        await Page.GotoAsync(path);
        // axe ignore le contraste des boutons désactivés, on attend donc qu'ils soient actifs.
        await Expect(Page.GetByRole(AriaRole.Button).First).ToBeEnabledAsync();

        var results = await Page.RunAxe();

        Assert.Empty(results.Violations.Select(v => $"{v.Id} : {v.Nodes[0].Target}"));
    }
}
