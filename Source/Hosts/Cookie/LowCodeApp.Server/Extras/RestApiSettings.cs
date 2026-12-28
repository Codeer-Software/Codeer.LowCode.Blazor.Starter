using Codeer.LowCode.Blazor.Extras.Server.RestApi;

namespace LowCodeApp.Server.Extras
{
    /// <summary>appsettings の "RestApi" セクション (ほかのシステムがレコードを読み書きする REST の API の設定)。</summary>
    public class RestApiSettings
    {
        /// <summary>API を出すか。</summary>
        public bool Enabled { get; set; }

        /// <summary>この口で使わせるスコープ。data.read = 読む、data.write = 追加・変更・削除。</summary>
        public string[] Scopes { get; set; } = [];

        /// <summary>同時に処理する要求の数の上限 (つないだプログラムとユーザーの組ごと)。</summary>
        public int MaxConcurrentRequests { get; set; } = 10;

        /// <summary>件数・本文の大きさなどの上限。</summary>
        public RestApiOptions Options { get; set; } = new();
    }
}
