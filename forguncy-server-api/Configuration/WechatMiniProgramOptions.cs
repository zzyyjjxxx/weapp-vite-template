namespace ForguncyServerApi.Configuration;

public sealed record WechatMiniProgramOptions
{
    public string AppId { get; }

    public string AppSecret { get; }

    public WechatMiniProgramOptions(string appId, string appSecret)
    {
        AppId = string.IsNullOrWhiteSpace(appId)
            ? throw new ArgumentException("A WeChat app id is required.", nameof(appId))
            : appId.Trim();
        AppSecret = string.IsNullOrWhiteSpace(appSecret)
            ? throw new ArgumentException("A WeChat app secret is required.", nameof(appSecret))
            : appSecret.Trim();
    }
}
