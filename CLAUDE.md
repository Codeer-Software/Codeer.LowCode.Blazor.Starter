# Codeer.LowCode.Blazor.Starter - AI エージェント向けガイド

この文書は AI エージェント（Claude Code / Codex / GitHub Copilot）に共通の説明と作業ルール。エージェントごとに違うのは許可・フックの設定ファイルと
ツールの名前だけで、Claude Code の分は末尾の「Claude Code 固有」、Codex / GitHub Copilot の分は `AGENTS.md` にある。

このリポジトリは Elaphos（Blazor 向けローコードフレームワーク、NuGet 配布の商用製品）で
アプリケーションを始めるための**ビルド可能な完成形**。<!-- maintainer-only -->リポジトリでは `Source/Hosts/` 配下のフォルダ 1 つ＝ホストアプリ 1 種類（セットアップで顧客の作業フォルダに書き出されるのは Cookie ホスト 1 つで、`Source/` 直下にプロジェクトが並ぶ）。<!-- /maintainer-only -->
製品名は Elaphos（NuGet パッケージ ID・名前空間・リポジトリ名は `Codeer.LowCode.Blazor` のまま）。

用語: **ホスト**＝デザインプロジェクト（画面・データ・スクリプト＝ローコードで作る中身）を動かす C# アプリケーション。
このリポジトリにあるのはホスト。デザインプロジェクトはデザイナ（またはテンプレート CLI）で作り、ホストの `DesignFileDirectory` にデプロイする。
中身は Visual Studio テンプレートが `LowCodeApp` という名前で生成する結果そのもの（フレームワークは NuGet 参照）。

## 最初にやること（空フォルダから始めたとき）

ユーザーが「この URL（リポジトリ）を見て指示に従って」「セットアップして」と言ってきて、まだビルドも起動もしていない状態なら、
**[AIForDeveloper/claude-code-setup.md](AIForDeveloper/claude-code-setup.md) を読んで、その手順を上から実行する**（環境確認 → 取得 → ビルド →
デザインプロジェクト作成 → AI 用ワークスペース展開 → サーバーとデザイナの起動）。質問は最小限、既定値で一本道。

**ほかの人が作ったリポジトリを取得（clone / pull）した直後**（`Source/` と `DesignProjects/` が既にあり、`.claude/settings.local.json` が無い）なら、
上の手順を最初から実行せず、同じ文書の末尾の **「チームで共有する」の「取得した側」** を実行する（マシンごとの設定と DB を作り直す。既にあるデザインプロジェクトは消さない）。
ユーザーが「git に push したい」「共有したい」と言ったときは、同じ節の「共有する側」。

## このフォルダで AI エージェントができること（優先順）

セットアップ後のフォルダ構成。**ホストを触る人はリポジトリのルートで、デザインを作る人は `DesignProjects/<デザイン名>/` で** エージェントを起動する。
ルートで起動してもデザインは編集できる（ルートの許可・フックの設定（Claude Code / Copilot は `.claude/settings.local.json`、Codex は `.codex/`）に同じ許可があり、フックが各デザインワークスペースの自動更新を代行する）。

```
<ROOT>/
├── CLAUDE.md                        ← この文書 (ホスト側の説明・作業ルール。全エージェント共通)
├── AGENTS.md                        ← Codex / GitHub Copilot の入口 (この文書を読ませ、差分だけを書く)
├── .claude/                         ← Claude Code の設定。settings.json (共通・コミット済み) と settings.local.json (デザイナ exe パス入りの許可・フック。developer-workspace が生成。gitignore。Copilot もフックを読む)
├── .codex/                          ← Codex の設定。hooks.json と rules/codeer-lowcode.rules (settings.local.json と同じ許可・フック。developer-workspace が生成。gitignore)
├── AIForDeveloper/                  ← ホスト (C#) を触る AI エージェント向けの文書
│   ├── claude-code-setup.md         ←   セットアップ手順 (コミット済み・AI が実行する)
│   ├── claude-code-update.md        ←   最新化の手順 (同上)
│   ├── starter-origin.json          ←   書き出し元のテンプレートの版 (最新化で比べる元。コミットする)
│   ├── settings.local.json.sample   ←   ルートの許可・フックの雛形 (コミット済み。developer-workspace が exe パスを入れて .claude/settings.local.json と .codex/ を作る)
│   ├── hooks/                       ←   ルート用フック (DesignProjects/*/ のワークスペースを巡回して最新化・ライセンスで編集を止める・リポジトリを取得した直後に無い設定を知らせる。コミット済み)
│   └── _specs/                      ←   ライブラリの拡張点リファレンス (デザイナの developer-workspace が生成。gitignore)
├── Source/                          ← ホストのソース (C#: LowCodeApp.sln / Server / Client / Client.Shared / Designer / LicenseRegisterCli)。最後の手段
├── DesignProjects/                  ← デザインプロジェクト (画面・データ・スクリプト)。1 フォルダ = 1 デザイン
│   └── <デザイン名>/                ←   AI 用ワークスペース (デザイン担当者はここで起動)
│       ├── CLAUDE.md                ←     デザイン作業の規約 (デザイナが生成。全エージェント共通)
│       ├── AGENTS.md                ←     Codex / GitHub Copilot の入口 (デザイナが生成)
│       ├── AIForDesigner/   ←     デザインの作り方・仕様・カタログ (デザイナが自動生成。手で編集しない)
│       ├── Project.md               ←     このデザイン固有のルール (ユーザー所有。守る)
│       ├── ddl/  docs/              ←     テーブル定義 SQL / このデザイン固有の文書
│       └── design/                  ←     デザイン本体 (app.clprj / Modules / PageFrames …)。デザイナが開く・デプロイされる範囲
├── Local/                           ← ローカル実行用 (Data = SQLite / Designs = デプロイ先 App.zip / Storages / Font)
└── .vscode/                         ← VS Code の起動・ビルド設定 (Visual Studio が無い環境向け)
```

