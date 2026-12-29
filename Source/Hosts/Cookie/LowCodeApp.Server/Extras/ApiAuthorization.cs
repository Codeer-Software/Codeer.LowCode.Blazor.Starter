using Codeer.LowCode.Blazor.Extras.Server.Auth;
using Codeer.LowCode.Blazor.Extras.Server.Auth.OAuth;
using LowCodeApp.Server.Infrastructure;

namespace LowCodeApp.Server.Extras
{
    /// <summary>
    /// 外部のプログラムの認証 (OAuth 2.1 のアクセストークン)。MCP の口 (McpServer) か REST の API (RestApi) を有効にすると動く。設定は appsettings の OAuthServer。
    /// 誰が外からつなげるかは、ユーザーごとの許可 (デザインの ApiAccessField。デザイナの Tools > API アクセス許可のセットアップ) で決まる。
    /// 自分の口を足すときは CreateResources に足し、その口に OAuthServer.ReadPolicy / WritePolicy を付ける。
    /// </summary>
    public static class ApiAuthorization
    {
        static List<OAuthResource> CreateResources()
        {
            var resources = new List<OAuthResource>();
            if (SystemConfig.Instance.Mcp.Enabled) resources.Add(new OAuthResource(McpServer.Path, OAuthResourceKind.Mcp));
            if (SystemConfig.Instance.RestApi.Enabled) resources.Add(new OAuthResource(RestApi.Path, OAuthResourceKind.Rest));
            return resources;
        }

        public static void UseApiAuthorization(this WebApplicationBuilder builder)
        {
            var resources = CreateResources();
            if (resources.Count == 0) return;
            builder.Services.AddAuthentication().AddOAuthServer(SystemConfig.Instance.OAuthServer, resources,
                //セッションの印の照合は Cookie (CookieAuthentication.cs の OnValidatePrincipal) と同じユーザーの表で行う
                http =>
                {
                    var dataService = http.RequestServices.GetRequiredService<DataService>();
                    return LoginAccountStore.Create(dataService.Design.DesignData, dataService.DbAccess);
                },
                SystemConfig.Instance.ServiceAccounts,
                //ユーザーごとの許可 (つなぎ方・REST / MCP・書き込み) はユーザーの表から読む
                http =>
                {
                    var dataService = http.RequestServices.GetRequiredService<DataService>();
                    return ApiAccessStore.Create(dataService.Design.DesignData, dataService.DbAccess);
                });
        }

        public static void UseApiAuthorization(this WebApplication app)
        {
            if (CreateResources().Count != 0) app.MapOAuthServer();
        }
    }
}
