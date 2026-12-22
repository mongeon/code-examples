using System.Net.Http.Json;

namespace Fields.TestcontainersTests;

public class FieldsTests(ApiFixture app) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await app.ClearAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Cree_un_terrain()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await app.Api.PostAsJsonAsync("/fields", new { name = "Parc Jarry" }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Refuse_un_terrain_en_double()
    {
        var ct = TestContext.Current.CancellationToken;

        await app.Api.PostAsJsonAsync("/fields", new { name = "Parc Jarry" }, ct);
        var response = await app.Api.PostAsJsonAsync("/fields", new { name = "Parc Jarry" }, ct);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Liste_les_terrains_par_nom()
    {
        var ct = TestContext.Current.CancellationToken;

        await app.Api.PostAsJsonAsync("/fields", new { name = "Parc Laurier" }, ct);
        await app.Api.PostAsJsonAsync("/fields", new { name = "Parc Jarry" }, ct);

        var fields = await app.Api.GetFromJsonAsync<List<FieldResponse>>("/fields", ct);

        Assert.Equal(["Parc Jarry", "Parc Laurier"], fields!.Select(f => f.Name));
    }

    private record FieldResponse(int Id, string Name);
}