1. **画面・データ構造・業務ルールの追加変更 → `DesignProjects/<デザイン名>/design/` を編集する（ローコード）。** やり方は
   そのフォルダの `CLAUDE.md` と `AIForDesigner/CLAUDE.md`（**着手前に必ず読む**。ルートで起動したエージェントがデザインを触るときも同じ）。
   デザインの変更に C# の再ビルドは要らない。反映はデザイナの「送信」か CLI の `deploy`
2. **設定で表せないことだけスクリプト（`*.mod.cs`）。最小限に。** スクリプトを書く前に「既存フィールド／プロパティで代替できないか」を必ず問う
3. **C#（このリポジトリの `Source/`）を触るのは最後の手段。** フィールド型そのものが無い・性能をコードで改善したい・独自 API / 外部連携が要る、
   などローコードの範囲で不可能と確定したときだけ。やり方は下の「ホストのカスタマイズ」と `AIForDeveloper/_specs/HostCustomization.md`

**サンプルを土台にしない・頼まれていないものを作らない**: ユーザーのアプリは `Empty` から作った `DesignProjects/Project/`（セットアップ既定。フォルダはリネームしてよい）。
サンプル集（`DesignProjects/PatternShowcase/`）はユーザーが希望したときだけ別のデザインプロジェクトとして展開し、そこに増築しない。参考実装は各ワークスペースの `AIForDesigner/_samples/` に常にある。
既存のデザインがサンプル由来なのにユーザーが自分のアプリを求めたら、空のプロジェクトから作り直すことを提案して確認する（下の「デザインプロジェクトの切り替え」）。

**自動テスト (Selenium)**: ユーザーが求めたら `DesignProjects/<デザイン名>/AIForDesigner/Docs/SeleniumTestGuide.md` の手順で。デザイナの `selenium-test-init` がテストプロジェクトの雛形（WebDriverManager / DataManager / ログイン / スモークテスト）を展開し、`pageobject` が PageObject を生成する。テスト対象はユーザーのデザインプロジェクトで、置き場は `Source/LowCodeApp.SeleniumTest`（`LowCodeApp.sln` に追加する）。
<!-- maintainer-only -->リポジトリには同じ雛形のコピー `Source/Hosts/Common/LowCodeApp.SeleniumTest` が各 Web バリアントの `LowCodeApp.sln` に入っている（ホスト自身のテスト用。VSIX・export-app には含めない）。<!-- /maintainer-only -->

**最新化**: ユーザーが「最新化して」「パッケージを最新にして」と言ったら [AIForDeveloper/claude-code-update.md](AIForDeveloper/claude-code-update.md) の手順で行う
（パッケージの版を上げ、ホストのコードをテンプレートの最新に揃えるかは**ユーザーに確認してから**。`.csproj` の版を手で上げるだけで済ませない）。

`AIForDeveloper/_specs/` が無い（セットアップ前・パッケージ更新後）なら `developer-workspace`、デザインプロジェクトの `AIForDesigner/` が無いなら
`ai-workspace` で展開する（コマンドは `AIForDeveloper/claude-code-setup.md` の Step 5 / Step 7）。

<!-- maintainer-only -->
## バリアントの選び方

公開しているホストは 4 つ。**既定は `Cookie`**（Visual Studio テンプレート名も接尾辞なしの `Elaphos`）。

| フォルダ | 用途 | 選ぶ基準 |
|---|---|---|
| `Source/Hosts/Cookie/` | Web（WASM クライアント + ASP.NET Core サーバー）、Cookie 認証（ユーザーテーブルでパスワード検証） | 業務アプリの既定。Entra ID / Google / AWS Cognito / 汎用 OIDC のログインは `appsettings` の `ExternalLogins` に書くだけで足せる（Extras.Server の外部ログイン。手順は Codeer.LowCode.Blazor.Extras の `docs/ExternalLogin.md`、方針コードは `Server/Infrastructure/ExternalLoginUserResolver.cs`）。TOTP など他の認証を組むときもここを土台にする（cookie スキームと `[Authorize]`、現在ユーザー解決はそのまま使え、ログインの発行方法だけ差し替える）。定期処理・一括取込のバッチはこのサーバーのジョブモード（`LowCodeApp.Server/Jobs/README.md`）で、別ホストにしない |
| `Source/Hosts/Maui/` | `Cookie` + .NET MAUI（Android/iOS）クライアント | スマホアプリとして配布したい。デザイン変更はストア更新なしで反映される |
| `Source/Hosts/Wpf/` `Source/Hosts/WinForms/` | デスクトップ単体（サーバー機能を同一プロセスに内包） | サーバーを立てない・オフライン寄り |

`Source/Hosts/` にはほかに `MultiTenant`（マルチテナント）も**保守用**に置いてあるが、
テンプレートとしては提供していない。ユーザーに勧めない（認証なしが要るときは下の「認証を外す」）。

<!-- /maintainer-only -->
### 認証を外す（前段のリバースプロキシや Easy Auth で守られている等、ログイン画面が要らないとき）

`Cookie` から引き算する。触るのは 6 か所: `Server/Infrastructure/CookieAuthentication.cs`（cookie スキームの登録。`Program.cs` の呼び出しごと）、
`Server/Controllers/AccountController.cs`（ID/パスワードの検証の流れは Extras.Server の `PasswordLogin`。表・列はユーザーモジュールのデザインから）、`Server/Infrastructure/ExternalLoginUserResolver.cs` と `Extras/ExternalLoginTable.cs`（+ `appsettings*.json` の `AllowPasswordLogin` / `LoginLockout` / `TotpLogin` / 外部 IdP セクションと `SystemConfig` の該当プロパティ）、
各 Controller の `[Authorize]`、`Client/wwwroot/login.html` と `Client/LoginInfo.cs`（`Program.cs` / `NavigationService.cs` のログイン遷移）、
`Infrastructure/DataService.cs` の現在ユーザー解決（前段認証のヘッダから取るか固定値にする）。

