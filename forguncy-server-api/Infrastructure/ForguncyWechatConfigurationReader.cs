using ForguncyServerApi.Configuration;
using GrapeCity.Forguncy.ServerApi;

namespace ForguncyServerApi.Infrastructure;

public static class ForguncyWechatConfigurationReader
{
    public const string AppIdItem = "WECHAT_MP_APP_ID";
    public const string AppSecretItem = "WECHAT_MP_APP_SECRET";

    public static WechatMiniProgramOptions? Read(IDataAccess dataAccess)
    {
        if (dataAccess is null)
        {
            throw new ArgumentNullException(nameof(dataAccess));
        }

        var values = new ForguncyConfigValueStore(dataAccess);
        var appId = values.ReadOptional(AppIdItem);
        var appSecret = values.ReadOptional(AppSecretItem);

        if (appId is null && appSecret is null)
        {
            return null;
        }

        return appId is not null && appSecret is not null
            ? new WechatMiniProgramOptions(appId, appSecret)
            : null;
    }
}
