# ホストソリューションのルートで Claude Code を起動したときに、配下の全デザインプロジェクトの
# Claude Code ワークスペース (DesignProjects/<名>/) を最新化するフック用スクリプト。
#
# 仕組み:
#   各ワークスペースにはデザイナの ai-workspace が置いた .claude/refresh-ai-workspace.ps1 があり、
#   デザイナ exe の更新を検知して AIForDesigner/ を作り直す (判定ロジックはそちらが持つ)。
#   このスクリプトは DesignProjects/*/ を巡回し、そのスクリプトを各ワークスペースをカレントにして呼ぶだけ。
#   デザインプロジェクトのフォルダ名は、ワークスペース直下で app.clprj を持つフォルダから求める (既定 design)。
#
# hook から:  powershell -NoProfile -ExecutionPolicy Bypass -File "AIForDeveloper/hooks/refresh-design-workspaces.ps1" "<デザイナexeのパス>"
# 常に exit 0 (セッション/プロンプトをブロックしない)。このファイルは BOM 付きの UTF-8 で保存する (Windows PowerShell 5.1 は BOM が無いと日本語を読み違え、コメントの次の行を実行しないことがある)。ホストのテンプレートが持つ (フックの設定はデザイナの developer-workspace が settings.local.json.sample から生成する)。

param(
    [Parameter(Mandatory = $true)][string]$Exe,
    [string]$DesignProjectsDir = 'DesignProjects'
)

$ErrorActionPreference = 'SilentlyContinue'

# 各ワークスペースのスクリプトの出力 (UTF-8) を文字化けさせずに受け取り、そのまま UTF-8 で出す
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

# 相対パスはホストのルート (このスクリプトのフォルダ AIForDeveloper/hooks の 2 つ上) を基準にする。呼び出し元の作業フォルダには依存しない
Set-Location -LiteralPath (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))

if (-not (Test-Path -LiteralPath $Exe)) { exit 0 }
if (-not (Test-Path -LiteralPath $DesignProjectsDir)) { exit 0 }

foreach ($ws in Get-ChildItem -LiteralPath $DesignProjectsDir -Directory) {
    $script = Join-Path $ws.FullName '.claude\refresh-ai-workspace.ps1'
    if (-not (Test-Path -LiteralPath $script)) { continue }

    $project = $null
    foreach ($d in Get-ChildItem -LiteralPath $ws.FullName -Directory) {
        if (Test-Path -LiteralPath (Join-Path $d.FullName 'app.clprj')) { $project = $d.Name; break }
    }
    if ($null -eq $project) { continue }

    Push-Location -LiteralPath $ws.FullName
    try {
        # 作り直したときにスクリプトが出す 1 行 (Claude Code の文脈に載る) は、どのワークスペースの話か分かるようにして渡す
        & powershell -NoProfile -ExecutionPolicy Bypass -File $script $Exe $project | ForEach-Object { "[$($ws.Name)] $_" }
    } finally {
        Pop-Location
    }
}
exit 0