### サブパスで公開する（`https://host/portal/` のように、サイトのルート以外に置くとき）

触るのは 1 か所: `Client/wwwroot/index.html` の `<base href="/" />` を `<base href="/portal/" />` にする（末尾の `/` が必要）。
IIS ではサイトの下に同じパス（`/portal`）の「アプリケーション」として配置する（仮想ディレクトリや URL 書き換えでは置かない。`Program.cs` に `UsePathBase` も足さない）。
ホストのコードで URL を書き足すときは先頭に `/` を付けない（`"api/..."`・`"login.html"`。`/` 始まりはサイトのルートを指すので、サブパスで届かなくなる）。

## 共通の構成

- `LowCodeApp.Server`（デスクトップは `LowCodeApp.Wpf` / `LowCodeApp.WinForms`）: サーバー。`Program.cs` で `SystemConfig` に appsettings を流し込み、
  Controller（`ModuleDataController` 等）が API を出す。DB は `Codeer.LowCode.Blazor.DbAccess`。
  Server のフォルダは `Infrastructure/`＝ホストの骨（DataService / RequestDesign / AppDesign / SystemConfig / CustomizedModuleDataIO / 認証）、`Extras/`＝Extras ライブラリの結線（対応表とその設定 POCO）、
  `Controllers/`・`Jobs/`。Wpf / WinForms は骨が `Services/`（本当の DI サービス）で、対応表だけ `Extras/`
  - `Infrastructure/CustomizedModuleDataIO.cs` — `PasswordHashingModuleDataIO`（行を書くときのパスワードのハッシュ化）を継承。コンストラクタでインターセプタの登録（監査 → 編集履歴 → 意味検索の順）と一括 INSERT の閾値。保存を変えたいときは `AddAsync` / `BulkAddAsync` / `UpdateAsync` を override する（base を呼ぶ）
  - `Extras/FileStorageTable.cs` — appsettings の保存先設定 → `IFileStorage`（FileSystem / Azure Blob / S3）
  - `Extras/MailSenderTable.cs` — 送信インフラ名 → `IMailSender`（Smtp / GraphApi / Gmail）
  - `Extras/AIChatAgentTable.cs`（Cookie）— AIChatField の Agent 名 → `IAIChatAgent`。`ModuleDataAccess` は `ModuleDataAccessAgent`（ログインユーザーの権限でレコードを読み、本体の集計 API で集計・クロス集計。ツール呼び出しごとに `new DataService(userId)` を開き、接続 `DbAccess` も渡すので `AIChat:ModuleDataAccess` の SQL タイムアウトが効く。AI に見せる設計は `designForFront` に渡した「そのユーザーへ画面用に送るデザイン」（`LoadedDesign.ForFrontDesignData`。引数の現在のユーザーは Agent が渡す）で、DB の表名・列名は入っていない）。`RawDataAccess` は Extras.Server の `RawDataAccessAgent`（AI が DB を読み取り専用 SQL で集計・グラフ化して答える。`AIChat:RawDataAccessDataSources` に AI 用のデータソースを書いたときだけ作る）。どちらも `AISettings` の Azure OpenAI が必要。Agent が空・表に無い名前はチャットが未登録のエラーになる。受け口は共通の API (`Controllers/ExtrasController.cs` → `Extras/ExtrasApiTable.cs` の `AIChatApi`)。補足文書はデザインプロジェクトの `Resources/{DocumentFolder}/*.md|*.txt`（本体の `DesignDataFileManager.GetResourceTexts` で読む）
  - `Extras/SemanticSearchTable.cs`（Cookie）— SemanticSearchField（意味検索）のサーバー側入口 `SemanticSearchService` をプロセスに 1 つ（`SemanticSearchTable.Service`）。埋め込みプロバイダは appsettings の `SemanticSearch.EmbeddingProvider` の呼び名（`AzureOpenAI` / 独自）で対応表（`CreateEmbeddingProvider`）から選ぶ。保存時の索引付けは `CustomizedModuleDataIO`、再索引は共通の API (`ExtrasApiTable` の `SemanticSearchApi`)、AI チャットの search_records は `AIChatAgentTable` が同じインスタンスを渡す。DB 側ベクトル検索なので対象モジュールのデータソースは PostgreSQL（pgvector）か SQL Server 2025
  - `Infrastructure/DataService.cs` — 1 リクエスト分の DB アクセス・現在ユーザー（`IAuthenticationContext`）
  - `Controllers/` — Web API。独自の API を足すときは `ExtrasController.cs` と同じ形（`[Authorize]`・`[AutoValidateAntiforgeryToken]` を付け、`DataService` を注入する）
  - `Jobs/`（Cookie）— ジョブ（バッチ）モード。`dotnet LowCodeApp.Server.dll job <ジョブ名> [引数...]` で Web ホストを立てずに `IJob` を 1 つ実行して終了コードを返す（`Jobs/README.md`。Azure WebJobs / タスクスケジューラから起動。動かすユーザーは、ジョブが指したサービスアカウント（appsettings の `ServiceAccounts`。指さなければ匿名））。画面のボタンからは Extras の `JobTriggerField` で起動する（クライアントは共通の API `/api/extras` へ Feature=Job → `Controllers/ExtrasController.cs` → `ExtrasApiTable` の `JobTriggerApi` がデザインの `JobName` のジョブを押したユーザーで `JobRuntimeHost.RunFromScreenAsync` に渡す（デザインの `JobTriggerField` の `ProcessType` で別プロセスかプロセス内実行）。別プロセスの起動とジョブモード (`JobRuntime`)・同時実行と状態の管理 (`JobTriggerTracker`) は Extras.Server の持ち物で、テンプレにあるのはジョブの一覧と実行先の振り分けと `DataService` の組み立て (`Jobs/JobRuntimeHost.cs`) だけ）
