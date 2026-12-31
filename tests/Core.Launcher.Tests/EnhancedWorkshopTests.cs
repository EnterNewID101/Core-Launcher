using System.Net;
using System.Net.Http;
using Core.Launcher.Hosting.Backend;
using Xunit;

namespace Core.Launcher.Tests;

public sealed class EnhancedWorkshopTests
{
    [Fact]
    public void OnlyNumericLocalEndpointsAreAccepted()
    {
        Assert.Null(EnhancedWorkshop.Url(null));
        Assert.Null(EnhancedWorkshop.Url(new BackendEndpoint("example.net", 5595)));
        Assert.Null(EnhancedWorkshop.Url(new BackendEndpoint("127.0.0.1", 5595, true)));
        Assert.Null(EnhancedWorkshop.Url(BackendEndpoint.Local(0)));
        Assert.Equal("http://127.0.0.1:5600/enhanced/", EnhancedWorkshop.Url(BackendEndpoint.Local(5600))!.AbsoluteUri);
    }

    [Theory]
    [InlineData(200, "{\"name\":\"Core-Enhanced\",\"apiVersion\":1}", true)]
    [InlineData(404, "not found", false)]
    [InlineData(200, "{\"name\":\"Core-Enhanced\",\"apiVersion\":2}", false)]
    [InlineData(200, "{\"name\":\"Core-Backend\",\"apiVersion\":1}", false)]
    [InlineData(200, "not JSON", false)]
    [InlineData(302, "", false)]
    public async Task ProbeChecksVersionAndStatus(int status, string body, bool expected)
    {
        using var handler = new Reply(status, body);
        using var client = new HttpClient(handler);
        var url = EnhancedWorkshop.Url(BackendEndpoint.Local(5600))!;
        Assert.Equal(expected, await EnhancedWorkshop.IsAvailableAsync(url, client, TestContext.Current.CancellationToken));
        Assert.Equal("http://127.0.0.1:5600/enhanced/api/health", handler.Request!.AbsoluteUri);
        Assert.False(await EnhancedWorkshop.IsAvailableAsync(new Uri("http://example.net/enhanced/"), client, TestContext.Current.CancellationToken));
    }

    private sealed class Reply(int status, string body) : HttpMessageHandler
    {
        public Uri? Request { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(body) });
        }
    }
}
