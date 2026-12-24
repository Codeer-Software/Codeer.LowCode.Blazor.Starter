# リポジトリを取得 (clone / pull) した直後のマシンで、まだ無いマシン固有の設定を見つけて知らせるフック用スクリプト。
#
# 仕組み:
#   デザイナ exe のパスが入る設定・サーバーとデザイナの開発用の設定 (接続文字列など) はマシンごとのもので、リポジトリに入らない (.gitignore)。
#   取得した直後はこれらが無く、フックも許可も効かない。このスクリプトは共有される .claude/settings.json から呼ばれ、
#   無いものを 1 回の出力で知らせる (エージェントの文脈に載る)。何も作らない・書き換えない。全部そろっていれば何も出さない。
#
# hook から:  powershell -NoProfile -ExecutionPolicy Bypass -File "AIForDeveloper/hooks/check-local-setup.ps1"
# 常に exit 0 (セッションをブロックしない)。

$ErrorActionPreference = 'SilentlyContinue'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

# ルート (このスクリプトのフォルダ AIForDeveloper/hooks の 2 つ上)
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)

# アプリのフォルダ (Source 直下にソリューションがある) で、デザインプロジェクトが 1 つ以上あるときだけ調べる (セットアップの途中では何も言わない)
if (-not (Get-ChildItem -LiteralPath (Join-Path $root 'Source') -Filter *.sln -File)) { exit 0 }
$designs = @(Get-ChildItem -LiteralPath (Join-Path $root 'DesignProjects') -Directory | Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName 'design\app.clprj') })
if ($designs.Count -eq 0) { exit 0 }

$missing = @()
if (-not (Test-Path -LiteralPath (Join-Path $root '.claude\settings.local.json'))) { $missing += '.claude\settings.local.json (デザイナ exe のパス入りの許可とフック)' }
# 雛形 (appsettings.Development.json.sample) のあるプロジェクトだけ (開発用の設定を持たなくてよいプロジェクトを数えない)
foreach ($sample in Get-ChildItem -LiteralPath (Join-Path $root 'Source') -Recurse -Depth 1 -Filter appsettings.Development.json.sample -File) {
    if (-not (Test-Path -LiteralPath (Join-Path $sample.DirectoryName 'appsettings.Development.json'))) {
        $missing += ('Source\' + $sample.Directory.Name + '\appsettings.Development.json (サーバーの開発用の設定)')
    }
}
foreach ($design in $designs) {
    if (-not (Test-Path -LiteralPath (Join-Path $design.FullName 'design\designer.settings.Development.json'))) {
        $missing += ('DesignProjects\' + $design.Name + '\design\designer.settings.Development.json (デザイナの開発用の設定)')
    }
}
if ($missing.Count -eq 0) { exit 0 }

'[セットアップ] このフォルダには、このマシン用の設定がまだありません (リポジトリを取得した直後の状態です):'
$missing | ForEach-Object { '  - ' + $_ }
'ほかの作業の前に AIForDeveloper/claude-code-setup.md の「チームで共有する」の「取得した側」の手順を実行すること (初回セットアップの Step 2・Step 6 は実行しない。既にあるデザインプロジェクトを消さない)。'
exit 0
