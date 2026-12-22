# Integration tests with .NET Aspire and PostgreSQL

A small API (a list of baseball fields with unique names) and its PostgreSQL database, tested in two ways:

- with [Aspire.Hosting.Testing](https://aspire.dev/testing/overview/), which starts the whole AppHost
- with [Testcontainers](https://dotnet.testcontainers.org/) and `WebApplicationFactory`, which only start the API and the database

Companion code for the blog post [Tester une API et sa base de données avec .NET Aspire](https://gabrielmongeon.ca/2027/02/tests-integration-dotnet-aspire-postgresql/) (published on February 23, 2027).

## Project Structure

```
aspire-integration-testing/
  Fields.slnx
  Fields.AppHost/                # PostgreSQL and the API as Aspire resources
  Fields.ServiceDefaults/        # OpenTelemetry, health checks, service discovery
  Fields.Api/                    # GET and POST /fields, unique index on the field name
  Fields.AspireTests/            # Tests with Aspire.Hosting.Testing
    AppFixture.cs                # Starts the AppHost once for all the tests
    FieldsTests.cs
  Fields.TestcontainersTests/    # The same tests with Testcontainers
    ApiFixture.cs
    FieldsTests.cs
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Docker

## Running the tests

```bash
dotnet test Fields.slnx
```

The first run is slower because it downloads the PostgreSQL image.

On Linux, trust the HTTPS development certificate first. Without it, the Aspire tests wait until they time out:

```bash
export SSL_CERT_DIR="$HOME/.aspnet/dev-certs/trust:/usr/lib/ssl/certs"
dotnet dev-certs https --trust
```

To see the logs of every resource, for example when the API doesn't start, run the test project directly:

```bash
dotnet run --project Fields.AspireTests
```

## Running the app

```bash
dotnet run --project Fields.AppHost
```

## Notes

- The AppHost uses a data volume in development. The tests pass `UseVolumes=false`, so they start with an empty database and don't touch your development data.
- `OTEL_EXPORTER_OTLP_ENDPOINT` is emptied in `AppFixture`. The Aspire dashboard is disabled in tests, and the API otherwise takes more than 10 seconds to stop because it keeps trying to send its telemetry.
- All the tests share one database, so test parallelization is disabled and the table is cleared before each test.
- `YamlDotNet` is referenced directly in the AppHost only to replace the version used by Aspire 17.0.2, which has a known vulnerability.
