using Microsoft.Playwright;

namespace Arbitres.Web.EndToEndTests;

public class GameTests(AppFixture app) : AppTest(app)
{
    [Fact]
    public async Task Un_arbitre_se_connecte_et_se_propose()
    {
        await Page.GotoAsync("/");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Se connecter" }).ClickAsync();

        await Page.GetByLabel("Nom").FillAsync("Camille");
        await Page.GetByLabel("Mot de passe").FillAsync("demo");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Se connecter" }).ClickAsync();

        var game = Page.GetByRole(AriaRole.Article, new() { Name = "Aigles @ Capitales" });
        await game.GetByRole(AriaRole.Button, new() { Name = "Me proposer" }).ClickAsync();
        await Expect(game).ToContainTextAsync("Vous êtes assigné à ce match.");

        // Le choix est encore là après avoir rechargé la page.
        await Page.ReloadAsync();
        await Expect(game).ToContainTextAsync("Vous êtes assigné à ce match.");
    }

    [Fact]
    public async Task Le_lien_du_match_est_copie()
    {
        await Context.GrantPermissionsAsync(["clipboard-read", "clipboard-write"]);
        await Page.GotoAsync("/");

        var game = Page.GetByRole(AriaRole.Article, new() { Name = "Blue Jays @ Expos" });
        await game.GetByRole(AriaRole.Button, new() { Name = "Copier le lien" }).ClickAsync();
        await Expect(game.GetByRole(AriaRole.Status)).ToHaveTextAsync("Lien copié");

        var link = await Page.EvaluateAsync<string>("navigator.clipboard.readText()");
        Assert.Equal("https://arbitres.example/matchs/1", link);
    }
}
