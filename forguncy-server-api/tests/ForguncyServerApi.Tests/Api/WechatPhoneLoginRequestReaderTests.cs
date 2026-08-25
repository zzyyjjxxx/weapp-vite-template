using System.Text;
using ForguncyServerApi.Api;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace ForguncyServerApi.Tests.Api;

public sealed class WechatPhoneLoginRequestReaderTests
{
    [Fact]
    public async Task ReadAsync_reads_code_from_json()
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/json";
        context.Request.Body = Body("{ \"code\": \"phone-code\" }");

        var request = await WechatPhoneLoginRequestReader.ReadAsync(
            context.Request,
            CancellationToken.None);

        Assert.Equal("phone-code", request.Code);
    }

    [Fact]
    public async Task ReadAsync_reads_code_from_form_data()
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/x-www-form-urlencoded";
        context.Request.Body = Body("code=phone-code");

        var request = await WechatPhoneLoginRequestReader.ReadAsync(
            context.Request,
            CancellationToken.None);

        Assert.Equal("phone-code", request.Code);
    }

    [Theory]
    [InlineData("{ \"code\": 42 }")]
    [InlineData("{ \"code\": \"\" }")]
    [InlineData("{ }")]
    [InlineData("code=")]
    public async Task ReadAsync_rejects_missing_or_invalid_codes(string body)
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = body.StartsWith("{", StringComparison.Ordinal)
            ? "application/json"
            : "application/x-www-form-urlencoded";
        context.Request.Body = Body(body);

        await Assert.ThrowsAsync<WechatPhoneLoginRequestFormatException>(
            () => WechatPhoneLoginRequestReader.ReadAsync(
                context.Request,
                CancellationToken.None));
    }

    private static MemoryStream Body(string value) => new(Encoding.UTF8.GetBytes(value));
}
