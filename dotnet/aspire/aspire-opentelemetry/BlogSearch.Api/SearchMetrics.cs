using System.Diagnostics.Metrics;

namespace BlogSearch.Api;

public class SearchMetrics
{
    private readonly Counter<int> _searches;

    public SearchMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create("BlogSearch.Api");
        _searches = meter.CreateCounter<int>("blog.searches", "{search}", "Nombre de recherches");
    }

    public void AddSearch(bool found) =>
        _searches.Add(1, new KeyValuePair<string, object?>("blog.search.found", found));
}