- `LowCodeApp.Client`: Blazor WebAssembly。`Pages/LowCodePage.razor` がローコードページのホスト
- `LowCodeApp.Client.Shared`: クライアント共通サービス（`AppInfoService`/`ModuleDataService`/`NavigationServiceBase`）。
  Web・デスクトップ・モバイルで共有。**独自フィールド型・ProCode コンポーネント・スクリプト用サービスはここに置く**
  （Server / Client / Designer の 3 プロセスすべてから参照されているため）。`Samples/` に ProCode とコードビハインドの実例
- `LowCodeApp.Designer`: ビジュアルデザイナ（WPF）。デザインファイル（JSON/SQL/C# スクリプト）を編集する。
  `App.xaml.cs` が拡張の登録場所（テンプレート・ツールメニュー・スクリプト型・AI チャット）。
  exe は `Source/Hosts/Common/LowCodeApp.Designer/bin/Debug/net10.0-windows/LowCodeApp.Designer.exe`。
  GUI を出さない CLI（`designcheck` / `sql` / `rename-*` / `template-create` / `deploy` / `api` / `ai-workspace` …）を持つ。
  **GUI サブシステムの exe なので PowerShell からは `Start-Process -Wait` で呼び、結果は `--out` の JSON で受ける**
- `LowCodeApp.Maui`（Maui のみ）: MAUI クライアント。`README.md` に接続先・証明書・起動手順

## ビルドと起動（Visual Studio が無くてもよい）

```powershell
dotnet build Source/Hosts/Cookie/LowCodeApp.sln                                   # 初回は NuGet 復元で数分
dotnet run --project Source/Hosts/Cookie/LowCodeApp.Server --launch-profile https  # https://localhost:7137
Source/Hosts/Common/LowCodeApp.Designer/bin/Debug/net10.0-windows/LowCodeApp.Designer.exe DesignProjects/<デザイン名>/design   # 引数のフォルダのプロジェクトを開いて起動
```

- 前提: .NET 10 SDK（Visual Studio 2026 に同梱）
- Visual Studio 2026: `LowCodeApp.sln` を開き `LowCodeApp.Server` を F5。デザイナは `LowCodeApp.Designer` を「新しいインスタンスを開始」
- VS Code: ルートの `.vscode/launch.json` に **Server** / **Designer** 構成がある（Cookie と `DesignProjects/Project/design`。デザインプロジェクトをリネームしたら `Project` を置換する）。拡張は C# Dev Kit
- **サーバーの扱い**: ユーザーが VS / VS Code で起動していればそれを使う（勝手に止めない・再起動しない。再起動が必要なときはその旨を伝える）。起動していなければ Claude Code が上の `dotnet run` をバックグラウンドで起動してよい（動作確認用。自分で起動したものは自分で止めてよい）。ユーザーに「起動しないで」「止めて」と言われたらやめる
- C# を変えたら Server / Designer の再ビルドと再起動が必要。デザインの変更はスクリプト（`*.mod.cs`）もテーブル定義の変更のあとも、デプロイだけで反映（サーバーの再起動は要らない。開いているブラウザは読み込み直す）
- **`dotnet build` が `error CLB0001` で止まったらライセンスの問題**（開発ライセンスかトライアルがあるマシンでだけビルドできる。デザイナも同じ理由でビルドできない）。C# やビルドの設定を書き換えて回避しない。エラーの文で分ける: 「混み合っています」→ しばらくしてからビルドし直す／「ライセンスサーバーにも接続できません」→ ネットワークにつなぐか、次の手順で登録する／それ以外（トライアルの期間終了・期限切れ・開発ライセンスでない）→ ライセンスを登録する。登録は `Source/Hosts/Common/LowCodeApp.LicenseRegisterCli`（ライセンスが無くてもビルドできる）を自分で `dotnet build` し、できた `bin` 以下の `LowCodeApp.LicenseRegisterCli.exe` のフルパスを入れた `"<exeのフルパス>" activate -k "<ライセンスキー>" -c "<登録名>"` を示して、**管理者権限のターミナルで**ユーザーに実行してもらう（昇格が要るので AI は実行できない。ライセンスキーは聞かずにプレースホルダのまま示す）。ネットにつながらない環境は `activate -o` で登録データを作り、取得したライセンス文字列を `import -i <ファイル>` で取り込む（オンラインマニュアルの「ライセンス」）。登録が済んだと言われたら `dotnet build` し直して通ることを確かめる

## appsettings リファレンス（`appsettings.json` / `appsettings.Development.json`）

`Program.cs` が `builder.Configuration.Bind(SystemConfig.Instance)` で `Infrastructure/SystemConfig.cs` に入れる（セクション名 = プロパティ名。設定を足すときは `SystemConfig` にプロパティを足すだけ）。**接続文字列・鍵など秘密情報は `appsettings.Development.json`（gitignore 対象。項目を足したら、値を空にした同じ項目を隣の雛形 `appsettings.Development.json.sample` にも足す）か環境変数**。
`appsettings.json` には名前と種別だけ書く。

