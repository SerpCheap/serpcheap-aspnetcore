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
        public readonly List<string> Bodies = new();

        public FakeHandler Enqueue(HttpStatusCode status, string json)
        {
            _responses.Enqueue(_ => new HttpResponseMessage(status)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json"),
            });
            return this;
        }

        public FakeHandler EnqueueThrow(Exception ex)
        {
            _responses.Enqueue(_ => throw ex);
            return this;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            Bodies.Add(request.Content != null ? await request.Content.ReadAsStringAsync() : "");
            var next = _responses.Count > 0 ? _responses.Dequeue() : (_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"search\":\"x\",\"page\":1,\"organic\":[]}", System.Text.Encoding.UTF8, "application/json"),
            });
            return next(request);
        }
    }
}
