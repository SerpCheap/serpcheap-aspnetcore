using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace SerpCheap.AspNetCore.Tests
{
    public class DependencyInjectionTest
    {
        private const string Golden = "{\"search\":\"shoes\",\"page\":1,\"organic\":" +
            "[{\"position\":1,\"title\":\"Nike\",\"link\":\"https://nike.test\",\"snippet\":\"s\"}]}";

        private static ServiceProvider Provider(FakeHandler handler, System.Action<IServiceCollection> register)
        {
            var services = new ServiceCollection();
            register(services);
            services.AddHttpClient("SerpCheap").ConfigurePrimaryHttpMessageHandler(() => handler);
            return services.BuildServiceProvider();
        }

        [Fact]
        public async Task InlineConfigResolvesAndSearches()
        {
            var handler = new FakeHandler().Enqueue(HttpStatusCode.OK, Golden);
            using var sp = Provider(handler, s =>
                s.AddSerpCheap(o => { o.ApiKey = "k"; o.BaseUrl = "https://mock.local"; o.MaxRetries = 0; }));

            var client = sp.GetRequiredService<SerpCheapClient>();
            var res = await client.SearchAsync("shoes");

            Assert.Single(res.Organic);
            Assert.Equal("https://mock.local/v1/search", handler.Requests.Single().RequestUri!.ToString());
        }

        [Fact]
        public async Task BindsFromConfiguration()
        {
            var handler = new FakeHandler().Enqueue(HttpStatusCode.OK, Golden);
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiKey"] = "k",
                    ["BaseUrl"] = "https://mock.local",
                    ["MaxRetries"] = "0",
                })
                .Build();

            using var sp = Provider(handler, s => s.AddSerpCheap(config));

            var res = await sp.GetRequiredService<SerpCheapClient>().SearchAsync("shoes");
            Assert.Single(res.Organic);
        }

        [Fact]
        public void MissingApiKeyThrowsOnResolve()
        {
            using var sp = Provider(new FakeHandler(), s =>
                s.AddSerpCheap(o => { o.BaseUrl = "https://mock.local"; }));

            Assert.Throws<System.InvalidOperationException>(() => sp.GetRequiredService<SerpCheapClient>());
        }

        [Fact]
        public void BindsOptionValues()
        {
            using var sp = Provider(new FakeHandler(), s =>
                s.AddSerpCheap(o => { o.ApiKey = "k"; o.TimeoutMs = 9000; o.MaxRetries = 5; }));

            var opts = sp.GetRequiredService<IOptions<SerpCheapOptions>>().Value;
            Assert.Equal(9000, opts.TimeoutMs);
            Assert.Equal(5, opts.MaxRetries);
        }
    }
}
