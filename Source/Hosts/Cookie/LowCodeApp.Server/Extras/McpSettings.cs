using Codeer.LowCode.Blazor.Extras.Server.AI.Chat.ModuleDataAccess;

namespace LowCodeApp.Server.Extras
{
    /// <summary>appsettings の "Mcp" セクション (アプリのデータを MCP のクライアントに出す口の設定。アプリの持ち物)。</summary>
    public class McpSettings
    {
        /// <summary>MCP の口を出すか。</summary>
        public bool Enabled { get; set; }

        /// <summary>この口で使わせるスコープ。data.read = 読む、data.write = 追加・変更・削除 (書く道具が出る)。</summary>
        public string[] Scopes { get; set; } = [];

        /// <summary>1 回の呼び出しで返す行数・グループ数・文字数の上限と、DB の負荷の上限 (0 で無効)。</summary>
        public ModuleDataAccessOptions ModuleDataAccess { get; set; } = new();
    }
}