| キー | 型 | 意味 |
|---|---|---|
| `ConnectionStrings:<Name>` | string | `DataSources[].Name` と同名で接続文字列。SQLite なら `Data Source=<パス>;`、PostgreSQL なら `Host=...;Username=...;Password=...;Database=...` 等（Npgsql / SqlClient / MySqlConnector / Oracle の書式） |
| `DataSources[]` | `{ Name, DataSourceType }` | データソース。`DataSourceType` は `SQLite` / `PostgreSQL` / `SQLServer` / `MySQL` / `Oracle`。デザインプロジェクトの `designer.settings.json` の `DataSources[].Name` と一致させる。テンプレの既定には標準テンプレート 6 種のデータソース名（`SampleSQLite` / `PatternsSQLite` / `Inventory` / `Sfa` / `ProjectManagement`）が入っている |
| `DesignFileDirectory` | string | デザイン（`App.zip`）を読むフォルダ。デザイナのデプロイ先と同じにする |
| `FontFileDirectory` | string | PDF 出力用フォント。`Local/Font` に Noto Sans JP（`NotoSansJP.ttf` = 通常 / `NotoSansJP#b.ttf` = 太字。SIL Open Font License、`OFL.txt` 同梱）が入っている。他のフォントを足すときも `<名前>.ttf` / `<名前>#b.ttf` の組で置く |
| `FileSystemStorages[]` | `{ Name, Directory }` | FileField の保存先（ローカルフォルダ）。`designer.settings.json` の `FileStorageNames` と `Name` を一致させる |
| `AzureBlobStorages[]` / `S3Storages[]` / `FileStorages[]` | | 保存先の他方式。項目は `api --type Codeer.LowCode.Blazor.Extras.Server.FileManagement.AzureBlobStorageSettings --assembly <Server の bin にある Codeer.LowCode.Blazor.Extras.Server.dll のパス>` で確認 |
| `TemporaryFileTableInfo[]` | `{ DataSourceName, Table, GuidColumn, CreatedDateTimeColumn, OwnerColumn? }` | アップロード一時ファイルの管理テーブル（データソースごと）。`OwnerColumn` は任意。指定するとアップロードした人を記録し、その一時ファイルを保存・プレビューできるのを同じ人に限る (列を足して設定に書く) |
| `UseHotReload` | bool | デザイン変更を SignalR でブラウザに即反映（開発時 true） |
| `CanScriptDebug` | bool | ブラウザでスクリプトのデバッグ情報を出す（開発時 true） |
| `SqlLog` | bool | 実行 SQL をログに出す |
| `IsLicenseAutoUpdate` | bool | ライセンスの自動更新。`DomainLicense`（string）はドメイン単位ライセンスのキー。**トライアルは何も設定しなくても動く** |
| `Mail` | `{ DefaultInfraName, DefaultBulkInfraName, HistoryModuleName }` | メール送信の既定インフラ名（`MailSenderTable` のキー）と送信履歴モジュール |
| `Smtp` / `GraphApi` / `Gmail` | | 送信インフラごとの設定。項目は `api --type Codeer.LowCode.Blazor.Extras.Server.Mail.SmtpSettings --assembly <同上の dll パス>` 等で確認 |
| `AISettings` | `{ OpenAIEndPoint, OpenAIKey, ChatModel, DocumentAnalysisEndPoint, DocumentAnalysisKey }` | AI 文書解析と AI チャット（Azure OpenAI / Document Intelligence）。未使用なら空 |
| `SemanticSearch`（Cookie） | `{ EmbeddingProvider: "" }` | 意味検索（SemanticSearchField）の埋め込みプロバイダの呼び名（`SemanticSearchTable.CreateEmbeddingProvider` のキー）。空なら文章だけ保存され意味検索なし |
| `AzureOpenAIEmbedding`（Cookie） | `{ EndPoint, Key, Deployment, Dimensions }` | `EmbeddingProvider: "AzureOpenAI"` のときの Azure OpenAI 埋め込みモデル。`Dimensions` は DB のベクトル列の次元と合わせる |
| `AIChat`（Cookie） | `{ RawDataAccessDataSources: [], RawDataAccess: {…}, ModuleDataAccess: {…} }` | AI チャットの `RawDataAccess`（`RawDataAccessAgent`。DB を SQL で直接読む）が読むデータソース名。空なら `RawDataAccess` は作られず、使うとチャットが未登録のエラーになる。**何を読めるかは DB 側で決める**: 本番は AI 用の読み取り専用 DB ユーザー（見せてよい表・列だけ GRANT）で接続するデータソースを別に用意してここに書く。`RawDataAccess` は DB の負荷の上限（Extras.Server の `RawDataAccessOptions` にそのまま束縛）: `CommandTimeoutSeconds`（SQL 1 文の秒数・30）/ `MaxQuerySecondsPerReply`（1 返事の SQL 合計秒数・0 = 無効）/ `MaxConcurrentQueries`（データソースごとの同時実行本数・0 = 無効）/ `CancelQueryAtRowLimit`（行数上限で DB のクエリを中止・true）/ `LargeTableRows`（この行数以上の表を索引の先頭列と一緒に AI に伝える・100000）。0 / false で無効。待たせる・断る種類（合計時間・同時実行）は既定で無効。`ModuleDataAccess` は `ModuleDataAccessAgent` の上限（`CommandTimeoutSeconds` / `MaxQuerySecondsPerReply` / `MaxConcurrentQueries`。既定はすべて 0 = 無効） |
| （ログインのユーザーテーブル） | 設定なし | ユーザーモジュール（`CurrentUserModuleDesignName`）のデザインから引く: 表 = `DbTable`、ID = `IdField`、ログイン ID / 外部 IdP の突き合わせ / 有効フラグ / 表示名 = `LoginAccountContractField` の役割、ハッシュ / ソルト = 契約の照合用の列、セッションの印 = 契約の `DbColumnSessionStamp`（設定するとログイン済み Cookie をリクエストごとに照合し、パスワード変更・`IsActive` 偽の保存・管理者の失効ボタン（`SessionRevokeButtonField`）の後の Cookie を 401 にする。`CookieAuthentication.cs` の `OnValidatePrincipal`。Cookie の有効期間（スライディング。「ログイン状態を保持する」は 14 日・それ以外は 8 時間）もそこ）。初期ユーザーはサーバーが作らない（テンプレートの SQLite に `admin`/`admin` が入っている。本番 DB は Starter の README（https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Starter ）の「本番の DB に最初の管理者を入れる」） |
| `AllowPasswordLogin`（Cookie） | `true` | ID/パスワードのログインを出すか。外部 IdP 専用なら `false` |
| `EntraLogin` / `GoogleLogin` / `CognitoLogin` / `OidcLogins`（Cookie） | なし | 外部 IdP。`ClientId` を書いたものだけ有効（Extras の `docs/ExternalLogin.md`） |
| `LoginLockout`（Cookie） | `{ MaxFailedAttempts: 10, LockoutMinutes: 5, MaxLockoutMinutes: 1440 }` | パスワードログインの総当たり対策。ログインの失敗（パスワード・二要素認証のコードの不一致。メールのワンタイムコードを送った回も数える）がアカウントごとに続けて `MaxFailedAttempts` 回で、そのアカウントを最後の失敗から `LockoutMinutes` 分受け付けない（ロック中は 429）。ロックが繰り返されるたびに長さは倍（上限 `MaxLockoutMinutes`）、サインインできたら元に戻る。存在しないログイン名も同じように数える（429 でアカウントの有無が分からないように）。`MaxFailedAttempts` を 0 で無効。回数は `IDistributedCache` に置く（複数インスタンスなら共有キャッシュに。Extras の `docs/Authentication.md`） |
| `TotpLogin`（Cookie） | `{ Issuer }` | 認証アプリの二要素認証の表示名。有効・無効はデザイン（`LoginAccountContractField` の TOTP 列）で決まる（Extras の `docs/TwoFactorLogin.md`） |
| `EmailOtpLogin`（Cookie） | すべて任意 | メールのワンタイムコードの二要素認証（`MailInfraName` / `Subject` / `Body` / `CodeLifetimeMinutes` / `MaxAttempts`）。有効・無効はデザイン（`LoginAccountContractField` の `TwoFactorEmail`）で決まる |
| `ServiceAccounts`（Cookie） | `[{ Name, User }]` | ジョブと `OAuthServer:Clients` が名前で指すサービスアカウント（`Server/Jobs/README.md`）。`Name` = サービスアカウントの名前（`IJob` の `ServiceAccount`、デザイナで作った Job のプロパティ `ServiceAccount` がこれを指す）。`User` = そのユーザーのログイン ID。指していないジョブは起動したユーザーの権限で動く |
| `Mcp`（Cookie） | すべて任意 | MCP の口（Claude などの MCP のクライアントが、ログインした人の権限でアプリのデータを読む。結線は `Server/Extras/McpServer.cs`）。`Enabled`（既定 false）で口 `/mcp` を出す。`Scopes` = 使わせるスコープ（有効にするなら必須。空だと起動時にエラー。`data.read` = 読む。`data.write` を足すと、レコードを追加・変更・削除する道具も出る）、`DocumentFolder` = AI に渡す業務の説明のフォルダ（デザインの `Resources` からの相対パス。用語や計算の決まりなど、設計から分からないことを `.md` に書く）、`ModuleDataAccess` = 1 回に返す件数などの上限。クライアントには `https://<アプリの URL>/mcp` を入力する（Extras の `docs/McpServer.md`） |
| `RestApi`（Cookie） | すべて任意 | REST の API（ほかのシステムがレコードを読み書きする。口は `Server/Controllers/RestApiController.cs`、結線は `Server/Extras/RestApi.cs`）。`Enabled`（既定 false）で `/api/v1` を出す。`Scopes` = 使わせるスコープ（有効にするなら必須。空だと起動時にエラー。読むだけなら `data.read`、書き込みも使うなら `data.write` を足す）、`MaxConcurrentRequests` = 同時に処理する要求の数の上限（つないだプログラムとユーザーの組ごと。超えると 429）、`Options` = 件数や本文の大きさの上限（`RestApiOptions`）。使い方は Extras の `docs/RestApi.md`。IIS に WebDAV を入れていると PUT と DELETE が届かないので、サイトから WebDAV を外す |
| `OAuthServer`（Cookie） | すべて任意 | `Mcp` と `RestApi` のアクセストークンを発行する認可サーバー（結線は `Server/Extras/ApiAuthorization.cs`。どちらかが有効なら動く）。`RedirectUris` = 自分で登録するクライアントに認める戻り先（claude.ai のコネクターは `https://claude.ai/api/mcp/auth_callback`）、`AllowLoopbackRedirect` = 利用者の PC で動くクライアント（Claude Code など）を認める、人のいない連携（夜間バッチ・ほかの業務システム）の ID と秘密は、アプリの画面で発行する（デザイナの Tools > API クライアントのセットアップで登録のモジュールを作る。設定は要らない）。`Clients` = 設定で登録するクライアント（鍵で認証する連携など。サーバー間連携は `ServiceAccount` に `ServiceAccounts` の名前を書く。秘密は `appsettings.json` に書かず user-secrets か環境変数に置く）。本番では `AllowedHosts` に公開するホスト名を書く。HTTPS を手前のプロキシで受ける配置では、環境変数 `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` を設定する（無いと発行者の URL が http になる）。詳細は Extras の `docs/OAuthServer.md` |
| `Logging` / `AllowedHosts` | | ASP.NET Core 標準 |

