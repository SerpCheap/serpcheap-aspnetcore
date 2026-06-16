using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SerpCheap.AspNetCore.Tests
{
    /// <summary>Records requests and replays a queued sequence of canned responses.</summary>
    internal sealed class FakeHandler : HttpMessageHandler
    {
        private readonly Queue<Func<HttpRequestMessage, HttpResponseMessage>> _responses = new();
        public readonly List<HttpRequestMessage> Requests = new();

        public FakeHandler Enqueue(HttpStatusCode status, string json)
        {
            _responses.Enqueue(_ => new HttpResponseMessage(status)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json"),
            });
            return this;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            var next = _responses.Count > 0 ? _responses.Dequeue() : (_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"search\":\"x\",\"page\":1,\"organic\":[]}", System.Text.Encoding.UTF8, "application/json"),
            });
            return Task.FromResult(next(request));
        }
    }
}
