# OpenTelemetry in the Aspire dashboard

A small search application instrumented with OpenTelemetry. A Blazor page calls an API, the API gets an embedding from Ollama, then it searches the posts in PostgreSQL with [pgvector](https://github.com/pgvector/pgvector). The Aspire dashboard shows the whole request in one trace.

Companion code for the blog post [OpenTelemetry en .NET avec le dashboard Aspire](https://gabrielmongeon.ca/2027/03/opentelemetry-dotnet-dashboard-aspire/) (in French, published on March 9, 2027).

## Project Structure

```
aspire-opentelemetry/
  BlogSearch.AppHost/          # PostgreSQL, Ollama, the API and the web page
  BlogSearch.ServiceDefaults/  # OpenTelemetry configuration shared by both services
  BlogSearch.Api/
    Program.cs                 # GET /search, with a tag, a metric and a log
    PostIndexer.cs             # Custom span around a background job
    SearchMetrics.cs           # Custom metric
    posts.json                 # 134 blog posts in French
  BlogSearch.Web/              # Search page (Blazor, static rendering)
```

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- Docker

## Running

```bash
dotnet run --project BlogSearch.AppHost
```

Open the dashboard with the login URL shown in the terminal, then open the `web` resource and search for `jeu de lettres`. The search is in the **Traces** page.

The first run is slow, because Aspire downloads the PostgreSQL and Ollama images and the `embeddinggemma` model (621 MB). The model stays in the `blog-search-ollama` Docker volume.

## Notes

- The only change to the `Extensions.cs` file of the Aspire template is `AddMeter(builder.Environment.ApplicationName)`. The template registers the activity source named after the project, but no custom meter.
- The posts are indexed again each time the application starts, because the PostgreSQL container has no volume.
- To send the telemetry to another tool, set `OTEL_EXPORTER_OTLP_ENDPOINT` on the services when you run them without the AppHost.
