using System.Net.Http;
using System.Text;
using ForguncyServerApi.Application;
using ForguncyServerApi.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ForguncyServerApi.Infrastructure;

public static class WechatPhoneEndpoints
{
    public const string AccessToken = "https://api.weixin.qq.com/cgi-bin/token";
    public const string PhoneNumber = "https://api.weixin.qq.com/wxa/business/getuserphonenumber";
}

public sealed class UnavailableWechatPhoneNumberClient : IWechatPhoneNumberClient
{
    public Task<WechatPhoneNumberResult> GetPhoneNumberAsync(
        string code,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new WechatPhoneNumberResult(
            WechatPhoneNumberStatus.Unavailable,
            null));
    }
}

public sealed class HttpWechatPhoneNumberClient : IWechatPhoneNumberClient
{
    private readonly HttpClient httpClient;
    private readonly WechatMiniProgramOptions options;
    private readonly SemaphoreSlim accessTokenGate = new(1, 1);
    private readonly string accessTokenEndpoint;
    private readonly string phoneNumberEndpoint;
    private readonly object accessTokenStateGate = new();
    private string? accessToken;
    private DateTimeOffset accessTokenExpiresAt;

    public HttpWechatPhoneNumberClient(
        HttpClient httpClient,
        WechatMiniProgramOptions options,
        string accessTokenEndpoint = WechatPhoneEndpoints.AccessToken,
        string phoneNumberEndpoint = WechatPhoneEndpoints.PhoneNumber)
    {
        this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        this.accessTokenEndpoint = accessTokenEndpoint
            ?? throw new ArgumentNullException(nameof(accessTokenEndpoint));
        this.phoneNumberEndpoint = phoneNumberEndpoint
            ?? throw new ArgumentNullException(nameof(phoneNumberEndpoint));
    }

    public async Task<WechatPhoneNumberResult> GetPhoneNumberAsync(
        string code,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return new(WechatPhoneNumberStatus.InvalidCode, null);
        }

        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var token = await GetAccessTokenAsync(cancellationToken);
            var endpoint = new Uri(
                $"{phoneNumberEndpoint}?access_token={Uri.EscapeDataString(token)}");
            using var content = new StringContent(
                JsonConvert.SerializeObject(new { code = code.Trim() }),
                Encoding.UTF8,
                "application/json");
            using var response = await httpClient.PostAsync(endpoint, content, cancellationToken);
            var body = await response.Content.ReadAsStringAsync();
            cancellationToken.ThrowIfCancellationRequested();

            if (!response.IsSuccessStatusCode)
            {
                return new(WechatPhoneNumberStatus.Unavailable, null);
            }

            var payload = JObject.Parse(body);
            var errorCode = ReadErrorCode(payload);
            if (errorCode != 0)
            {
                return new(
                    IsInvalidPhoneCode(errorCode)
                        ? WechatPhoneNumberStatus.InvalidCode
                        : WechatPhoneNumberStatus.Unavailable,
                    null);
            }

            var phone = ReadPhone(payload);
            return phone is null
                ? new(WechatPhoneNumberStatus.Unavailable, null)
                : new(WechatPhoneNumberStatus.Success, phone);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return new(WechatPhoneNumberStatus.Unavailable, null);
        }
    }

    private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        lock (accessTokenStateGate)
        {
            if (!string.IsNullOrWhiteSpace(accessToken)
                && accessTokenExpiresAt > DateTimeOffset.UtcNow.AddSeconds(30))
            {
                return accessToken!;
            }
        }

        await accessTokenGate.WaitAsync(cancellationToken);
        try
        {
            lock (accessTokenStateGate)
            {
                if (!string.IsNullOrWhiteSpace(accessToken)
                    && accessTokenExpiresAt > DateTimeOffset.UtcNow.AddSeconds(30))
                {
                    return accessToken!;
                }
            }

            var endpoint = new Uri(
                $"{accessTokenEndpoint}?grant_type=client_credential"
                + $"&appid={Uri.EscapeDataString(options.AppId)}"
                + $"&secret={Uri.EscapeDataString(options.AppSecret)}");
            using var response = await httpClient.GetAsync(endpoint, cancellationToken);
            var body = await response.Content.ReadAsStringAsync();
            cancellationToken.ThrowIfCancellationRequested();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("WeChat access token request failed.");
            }

            var payload = JObject.Parse(body);
            if (ReadErrorCode(payload) != 0)
            {
                throw new InvalidOperationException("WeChat access token response failed.");
            }

            var nextToken = payload["access_token"]?.Type == JTokenType.String
                ? payload["access_token"]!.Value<string>()
                : null;
            var expiresIn = payload["expires_in"]?.Value<int?>() ?? 0;
            if (string.IsNullOrWhiteSpace(nextToken) || expiresIn <= 0)
            {
                throw new InvalidOperationException("WeChat access token response is invalid.");
            }

            lock (accessTokenStateGate)
            {
                accessToken = nextToken;
                accessTokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(
                    Math.Max(1, expiresIn - 60));
                return accessToken!;
            }
        }
        finally
        {
            accessTokenGate.Release();
        }
    }

    private static int ReadErrorCode(JObject payload) =>
        payload["errcode"]?.Value<int?>() ?? 0;

    private static bool IsInvalidPhoneCode(int errorCode) =>
        errorCode is 40029 or 40163 or 41008;

    private static string? ReadPhone(JObject payload)
    {
        var phoneInfo = payload["phone_info"] as JObject;
        var purePhoneNumber = phoneInfo?["purePhoneNumber"]?.Value<string>();
        if (IsMobile(purePhoneNumber))
        {
            return purePhoneNumber;
        }

        var phoneNumber = phoneInfo?["phoneNumber"]?.Value<string>()?.Trim();
        if (phoneNumber?.StartsWith("+86", StringComparison.Ordinal) == true)
        {
            phoneNumber = phoneNumber.Substring(3);
        }

        return IsMobile(phoneNumber) ? phoneNumber : null;
    }

    private static bool IsMobile(string? value) =>
        value is not null
        && value.Length == 11
        && value[0] == '1'
        && value[1] is >= '3' and <= '9'
        && value.All(char.IsDigit);
}