**DB を SQLite から PostgreSQL 等に変える手順**: ① `appsettings.json` の `DataSources[].DataSourceType` を変える ② `appsettings.Development.json` の接続文字列を差し替える
③ デザインプロジェクト側 `DesignProjects/<デザイン名>/design/designer.settings.json` の `DataSourceType` と `designer.settings.Development.json` の接続文字列も同じに ④ テーブルはデザイナの
Tools メニュー（DDL 生成）か CCFD の `sql` CLI で作る。DB プロバイダは `Codeer.LowCode.Blazor.DbAccess` に同梱済みで追加パッケージは不要。

## デザインプロジェクトの切り替え（サンプル集の追加・表示・削除）

ホストが配信するデザインは 1 つ（`DesignFileDirectory` の `App.zip`）。デザインプロジェクトは `DesignProjects/` にいくつ置いてもよいが、
サーバーが読むのは最後にデプロイしたもの。

- **表示を切り替える**: 見たいデザインを `deploy "DesignProjects/<名>/design" --out Local/deploy.json` でデプロイし直す（App.zip が上書きされる。サーバー再起動は不要、ホットリロードで反映）。ユーザーのアプリ（`DesignProjects/Project`）はデータソース `Main`（`Local/Data/main.db`）、標準テンプレートから作ったものは各テンプレートのデータソース（`C:\Codeer.LowCode.Blazor.Local\Data`）で、どちらもホストの appsettings に入っているので接続文字列の変更は要らない（ホストの appsettings に全テンプレートのデータソースが入っている）
- **サンプル集を追加する**（ユーザーが「サンプルを見たい」と言ったとき）: `template-create --name PatternShowcase --out-dir DesignProjects/PatternShowcase/design --data-dir C:\Codeer.LowCode.Blazor.Local\Data --deploy-dir Local/Designs --out Local/tc.json` → `ai-workspace DesignProjects/PatternShowcase --project design`。これで表示はサンプルに切り替わるので、ユーザーのアプリに戻すときは上の deploy
- **サンプル集を消す**: デザイナを終了 → `DesignProjects/PatternShowcase/` を削除 → `C:\Codeer.LowCode.Blazor.Local\Data\sqlite_patterns_v*.db` を削除 → ユーザーのアプリを deploy し直す

