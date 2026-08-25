using System.Text;
using ForguncyServerApi.Application;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ForguncyServerApi.Api;

public sealed class WechatPhoneLoginRequestFormatException : Exception
{
    public WechatPhoneLoginRequestFormatException()
        : base("The WeChat phone login request format is invalid.")
    {
    }
}

public static class WechatPhoneLoginRequestReader
{
    public static async Task<WechatPhoneLoginRequest> ReadAsync(
        HttpRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        try
        {
            if (IsJsonContentType(request))
            {
                cancellationToken.ThrowIfCancellationRequested();
                using var reader = new StreamReader(request.Body, Encoding.UTF8, true, 1024, true);
                var json = await reader.ReadToEndAsync();
                cancellationToken.ThrowIfCancellationRequested();
                var payload = JObject.Parse(json);
                return new WechatPhoneLoginRequest(ReadRequiredCode(payload));
            }

            if (IsUrlEncodedForm(request))
            {
                var form = await request.ReadFormAsync(cancellationToken);
                if (!form.ContainsKey("code"))
                {
                    throw new WechatPhoneLoginRequestFormatException();
                }

                return new WechatPhoneLoginRequest(ReadRequiredCode(form["code"].ToString()));
            }
        }
        catch (JsonException)
        {
            throw new WechatPhoneLoginRequestFormatException();
        }
        catch (InvalidDataException)
        {
            throw new WechatPhoneLoginRequestFormatException();
        }

        throw new WechatPhoneLoginRequestFormatException();
    }

    private static string ReadRequiredCode(JObject payload)
    {
        var token = payload["code"];
        return token?.Type == JTokenType.String
            ? ReadRequiredCode(token.Value<string>())
            : throw new WechatPhoneLoginRequestFormatException();
    }

    private static string ReadRequiredCode(string? code) =>
        !string.IsNullOrWhiteSpace(code)
            ? code!
            : throw new WechatPhoneLoginRequestFormatException();

    private static bool IsUrlEncodedForm(HttpRequest request) =>
        string.Equals(GetMediaType(request.ContentType), "application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase);

    private static bool IsJsonContentType(HttpRequest request)
    {
        var mediaType = GetMediaType(request.ContentType);
        return string.Equals(mediaType, "application/json", StringComparison.OrdinalIgnoreCase)
            || (mediaType?.EndsWith("+json", StringComparison.OrdinalIgnoreCase) ?? false);
    }

    private static string? GetMediaType(string? contentType) =>
        contentType?.Split(new[] { ';' }, 2)[0].Trim();
}
