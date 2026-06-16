using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace SerpCheap.AspNetCore
{
    /// <summary>Registers a <see cref="SerpCheapClient"/> backed by <c>IHttpClientFactory</c>.</summary>
    public static class SerpCheapServiceCollectionExtensions
    {
        /// <summary>Configure serp.cheap inline.</summary>
        public static IHttpClientBuilder AddSerpCheap(this IServiceCollection services, Action<SerpCheapOptions> configure)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (configure == null) throw new ArgumentNullException(nameof(configure));
            services.Configure(configure);
            return AddCore(services);
        }

        /// <summary>Bind serp.cheap from a configuration section (e.g. <c>config.GetSection("SerpCheap")</c>).</summary>
        public static IHttpClientBuilder AddSerpCheap(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));
            services.Configure<SerpCheapOptions>(configuration);
            return AddCore(services);
        }

        private static IHttpClientBuilder AddCore(IServiceCollection services)
        {
            return services
                .AddHttpClient("SerpCheap", (sp, http) =>
                {
                    var o = sp.GetRequiredService<IOptions<SerpCheapOptions>>().Value;
                    http.Timeout = TimeSpan.FromMilliseconds(o.TimeoutMs);
                })
                .AddTypedClient<SerpCheapClient>((http, sp) =>
                {
                    var o = sp.GetRequiredService<IOptions<SerpCheapOptions>>().Value;
                    if (string.IsNullOrEmpty(o.ApiKey))
                        throw new InvalidOperationException(
                            "SerpCheap:ApiKey is not configured. Get a key at https://app.serp.cheap.");
                    return new SerpCheapClient(o.ApiKey!, http, new SerpCheapClientOptions
                    {
                        BaseUrl = o.BaseUrl,
                        TimeoutMs = o.TimeoutMs,
                        MaxRetries = o.MaxRetries,
                    });
                });
        }
    }
}