新しいデザインプロジェクトを作って切り替える手順（DESIGNER_EXE = `Source/Hosts/Common/LowCodeApp.Designer/bin/Debug/net10.0-windows/LowCodeApp.Designer.exe`。GUI 系 exe なので `Start-Process -Wait` + `--out`）:

1. 作る: `template-create --name Empty --out-dir DesignProjects/<アプリ名>/design --data-dir C:\Codeer.LowCode.Blazor.Local\Data --deploy-dir Local/Designs --out Local/tc.json`
   （テンプレートはすべて Cookie 認証向けで AppUser と admin/admin を含む。`template-list` で一覧。テンプレート付属の SQLite が `C:\Codeer.LowCode.Blazor.Local\Data` に置かれ（デザイナの GUI がテンプレートから作るときと同じ場所。サーバーの `ConnectionStrings` もここを指したままにしてある）、`design/designer.settings.Development.json` の接続文字列がそこを指し、`Local/Designs/App.zip` が**この新しいデザインで上書き**される）
2. ワークスペースを展開: `ai-workspace DesignProjects/<アプリ名> --project design --out Local/cw.json`（`CLAUDE.md` / `AIForDesigner/` / `Project.md` / `ddl/` / `docs/` ができる）
3. サーバーの `appsettings.Development.json` の `ConnectionStrings` を確認する。標準テンプレートのデータソース名（`SampleSQLite` / `PatternsSQLite` / `Inventory` / `Sfa` / `ProjectManagement`）と DB ファイル名は既に入っているので、標準テンプレートから作ったデザインなら変更不要。ユーザーのアプリ本体（セットアップの `DesignProjects/Project`）だけは、このアプリ固有の DB を持つためデータソース `Main`（`Local/Data/main.db`）に付け替えてある（手順は `AIForDeveloper/claude-code-setup.md` Step 6）。自前のデータソース名や DB にしたときだけ、`DataSources[]`（`appsettings.json`）と接続文字列を足す。サーバーを再起動
4. 以後のデザイン作業は `DesignProjects/<アプリ名>/` でエージェントを起動して行う。`.vscode/launch.json` の Designer 構成のフォルダも差し替える


## ホストのカスタマイズ（C#・最後の手段）

やり方の詳細と正確な API は `AIForDeveloper/_specs/HostCustomization.md`（デザイナの `developer-workspace` が生成。ライブラリ側の拡張点。無ければ `Start-Process -Wait` で `LowCodeApp.Designer.exe developer-workspace <ROOT> --out <json>` を実行して生成する）。
シグネチャは推測せず `LowCodeApp.Designer.exe api --type <FullName> --out <md>` で確認する（`Start-Process -Wait` で呼ぶ）。デザイナに載っていないサーバー側ライブラリ（`Codeer.LowCode.Blazor.Extras.Server` / `Codeer.LowCode.Blazor.DbAccess`）は `--assembly` に Server の `bin/Debug/net10.0/` にある dll のパスを渡す。

| やりたいこと | 場所 |
|---|---|
| 独自フィールド型 | `LowCodeApp.Client.Shared` に 4 ファイル（`XxxFieldDesign` / `XxxFieldData` / `XxxField` / `XxxFieldComponent.razor`）。登録不要（リフレクション検出）。デザイナのプレビューに CSS を出すには `App.xaml.cs` の `BlazorRuntime.InstallBundleCss("LowCodeApp.Client.Shared")`（既に呼んでいる） |
| 画面の一部を Blazor で書く / スクリプトの代わりに C# | `Client.Shared/Samples/ProCodeComponentSample.razor`（ProCodeField）/ `CodeBehindSample.cs`（コードビハインド。クラス名＝モジュール名）を写す |
| スクリプトから呼べるサービス・型 | `Client.Shared/Services/AppInfoService.cs` と `Designer/App.xaml.cs` の両方で `ScriptRuntimeTypeManager.AddService / AddType` |
| 保存・更新時の処理 | `Server/Infrastructure/CustomizedModuleDataIO.cs`（`PasswordHashingModuleDataIO` を継承。`AddAsync` / `BulkAddAsync` / `UpdateAsync` の override (base を呼ぶ)。コンストラクタには監査・編集履歴・意味検索のインターセプタの登録がある） |
| 独自 Web API | `Server/Controllers/` に Controller を追加（`ExtrasController` と同じ形。`[Authorize]`・`[AutoValidateAntiforgeryToken]` を付け、`DataService` を注入する）。スクリプトからは Extras の `WebApiService` で呼ぶ（`_script_catalog.md` に載る）。ほかのシステムがレコードを読み書きするだけなら、作らずに `RestApi` を有効にする |
| 定期処理・一括取込（バッチ） | `Server/Jobs/` に `IJob` を実装（完成形の例は `Server/Jobs/README.md`）。`dotnet LowCodeApp.Server.dll job <Name>` で実行（`Server/Jobs/README.md`）。モジュールを扱う C# クラスはデザイナの `poco` コマンドで `Client.Shared/Generated/Modules.g.cs` に生成する（手で書かない。手順は同じ README） |
| ファイル保存先・メール送信の独自実装 | `IFileStorage` → `FileStorageTable`、`IMailSender` → `MailSenderTable` に 1 行 |
| AI チャットの独自 Agent | `IAIChatAgent` を実装して `Server/Extras/AIChatAgentTable.cs` に 1 行。AIChatField のデザインの `Agent` にその名前を書く |
| 意味検索の埋め込みモデルを差し替える | `IEmbeddingProvider` を実装して `Server/Extras/SemanticSearchTable.cs` の `CreateEmbeddingProvider` に 1 行。appsettings の `SemanticSearch.EmbeddingProvider` にその名前を書く |
| デザイナのメニュー・チェック・テンプレート | `Designer/App.xaml.cs`（`DesignerEnvironment.AddMainMenu` / `AddCustomDesignCheckHandler` / `ProjectCatalog.Add`）。テンプレート・headless verb の登録は `base.OnStartup(e)` より前 |

