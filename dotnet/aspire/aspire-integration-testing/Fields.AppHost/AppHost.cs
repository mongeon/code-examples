using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");

// Les tests passent UseVolumes=false pour ne pas toucher aux données de développement
if (builder.Configuration.GetValue("UseVolumes", true))
{
    postgres.WithDataVolume();
}

var db = postgres.AddDatabase("fields");

builder.AddDotnetProject("api", "../Fields.Api/Fields.Api.csproj")
    .WithReference(db)
    .WaitFor(db)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
