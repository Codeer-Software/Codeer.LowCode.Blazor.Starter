using Codeer.LowCode.Blazor.Extras.Server.AI.Chat;
using Codeer.LowCode.Blazor.Extras.Server.AI.Chat.ModuleDataAccess;
using Codeer.LowCode.Blazor.Extras.Server.Auth.OAuth;
using Codeer.LowCode.Blazor.Extras.Server.Mcp;
using Codeer.LowCode.Blazor.DbAccess;
using LowCodeApp.Client.Shared.Services;
using LowCodeApp.Server.Infrastructure;
using ModelContextProtocol.Server;

namespace LowCodeApp.Server.Extras
{
    /// <summary>
    /// MCP の口 (appsettings の Mcp:Enabled で有効化)。Claude などの MCP のクライアントが、ログインした人の権限でアプリのデータを読む (Mcp:Scopes に data.write を足すと、追加・変更・削除もできる)。
    /// クライアントはアクセストークンで認証する (ApiAuthorization)。ログインは今のログイン画面で、続けて同意画面が出る。
    /// 出す道具は Extras.Server の ModuleDataMcpTools。
    /// </summary>
    public static class McpServer
    {
        public const string Path = "/mcp";

        static readonly Lazy<ModuleDataMcpTools> _tools = new(() => new ModuleDataMcpTools(
            //レコードは接続したユーザーの権限で読み書きする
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
            designForFront: currentUser => AppDesign.Store.GetCurrent().ForFrontDesignData(new PageLinkUrlResolver(), currentUser),
            isUniqueViolation: DbErrors.IsUniqueViolation,
            //業務の説明 (設計から分からない決まり)
            documents: () => SystemConfig.Instance.Mcp.DocumentFolder is { Length: > 0 } folder ? AIChatDocument.ReadResources(SystemConfig.Instance.DesignFileDirectory, folder) : []));

        public static void UseMcpServer(this WebApplicationBuilder builder)
        {
            if (!SystemConfig.Instance.Mcp.Enabled) return;

            builder.Services.AddMcpServer(options =>
                    options.ServerInfo = new() { Name = builder.Environment.ApplicationName, Version = "1.0" })
                .WithHttpTransport(options =>
                {
                    //リクエストごとに、アクセストークンのユーザーの権限で動く道具を載せる (セッションを持つ設定に変えると、最初の要求のユーザーの道具が使われ続ける)
                    options.Stateless = true;
                    options.ConfigureSessionOptions = (http, mcp, cancellationToken) =>
                    {
                        mcp.ServerInstructions = _tools.Value.GetInstructions();
                        mcp.ToolCollection = [.. _tools.Value.CreateTools(http).Select(tool => McpServerTool.Create(tool,
                            new McpServerToolCreateOptions { Title = tool.Title, ReadOnly = tool.IsReadOnly, Destructive = tool.IsDestructive }))];
                        return Task.CompletedTask;
                    };
                });
        }

        public static void UseMcpServer(this WebApplication app)
        {
            if (SystemConfig.Instance.Mcp.Enabled) app.MapMcp(Path).RequireAuthorization(OAuthServer.ReadPolicy);
        }
    }
}
