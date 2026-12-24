using Codeer.LowCode.Blazor.Extras.Server.AI.Chat.ModuleDataAccess;
using Codeer.LowCode.Blazor.Extras.Server.Auth;
using Codeer.LowCode.Blazor.Extras.Server.Auth.OAuth;
using Codeer.LowCode.Blazor.Extras.Server.Mcp;
using LowCodeApp.Client.Shared.Services;
using LowCodeApp.Server.Infrastructure;
using ModelContextProtocol.Server;

namespace LowCodeApp.Server.Extras
{
    /// <summary>
    /// MCP の口 (appsettings の Mcp:Enabled で有効化)。Claude などの MCP のクライアントが、ログインした人の権限でアプリのデータを読む。
    /// クライアントは Cookie を持てないので、認可サーバー (Extras.Server の OAuthServer) が発行するアクセストークンで認証する
    /// (ログインは今のログイン画面。未ログインならログイン画面 → 同意画面)。
    /// 出す道具 (設計の参照・レコードの検索と集計) は Extras.Server の ModuleDataMcpTools で、AI チャットの ModuleDataAccess と同じもの。
    /// </summary>
    public static class McpServer
    {
        static readonly Lazy<ModuleDataMcpTools> _tools = new(() => new ModuleDataMcpTools(
            //レコードは接続したユーザーの権限で読む
            userId =>
            {
                var dataService = new DataService(userId);
                return Task.FromResult(new ModuleDataAccessScope(dataService.ModuleDataIO, dataService, dataService.DbAccess));
            },
            () => AppDesign.Store.GetDesignData(),
            SystemConfig.Instance.Mcp.ModuleDataAccess,
            //SemanticSearchField を置いたモジュールを意味検索 (search_records) で探せるようにする
            semanticSearch: SemanticSearchTable.Service,
            //クライアントに見せる設計は、そのユーザーへ画面用に送るデザイン (ブラウザが受け取るものと同じ範囲。DB の表名・列名は入っていない)
            designForFront: currentUser => AppDesign.Store.GetCurrent().ForFrontDesignData(new PageLinkUrlResolver(), currentUser)));

        public static void UseMcpServer(this WebApplicationBuilder builder)
        {
            var settings = SystemConfig.Instance.Mcp;
            if (!settings.Enabled) return;

            //アクセストークンの発行と認証。セッションの印の照合は Cookie (CookieAuthentication.cs の OnValidatePrincipal) と同じユーザーの表で行う
            builder.Services.AddAuthentication().AddOAuthServer(settings.OAuth, http =>
            {
                var dataService = http.RequestServices.GetRequiredService<DataService>();
                return LoginAccountStore.Create(dataService.Design.DesignData, dataService.DbAccess);
            });

            builder.Services.AddMcpServer(options =>
                {
                    options.ServerInfo = new() { Name = builder.Environment.ApplicationName, Version = "1.0" };
                    options.ServerInstructions = _tools.Value.GetInstructions();
                })
                .WithHttpTransport(options =>
                {
                    //リクエストごとに、アクセストークンのユーザーの権限で動く道具を載せる
                    options.ConfigureSessionOptions = (http, mcp, cancellationToken) =>
                    {
                        mcp.ToolCollection = [.. _tools.Value.CreateTools(LoginPrincipal.GetUserId(http.User), http.RequestAborted).Select(tool => McpServerTool.Create(tool))];
                        return Task.CompletedTask;
                    };
                });
        }

        public static void UseMcpServer(this WebApplication app)
        {
            var settings = SystemConfig.Instance.Mcp;
            if (!settings.Enabled) return;

            //クライアントの登録とメタデータの口 (認可とトークンの口は認証のミドルウェアが受ける)
            app.MapOAuthServer();
            app.MapMcp(settings.OAuth.ResourcePath).RequireAuthorization(OAuthServer.AuthorizationPolicy);
        }
    }
}
