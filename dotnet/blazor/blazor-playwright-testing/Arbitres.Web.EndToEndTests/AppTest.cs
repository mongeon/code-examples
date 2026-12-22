using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace Arbitres.Web.EndToEndTests;

// PageTest ouvre une nouvelle page dans un contexte isolé pour chaque test.
public abstract class AppTest(AppFixture app) : PageTest, IClassFixture<AppFixture>
{
    public override BrowserNewContextOptions ContextOptions() => new() { BaseURL = app.Url };

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        await Context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    public override async ValueTask DisposeAsync()
    {
        // La trace est gardée seulement si le test échoue.
        var name = TestContext.Current.TestMethod?.MethodName;
        var path = $"traces/{name}-{Guid.CreateVersion7()}.zip";
        await Context.Tracing.StopAsync(new() { Path = TestOk() ? null : path });
        await base.DisposeAsync();
    }
}
