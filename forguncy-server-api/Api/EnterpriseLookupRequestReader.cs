using System.Text;
using ForguncyServerApi.Application;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ForguncyServerApi.Api;

public sealed class EnterpriseLookupRequestFormatException : Exception
{
    public EnterpriseLookupRequestFormatException()
        : base("The enterprise lookup request format is invalid.")
    {
    }
}

public static class EnterpriseLookupRequestReader
{
    public static async Task<EnterpriseLookupRequest> ReadAsync(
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
                return new EnterpriseLookupRequest(ReadRequiredString(payload, "keyword"));
            }

            if (IsUrlEncodedForm(request))
            {
                var form = await request.ReadFormAsync(cancellationToken);
                if (!form.ContainsKey("keyword"))
                {
                    throw new EnterpriseLookupRequestFormatException();
                }

                var keyword = form["keyword"].ToString();
                return !string.IsNullOrWhiteSpace(keyword)
                    ? new EnterpriseLookupRequest(keyword)
                    : throw new EnterpriseLookupRequestFormatException();
            }
        }
        catch (JsonException)
        {
            throw new EnterpriseLookupRequestFormatException();
        }
        catch (InvalidDataException)
        {
            throw new EnterpriseLookupRequestFormatException();
        }

        throw new EnterpriseLookupRequestFormatException();
    }

    private static string ReadRequiredString(JObject payload, string name)
    {
        var token = payload[name];
        var value = token?.Type == JTokenType.String ? token.Value<string>() : null;
        return !string.IsNullOrWhiteSpace(value)
            ? value!
            : throw new EnterpriseLookupRequestFormatException();
    }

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
