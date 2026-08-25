using System.Net;
using System.Net.Http;
using ForguncyServerApi.Application;
using ForguncyServerApi.Configuration;
using ForguncyServerApi.Infrastructure;
using Newtonsoft.Json.Linq;
using Xunit;

namespace ForguncyServerApi.Tests.Infrastructure;

public sealed class WechatPhoneHttpClientTests
{
    [Fact]
    public async Task Client_gets_an_access_token_then_exchanges_the_phone_code()
    {
        var handler = new CapturingHandler(request => request.RequestUri!.AbsolutePath.EndsWith(
            "/token",
            StringComparison.Ordinal)
            ? new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = Json("{\"access_token\":\"access-token\",\"expires_in\":7200}")
            }
            : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = Json(
                    "{\"errcode\":0,\"errmsg\":\"ok\",\"phone_info\":{"
                    + "\"purePhoneNumber\":\"13800000000\"}}")
            });
        using var httpClient = new HttpClient(handler);
        var client = new HttpWechatPhoneNumberClient(
            httpClient,
            new WechatMiniProgramOptions("wx-app-id", "wx-app-secret"),
            "https://wechat.test/token",
            "https://wechat.test/phone");

        var result = await client.GetPhoneNumberAsync("phone-code", CancellationToken.None);

        Assert.Equal(WechatPhoneNumberStatus.Success, result.Status);
        Assert.Equal("13800000000", result.Phone);
        Assert.Equal("https://wechat.test/token", handler.RequestUris[0].GetLeftPart(UriPartial.Path));
        Assert.Contains("appid=wx-app-id", handler.RequestUris[0].Query, StringComparison.Ordinal);
        Assert.Contains("secret=wx-app-secret", handler.RequestUris[0].Query, StringComparison.Ordinal);
        Assert.Equal("https://wechat.test/phone", handler.RequestUris[1].GetLeftPart(UriPartial.Path));
        var body = JObject.Parse(handler.Bodies[1]);
        Assert.Equal("phone-code", body["code"]?.Value<string>());
        Assert.Contains("access-token", handler.RequestUris[1].Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Client_maps_an_invalid_dynamic_code_without_exposing_upstream_details()
    {
        var handler = new CapturingHandler(request => request.RequestUri!.AbsolutePath.EndsWith(
            "/token",
            StringComparison.Ordinal)
            ? new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = Json("{\"access_token\":\"access-token\",\"expires_in\":7200}")
            }
            : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = Json("{\"errcode\":40029,\"errmsg\":\"invalid code\"}")
            });
        using var httpClient = new HttpClient(handler);
        var client = new HttpWechatPhoneNumberClient(
            httpClient,
            new WechatMiniProgramOptions("wx-app-id", "wx-app-secret"),
            "https://wechat.test/token",
            "https://wechat.test/phone");

        var result = await client.GetPhoneNumberAsync("bad-code", CancellationToken.None);

        Assert.Equal(WechatPhoneNumberStatus.InvalidCode, result.Status);
        Assert.Null(result.Phone);
    }

    private static StringContent Json(string body) =>
        new(body, System.Text.Encoding.UTF8, "application/json");

    private sealed class CapturingHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> responseFactory;

        public CapturingHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            this.responseFactory = responseFactory;
        }

        public List<Uri> RequestUris { get; } = new();

        public List<string> Bodies { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RequestUris.Add(request.RequestUri!);
            Bodies.Add(request.Content is null
                ? string.Empty
                : await request.Content.ReadAsStringAsync());
            return responseFactory(request);
        }
    }
}