## AI エージェントが作業するときの原則

- **テンプレのソースは自由に書き換えてよい。** 接着コードであり、ユーザーの所有物。守るべき境界は「NuGet パッケージの中」だけ
- **ライブラリで済むことを自前実装しない。** メール・承認・Excel/PDF・ファイル保存（S3/Azure）・AI 連携などは
  `Codeer.LowCode.Blazor.Extras` / `Extras.Server` にある。まず該当パッケージの API を探す（`api --assembly Codeer.LowCode.Blazor.Extras` / `api --assembly <Server の bin の Codeer.LowCode.Blazor.Extras.Server.dll>`）
- **秘密情報を書かない。** 接続文字列・API キーは `appsettings.Development.json` か環境変数。コミットに含めない。
  `appsettings.Development.json` / `DesignProjects/*/design/designer.settings.Development.json` の中身は、セットアップ手順で必要なとき以外は読まない
- **ビルドが通る状態で止める。** C# を触ったら `dotnet build Source/Hosts/Cookie/LowCodeApp.sln` を最後に実行する
- リネームは `LowCodeApp` の一括置換（ファイル名・フォルダ名・中身）。`x:Class`、`*.styles.css` のリンクも対象

## 初回セットアップの手順（手動で行う場合の要約。AI は AIForDeveloper/claude-code-setup.md）

1. サーバープロジェクトの `appsettings.Development.json`: 接続文字列、`DesignFileDirectory`、`FileSystemStorages`。
   既定は `C:\Codeer.LowCode.Blazor.Local\...` を指す。テンプレート用の接続文字列はデザイナのテンプレートが DB を置く場所と同じなのでそのまま使い、
   `DesignFileDirectory` / `FileSystemStorages` / `FontFileDirectory` はアプリ固有の場所（`<ROOT>\Local\...`）に向ける
2. `LowCodeApp.Designer` を起動してデザインプロジェクトを作る（テンプレートから選べる。デプロイ先を `DesignFileDirectory` に合わせる）か、
   `LowCodeApp.Designer.exe template-create --name <テンプレ> --out-dir DesignProjects\<デザイン名>\design --data-dir C:\Codeer.LowCode.Blazor.Local\Data --deploy-dir <DesignFileDirectory>`
3. サーバーを起動。テンプレートの SQLite には `admin`/`admin` が入っている（サーバーは初期ユーザーを作らない。本番 DB は Starter の README（https://github.com/Codeer-Software/Codeer.LowCode.Blazor.Starter ）の「本番の DB に最初の管理者を入れる」）
<!-- maintainer-only -->4. `Source/Hosts/Maui/` はサーバーを先に起動してからアプリを起動（`LowCodeApp.Maui/README.md`）<!-- /maintainer-only -->

## Claude Code 固有

Claude Code で使うときだけの話。Codex / GitHub Copilot はこの節を読み飛ばし、`AGENTS.md` に従う。

- 許可とフックは `.claude/settings.json`（共通の許可。`appsettings.Development.json` / `designer.settings.Development.json` の読み書きは ask。セッションの開始時に、このマシンにまだ無い設定を知らせるフックもここ）と `.claude/settings.local.json`（このマシンのデザイナ exe パス入りの許可リストとフック。`developer-workspace` が生成）にある
- デザイナ exe の場所が変わったら `developer-workspace` を実行し直す（`.claude/settings.local.json` の hooks 節と CLI 許可、`.codex/` を新しい exe に合わせて更新する。ユーザーが足した許可は残る）
- `.claude/settings.local.json` は作った・書き換えた時点から同じセッションで効く（再起動は要らない。「次のセッションから」と案内しない）。その後もデザイナの CLI のたびに確認が出るなら設定が読まれていないので、再起動して会話を引き継ぐようユーザーに頼む（ターミナルなら `claude --continue`）

<!-- maintainer-only -->
## このリポジトリの性質（保守者向け）

保守の手順（sln の再生成・VSIX・本体リポへのデバッグ用コピー）は [MAINTAINERS.md](MAINTAINERS.md)。要点だけ:
**このリポジトリがテンプレートの正本。** プロジェクトはそれぞれ 1 か所にだけある：`Source/Hosts/Common/*`（全バリアント共通）と
`Source/Hosts/<Variant>/LowCodeApp.<Own>`。各バリアントの `LowCodeApp.sln` は `Source/Tools/StarterTool assemble` の生成物で手で編集しない。
タグ＝フレームワークのバージョン。`git diff v1.3.20 v1.3.23 -- Source/Hosts/Cookie/` で追従差分が見える。
<!-- /maintainer-only -->
