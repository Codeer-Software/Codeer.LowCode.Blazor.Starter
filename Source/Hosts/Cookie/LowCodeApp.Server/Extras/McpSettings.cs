using Codeer.LowCode.Blazor.Extras.Server.AI.Chat.ModuleDataAccess;
using Codeer.LowCode.Blazor.Extras.Server.Auth.OAuth;

namespace LowCodeApp.Server.Extras
{
    /// <summary>appsettings の "Mcp" セクション (アプリのデータを MCP のクライアントに出す口の設定。アプリの持ち物)。</summary>
    public class McpSettings
    {
        /// <summary>MCP の口を出すか。false なら口も認可サーバーも登録しない。</summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 認可サーバー (ログインした人の権限のアクセストークンを発行する)。ResourcePath が MCP の口のパス、
        /// RedirectUris がクライアントに認める戻り先 (ここに無い戻り先のクライアントは登録できない)。
        /// </summary>
        public OAuthServerSettings OAuth { get; set; } = new();

        /// <summary>1 回の呼び出しで返す行数・グループ数・文字数の上限と、DB の負荷の上限 (0 で無効)。</summary>
        public ModuleDataAccessOptions ModuleDataAccess { get; set; } = new();
    }
}
