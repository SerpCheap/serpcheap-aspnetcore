# SerpCheap.AspNetCore

ASP.NET Core / dependency-injection integration for the [serp.cheap](https://serp.cheap) **Google Search API** — registers a `SerpCheapClient` over `IHttpClientFactory` with the options pattern, giving you real-time Google SERP data (organic results, ads, knowledge graph, page scraping, rank tracking) in any .NET host.

It's the **cheapest Google Search API** we know of — $0.0003 per cached search, $0.0006 fresh, no monthly minimum (~10× cheaper than SerpApi).

## Install

```bash
dotnet add package SerpCheap.AspNetCore
```

Get an API key at [app.serp.cheap](https://app.serp.cheap).

## Usage

Register it in `Program.cs`:

```csharp
builder.Services.AddSerpCheap(builder.Configuration.GetSection("SerpCheap"));
// or inline:
builder.Services.AddSerpCheap(o => o.ApiKey = "...");
```

```jsonc
// appsettings.json
{
  "SerpCheap": {
    "ApiKey": "...",
    "MaxRetries": 2
  }
}
```

Then inject `SerpCheapClient` anywhere — it's backed by `IHttpClientFactory`, so connection pooling and handler lifetimes are managed for you:

```csharp
app.MapGet("/search", async (string q, SerpCheapClient serpcheap) =>
{
    var res = await serpcheap.SearchAsync(q, new SearchOptions { Gl = "us" });
    return res.Organic.Select(r => new { r.Title, r.Link });
});
```

`SerpCheapClient` also exposes `ScrapeAsync` and `RankAsync`.

## Configuration

| Property | Default | Description |
| --- | --- | --- |
| `SerpCheap:ApiKey` | — | API key (required) |
| `SerpCheap:BaseUrl` | `https://api.serp.cheap` | API base URL |
| `SerpCheap:TimeoutMs` | `15000` | Per-request timeout |
| `SerpCheap:MaxRetries` | `2` | Retry count on transient errors |

Targets `netstandard2.0` — works with ASP.NET Core 2.1 through 8+ and any generic host.

## License

MIT
