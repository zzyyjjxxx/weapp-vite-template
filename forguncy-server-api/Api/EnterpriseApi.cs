using ForguncyServerApi.Application;
using ForguncyServerApi.Domain;
using GrapeCity.Forguncy.ServerApi;
using Newtonsoft.Json;

namespace ForguncyServerApi.Api;

public class EnterpriseApi : ForguncyApi
{
    private static readonly object EnterpriseFactoryOverrideGate = new();
    private static Func<CancellationToken, Task<EnterpriseCompositionRoot>>? enterpriseFactoryOverrideForTests;

    [Post]
    public async Task GetEnterprise()
    {
        var cancellationToken = Context.RequestAborted;
        try
        {
            EnterpriseLookupRequest request;
            try
            {
                request = await EnterpriseLookupRequestReader.ReadAsync(Context.Request, cancellationToken);
            }
            catch (EnterpriseLookupRequestFormatException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    400,
                    new ErrorResponse("invalid_request"),
                    cancellationToken);
                return;
            }

            var enterprise = await GetEnterpriseAsync(cancellationToken);
            var profiles = await enterprise.EnterpriseService.FindByLookupAsync(
                request.Keyword,
                cancellationToken);
            var response = profiles.Count == 0
                ? CreateEnterpriseLookupNotFoundResponse()
                : CreateEnterpriseLookupResponse(profiles[0]);

            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                response.StatusCode,
                response.Payload,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            RecordUnexpectedLookupFailure(Context.RequestServices, exception);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                500,
                ApiErrorDiagnostics.CreateServerError(Context.Request, "enterprise.lookup", exception),
                cancellationToken);
        }
    }

    [Post]
    public async Task Login()
    {
        var cancellationToken = Context.RequestAborted;
        try
        {
            LoginRequest request;
            try
            {
                request = await LoginRequestReader.ReadAsync(Context.Request, cancellationToken);
            }
            catch (LoginRequestFormatException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    400,
                    new ErrorResponse("invalid_request"),
                    cancellationToken);
                return;
            }

            var enterprise = await GetEnterpriseAsync(cancellationToken);
            var result = await enterprise.LoginAsync(request, cancellationToken);
            var response = CreateLoginResponse(result);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                response.StatusCode,
                response.Payload,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            RecordUnexpectedLoginFailure(Context.RequestServices, exception);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                500,
                ApiErrorDiagnostics.CreateServerError(Context.Request, "enterprise.login", exception),
                cancellationToken);
        }
    }

    [Post]
    public async Task WechatPhoneLogin()
    {
        var cancellationToken = Context.RequestAborted;
        try
        {
            WechatPhoneLoginRequest request;
            try
            {
                request = await WechatPhoneLoginRequestReader.ReadAsync(
                    Context.Request,
                    cancellationToken);
            }
            catch (WechatPhoneLoginRequestFormatException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    400,
                    new ErrorResponse("invalid_request"),
                    cancellationToken);
                return;
            }

            var enterprise = await GetEnterpriseAsync(cancellationToken);
            var result = await enterprise.WechatPhoneLoginAsync(
                request.Code,
                cancellationToken);
            var response = CreateWechatPhoneLoginResponse(result);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                response.StatusCode,
                response.Payload,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            RecordUnexpectedWechatPhoneLoginFailure(Context.RequestServices, exception);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                500,
                ApiErrorDiagnostics.CreateServerError(Context.Request, "enterprise.wechat_phone_login", exception),
                cancellationToken);
        }
    }

    [Post]
    public async Task Refresh()
    {
        var cancellationToken = Context.RequestAborted;
        try
        {
            string refreshToken;
            try
            {
                refreshToken = await LoginRequestReader.ReadRefreshTokenAsync(Context.Request, cancellationToken);
            }
            catch (LoginRequestFormatException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    400,
                    new ErrorResponse("invalid_request"),
                    cancellationToken);
                return;
            }

            var enterprise = await GetEnterpriseAsync(cancellationToken);
            var result = await enterprise.RefreshAsync(refreshToken, cancellationToken);
            var response = CreateRefreshResponse(result);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                response.StatusCode,
                response.Payload,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            RecordUnexpectedRefreshFailure(Context.RequestServices, exception);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                500,
                ApiErrorDiagnostics.CreateServerError(Context.Request, "enterprise.refresh", exception),
                cancellationToken);
        }
    }

    [Get]
    public async Task GetInfo()
    {
        var cancellationToken = Context.RequestAborted;
        try
        {
            var enterprise = await GetEnterpriseAsync(cancellationToken);

            EnterpriseIdentity identity;
            try
            {
                identity = await AccessTokenReader.ReadRequiredIdentity(
                    Context.Request,
                    enterprise.Tokens,
                    cancellationToken);
            }
            catch (AccessTokenFormatException)
            {
                var invalidResponse = CreateInvalidAccessTokenResponse();
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    invalidResponse.StatusCode,
                    invalidResponse.Payload,
                    cancellationToken);
                return;
            }

            var profile = await enterprise.GetInfoAsync(identity, cancellationToken);
            var response = profile is null
                ? CreateGetInfoNotFoundResponse()
                : CreateGetInfoResponse(profile);

            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                response.StatusCode,
                response.Payload,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            RecordUnexpectedGetInfoFailure(Context.RequestServices, exception);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                500,
                ApiErrorDiagnostics.CreateServerError(Context.Request, "enterprise.get_info", exception),
                cancellationToken);
        }
    }

    [Post]
    public async Task SendCode()
    {
        var cancellationToken = Context.RequestAborted;
        try
        {
            var enterprise = await GetEnterpriseAsync(cancellationToken);
            EnterpriseIdentity identity;
            try
            {
                identity = await AccessTokenReader.ReadRequiredIdentity(
                    Context.Request,
                    enterprise.Tokens,
                    cancellationToken);
            }
            catch (AccessTokenFormatException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    401,
                    new ErrorResponse("invalid_token"),
                    cancellationToken);
                return;
            }

            SendVerificationCodeRequest request;
            try
            {
                request = await VerificationCodeRequestReader.ReadSendAsync(
                    Context.Request,
                    cancellationToken);
            }
            catch (VerificationCodeRequestFormatException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    400,
                    new ErrorResponse("invalid_request"),
                    cancellationToken);
                return;
            }

            SendVerificationCodeResult result;
            try
            {
                result = await enterprise
                    .CreateSmsVerificationService(DataAccess)
                    .SendAsync(identity, request.Mobile, cancellationToken);
            }
            catch (ArgumentException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    400,
                    new ErrorResponse("invalid_request"),
                    cancellationToken);
                return;
            }

            var response = CreateSendCodeResponse(result);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                response.StatusCode,
                response.Payload,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            RecordUnexpectedSendCodeFailure(Context.RequestServices, exception);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                500,
                ApiErrorDiagnostics.CreateServerError(Context.Request, "enterprise.send_code", exception),
                cancellationToken);
        }
    }

    [Post]
    public async Task VerifyCode()
    {
        var cancellationToken = Context.RequestAborted;
        try
        {
            var enterprise = await GetEnterpriseAsync(cancellationToken);
            EnterpriseIdentity identity;
            try
            {
                identity = await AccessTokenReader.ReadRequiredIdentity(
                    Context.Request,
                    enterprise.Tokens,
                    cancellationToken);
            }
            catch (AccessTokenFormatException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    401,
                    new ErrorResponse("invalid_token"),
                    cancellationToken);
                return;
            }

            VerifyVerificationCodeRequest request;
            try
            {
                request = await VerificationCodeRequestReader.ReadVerifyAsync(
                    Context.Request,
                    cancellationToken);
            }
            catch (VerificationCodeRequestFormatException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    400,
                    new ErrorResponse("invalid_request"),
                    cancellationToken);
                return;
            }

            VerifyVerificationCodeResult result;
            try
            {
                result = await enterprise
                    .CreateSmsVerificationService(DataAccess)
                    .VerifyAsync(identity, request.Mobile, request.Code, cancellationToken);
            }
            catch (ArgumentException)
            {
                await ApiResponseWriter.WriteJsonAsync(
                    Context.Response,
                    400,
                    new ErrorResponse("invalid_request"),
                    cancellationToken);
                return;
            }

            var response = CreateVerifyCodeResponse(result);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                response.StatusCode,
                response.Payload,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            RecordUnexpectedVerifyCodeFailure(Context.RequestServices, exception);
            await ApiResponseWriter.WriteJsonAsync(
                Context.Response,
                500,
                ApiErrorDiagnostics.CreateServerError(Context.Request, "enterprise.verify_code", exception),
                cancellationToken);
        }
    }

    internal static IDisposable PushCompositionRootFactoryOverrideForTests(
        Func<CancellationToken, Task<EnterpriseCompositionRoot>> factory)
    {
        if (factory is null)
        {
            throw new ArgumentNullException(nameof(factory));
        }

        lock (EnterpriseFactoryOverrideGate)
        {
            var previous = enterpriseFactoryOverrideForTests;
            enterpriseFactoryOverrideForTests = factory;
            return new EnterpriseFactoryOverrideScope(previous);
        }
    }

    private Task<EnterpriseCompositionRoot> GetEnterpriseAsync(CancellationToken cancellationToken)
    {
        Func<CancellationToken, Task<EnterpriseCompositionRoot>>? factoryOverride;
        lock (EnterpriseFactoryOverrideGate)
        {
            factoryOverride = enterpriseFactoryOverrideForTests;
        }

        return factoryOverride is not null
            ? factoryOverride(cancellationToken)
            : EnterpriseCompositionRoot.GetOrCreateAsync(DataAccess, cancellationToken);
    }

    private static void RecordUnexpectedLoginFailure(IServiceProvider? services, Exception exception) =>
        EnterpriseDiagnostics.RecordLogin(services, exception);

    private static void RecordUnexpectedWechatPhoneLoginFailure(
        IServiceProvider? services,
        Exception exception) =>
        EnterpriseDiagnostics.RecordWechatPhoneLogin(services, exception);

    private static void RecordUnexpectedLookupFailure(IServiceProvider? services, Exception exception) =>
        EnterpriseDiagnostics.RecordLookup(services, exception);

    private static void RecordUnexpectedRefreshFailure(IServiceProvider? services, Exception exception) =>
        EnterpriseDiagnostics.RecordRefresh(services, exception);

    private static void RecordUnexpectedGetInfoFailure(IServiceProvider? services, Exception exception) =>
        EnterpriseDiagnostics.RecordGetInfo(services, exception);

    private static void RecordUnexpectedSendCodeFailure(IServiceProvider? services, Exception exception) =>
        EnterpriseDiagnostics.RecordSendCode(services, exception);

    private static void RecordUnexpectedVerifyCodeFailure(IServiceProvider? services, Exception exception) =>
        EnterpriseDiagnostics.RecordVerifyCode(services, exception);

    private static ErrorResponse CreateServerErrorResponse() => new("server_error");

    private static ApiResponse CreateInvalidAccessTokenResponse() => new(401, new ErrorResponse("invalid_token"));

    private static ApiResponse CreateEnterpriseLookupResponse(EnterpriseProfile profile) =>
        new(200, new EnterpriseLookupResponse(true, profile.CreditCode));

    private static ApiResponse CreateEnterpriseLookupNotFoundResponse() =>
        new(404, new ErrorResponse("enterprise_not_found"));

    private static ApiResponse CreateGetInfoNotFoundResponse() => new(404, new ErrorResponse("enterprise_not_found"));

    private static ApiResponse CreateSendCodeResponse(SendVerificationCodeResult result)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        return result.Status switch
        {
            SendVerificationCodeStatus.Success => new(
                200,
                new SendCodeResponse(true, "success", result.ExpiresAt, result.RetryAt)),
            SendVerificationCodeStatus.Cooldown => new(
                429,
                new SendCodeResponse(false, "cooldown", result.ExpiresAt, result.RetryAt)),
            SendVerificationCodeStatus.Failed => new(
                502,
                new SendCodeResponse(false, "failed", result.ExpiresAt, result.RetryAt)),
            _ => throw new InvalidOperationException("The send code result status is not supported.")
        };
    }

    private static ApiResponse CreateVerifyCodeResponse(VerifyVerificationCodeResult result)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        return result.Status switch
        {
            VerifyVerificationCodeStatus.Success => new(200, new VerifyCodeResponse(true, "success")),
            VerifyVerificationCodeStatus.Failed => new(400, new VerifyCodeResponse(false, "failed")),
            VerifyVerificationCodeStatus.Expired => new(410, new VerifyCodeResponse(false, "expired")),
            _ => throw new InvalidOperationException("The verify code result status is not supported.")
        };
    }

    private static ApiResponse CreateGetInfoResponse(EnterpriseProfile profile) =>
        new(
            200,
            new EnterpriseInfoResponse(
                profile.BusinessName,
                profile.CreditCode,
                profile.CountyName,
                profile.Region,
                string.IsNullOrWhiteSpace(profile.RegionName) ? profile.Region : profile.RegionName,
                profile.Phone));

    private static ApiResponse CreateLoginResponse(LoginResult result)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        return result.Status switch
        {
            LoginStatus.Success => new ApiResponse(200, CreateTokenResponse(result.Tokens!)),
            LoginStatus.InvalidRequest => new ApiResponse(400, new ErrorResponse("invalid_request")),
            LoginStatus.InvalidCredentials => new ApiResponse(401, new ErrorResponse("invalid_credentials")),
            _ => throw new InvalidOperationException("The login result status is not supported.")
        };
    }

    private static ApiResponse CreateWechatPhoneLoginResponse(WechatPhoneLoginResult result)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        return result.Status switch
        {
            WechatPhoneLoginStatus.Success => new ApiResponse(200, CreateTokenResponse(result.Tokens!)),
            WechatPhoneLoginStatus.InvalidRequest => new ApiResponse(400, new ErrorResponse("invalid_request")),
            WechatPhoneLoginStatus.InvalidCredentials => new ApiResponse(401, new ErrorResponse("invalid_credentials")),
            WechatPhoneLoginStatus.Unavailable => new ApiResponse(503, new ErrorResponse("wechat_phone_unavailable")),
            _ => throw new InvalidOperationException("The WeChat phone login result status is not supported.")
        };
    }

    private static ApiResponse CreateRefreshResponse(RefreshResult result)
    {
        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        return result.Status switch
        {
            RefreshStatus.Success => new ApiResponse(200, CreateTokenResponse(result.Tokens!)),
            RefreshStatus.InvalidRequest => new ApiResponse(400, new ErrorResponse("invalid_request")),
            RefreshStatus.InvalidToken => new ApiResponse(401, new ErrorResponse("invalid_refresh_token")),
            _ => throw new InvalidOperationException("The refresh result status is not supported.")
        };
    }

    private static TokenResponse CreateTokenResponse(TokenPair tokens) =>
        new(
            tokens.AccessToken,
            tokens.RefreshToken,
            "Bearer",
            tokens.ExpiresInSeconds,
            tokens.RefreshExpiresInSeconds);

    private record ApiResponse(int StatusCode, object Payload);

    private record TokenResponse(
        [property: JsonProperty("access_token")] string AccessToken,
        [property: JsonProperty("refresh_token")] string RefreshToken,
        [property: JsonProperty("token_type")] string TokenType,
        [property: JsonProperty("expires_in")] int ExpiresInSeconds,
        [property: JsonProperty("refresh_expires_in")] int RefreshExpiresInSeconds);

    private record EnterpriseInfoResponse(
        [property: JsonProperty("businessname")] string BusinessName,
        [property: JsonProperty("creditcode")] string CreditCode,
        [property: JsonProperty("county")] string County,
        [property: JsonProperty("region")] string Region,
        [property: JsonProperty("region_name")] string RegionName,
        [property: JsonProperty("phone")] string Phone);

    private record EnterpriseLookupResponse(
        [property: JsonProperty("exists")] bool Exists,
        [property: JsonProperty("creditcode")] string CreditCode);

    private record SendCodeResponse(
        [property: JsonProperty("success")] bool Success,
        [property: JsonProperty("status")] string Status,
        [property: JsonProperty("expires_at")] DateTimeOffset ExpiresAt,
        [property: JsonProperty("retry_at")] DateTimeOffset RetryAt);

    private record VerifyCodeResponse(
        [property: JsonProperty("success")] bool Success,
        [property: JsonProperty("status")] string Status);

    private record ErrorResponse([property: JsonProperty("error")] string Error);

    private sealed class EnterpriseFactoryOverrideScope : IDisposable
    {
        private readonly Func<CancellationToken, Task<EnterpriseCompositionRoot>>? previous;
        private bool disposed;

        public EnterpriseFactoryOverrideScope(Func<CancellationToken, Task<EnterpriseCompositionRoot>>? previous)
        {
            this.previous = previous;
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            lock (EnterpriseFactoryOverrideGate)
            {
                enterpriseFactoryOverrideForTests = previous;
            }

            disposed = true;
        }
    }
}
