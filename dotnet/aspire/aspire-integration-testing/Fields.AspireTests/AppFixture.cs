using Aspire.Hosting;
using Aspire.Hosting.Dotnet;
using Npgsql;
using Xunit.Sdk;
using Xunit.v3;

[assembly: AssemblyFixture(typeof(Fields.AspireTests.AppFixture))]
[assembly: Parallelization(Mode = ParallelMode.None)]

namespace Fields.AspireTests;

public sealed class AppFixture : IAsyncLifetime
{
    private DistributedApplication _app = null!;

    public HttpClient Api { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Fields_AppHost>(["UseVolumes=false"]);

        // Le dashboard est désactivé dans les tests : sans ça, l'API attend avant de s'arrêter
        appHost.CreateResourceBuilder<DotnetProjectResource>("api")
            .WithEnvironment("OTEL_EXPORTER_OTLP_ENDPOINT", "");

        _app = await appHost.BuildAsync();
        await _app.StartAsync();

        await _app.ResourceNotifications
            .WaitForResourceHealthyAsync("api")
            .WaitAsync(TimeSpan.FromMinutes(2));

        Api = _app.CreateHttpClient("api");
    }

    public async Task ClearAsync()
    {
        await using var connection = new NpgsqlConnection(
            await _app.GetConnectionStringAsync("fields"));
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            """TRUNCATE "Fields" """, connection);
        await command.ExecuteNonQueryAsync();
    }

    public async ValueTask DisposeAsync() => await _app.DisposeAsync();
}
