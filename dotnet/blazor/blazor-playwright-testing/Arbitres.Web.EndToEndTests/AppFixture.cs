using Microsoft.AspNetCore.Mvc.Testing;

namespace Arbitres.Web.EndToEndTests;

// Démarre l'application sur un port libre, pour que le navigateur puisse l'ouvrir.
// Avec la variable BASE_URL, les tests utilisent plutôt un site déjà en ligne.
public class AppFixture : WebApplicationFactory<Program>
{
    public string Url { get; }

    public AppFixture()
    {
        if (Environment.GetEnvironmentVariable("BASE_URL") is { Length: > 0 } url)
        {
            Url = url;
            return;
        }

        UseKestrel(0);
        StartServer();
        Url = ClientOptions.BaseAddress.ToString();
    }
}
