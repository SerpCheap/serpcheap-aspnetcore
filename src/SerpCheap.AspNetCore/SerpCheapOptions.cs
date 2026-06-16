namespace SerpCheap.AspNetCore
{
    /// <summary>
    /// Options bound from the <c>SerpCheap</c> configuration section (or set inline
    /// via <see cref="SerpCheapServiceCollectionExtensions.AddSerpCheap(Microsoft.Extensions.DependencyInjection.IServiceCollection,System.Action{SerpCheapOptions})"/>).
    /// </summary>
    public sealed class SerpCheapOptions
    {
        /// <summary>API key. Get one at https://app.serp.cheap.</summary>
        public string? ApiKey { get; set; }

        public string? BaseUrl { get; set; }

        public int TimeoutMs { get; set; } = 15000;

        public int MaxRetries { get; set; } = 2;
    }
}
