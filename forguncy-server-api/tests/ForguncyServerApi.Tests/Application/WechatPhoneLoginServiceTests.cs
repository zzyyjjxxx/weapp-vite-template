using ForguncyServerApi.Application;
using ForguncyServerApi.Domain;
using ForguncyServerApi.Infrastructure;
using ForguncyServerApi.Security;
using Xunit;

namespace ForguncyServerApi.Tests.Application;

public sealed class WechatPhoneLoginServiceTests
{
    [Fact]
    public async Task LoginAsync_uses_the_verified_phone_to_find_one_open_enterprise()
    {
        var user = new AuthUser
        {
            Id = 3,
            Username = "91330200WECHAT001",
            IsOpen = 1
        };
        var enterprise = new EnterpriseProfile
        {
            UserId = 3,
            CreditCode = user.Username,
            BusinessName = "微信企业"
        };
        var auth = new AuthService(
            new StubUsers(user),
            new StubPasswords(),
            new StubTokens(),
            TimeSpan.FromMinutes(60),
            TimeSpan.FromDays(7));
        var service = new WechatPhoneLoginService(
            new StubPhoneClient(new WechatPhoneNumberResult(
                WechatPhoneNumberStatus.Success,
                "13800000000")),
            new EnterpriseService(new StubEnterprises(new[] { enterprise })),
            auth);

        var result = await service.LoginAsync("phone-code", CancellationToken.None);

        Assert.Equal(WechatPhoneLoginStatus.Success, result.Status);
        Assert.NotNull(result.Tokens);
    }

    [Fact]
    public async Task LoginAsync_rejects_an_unavailable_wechat_provider_without_querying_enterprises()
    {
        var enterprises = new StubEnterprises(Array.Empty<EnterpriseProfile>());
        var service = new WechatPhoneLoginService(
            new StubPhoneClient(new WechatPhoneNumberResult(
                WechatPhoneNumberStatus.Unavailable,
                null)),
            new EnterpriseService(enterprises),
            CreateAuth());

        var result = await service.LoginAsync("phone-code", CancellationToken.None);

        Assert.Equal(WechatPhoneLoginStatus.Unavailable, result.Status);
        Assert.Equal(0, enterprises.LookupCount);
    }

    private static AuthService CreateAuth() => new(
        new StubUsers(null),
        new StubPasswords(),
        new StubTokens(),
        TimeSpan.FromMinutes(60),
        TimeSpan.FromDays(7));

    private sealed class StubPhoneClient : IWechatPhoneNumberClient
    {
        private readonly WechatPhoneNumberResult result;

        public StubPhoneClient(WechatPhoneNumberResult result)
        {
            this.result = result;
        }

        public Task<WechatPhoneNumberResult> GetPhoneNumberAsync(
            string code,
            CancellationToken cancellationToken) =>
            Task.FromResult(result);
    }

    private sealed class StubEnterprises : IEnterpriseRepository
    {
        private readonly IReadOnlyList<EnterpriseProfile> profiles;

        public StubEnterprises(IReadOnlyList<EnterpriseProfile> profiles)
        {
            this.profiles = profiles;
        }

        public int LookupCount { get; private set; }

        public Task<IReadOnlyList<EnterpriseProfile>> FindByLookupAsync(
            string keyword,
            CancellationToken cancellationToken)
        {
            LookupCount++;
            return Task.FromResult(profiles);
        }

        public Task<EnterpriseProfile?> FindByCreditCodeAsync(
            string creditCode,
            CancellationToken cancellationToken) =>
            Task.FromResult<EnterpriseProfile?>(null);
    }

    private sealed class StubUsers : IUserRepository
    {
        private readonly AuthUser? user;

        public StubUsers(AuthUser? user)
        {
            this.user = user;
        }

        public Task<AuthUser?> FindByUsernameAsync(
            string creditCode,
            CancellationToken cancellationToken) =>
            Task.FromResult(user);
    }

    private sealed class StubPasswords : IPasswordHasher
    {
        public string Hash(string password) => "hash";

        public bool Verify(string password, string encodedHash) => false;
    }

    private sealed class StubTokens : IJwtTokenService
    {
        public string CreateToken(AuthUser user) => "access-token";

        public string CreateRefreshToken(AuthUser user) => "refresh-token";

        public System.Security.Claims.ClaimsPrincipal ValidateAccessToken(string token) =>
            throw new NotSupportedException();

        public System.Security.Claims.ClaimsPrincipal ValidateToken(string token) =>
            throw new NotSupportedException();

        public System.Security.Claims.ClaimsPrincipal ValidateRefreshToken(string token) =>
            throw new NotSupportedException();
    }
}
