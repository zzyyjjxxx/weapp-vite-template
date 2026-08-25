using ForguncyServerApi.Domain;

namespace ForguncyServerApi.Application;

public interface IWechatPhoneNumberClient
{
    Task<WechatPhoneNumberResult> GetPhoneNumberAsync(
        string code,
        CancellationToken cancellationToken);
}

public enum WechatPhoneNumberStatus
{
    Success,
    InvalidCode,
    Unavailable
}

public sealed record WechatPhoneNumberResult(
    WechatPhoneNumberStatus Status,
    string? Phone);

public enum WechatPhoneLoginStatus
{
    Success,
    InvalidRequest,
    InvalidCredentials,
    Unavailable
}

public sealed record WechatPhoneLoginResult(
    WechatPhoneLoginStatus Status,
    TokenPair? Tokens);

public sealed class WechatPhoneLoginService
{
    private readonly IWechatPhoneNumberClient phoneNumberClient;
    private readonly EnterpriseService enterprises;
    private readonly AuthService auth;

    public WechatPhoneLoginService(
        IWechatPhoneNumberClient phoneNumberClient,
        EnterpriseService enterprises,
        AuthService auth)
    {
        this.phoneNumberClient = phoneNumberClient
            ?? throw new ArgumentNullException(nameof(phoneNumberClient));
        this.enterprises = enterprises ?? throw new ArgumentNullException(nameof(enterprises));
        this.auth = auth ?? throw new ArgumentNullException(nameof(auth));
    }

    public async Task<WechatPhoneLoginResult> LoginAsync(
        string code,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return new(WechatPhoneLoginStatus.InvalidRequest, null);
        }

        var phoneResult = await phoneNumberClient.GetPhoneNumberAsync(
            code.Trim(),
            cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        if (phoneResult.Status == WechatPhoneNumberStatus.Unavailable)
        {
            return new(WechatPhoneLoginStatus.Unavailable, null);
        }

        var phone = phoneResult.Phone;
        if (phoneResult.Status != WechatPhoneNumberStatus.Success
            || string.IsNullOrWhiteSpace(phone))
        {
            return new(WechatPhoneLoginStatus.InvalidCredentials, null);
        }

        var profiles = await enterprises.FindByLookupAsync(
            phone!,
            cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        // A phone number must identify exactly one enabled enterprise. Do not
        // choose the first row when bad data creates an ambiguous match.
        if (profiles.Count != 1)
        {
            return new(WechatPhoneLoginStatus.InvalidCredentials, null);
        }

        var login = await auth.LoginByVerifiedCreditCodeAsync(
            profiles[0].CreditCode,
            cancellationToken);
        return login.Status == LoginStatus.Success && login.Tokens is not null
            ? new(WechatPhoneLoginStatus.Success, login.Tokens)
            : new(WechatPhoneLoginStatus.InvalidCredentials, null);
    }
}
