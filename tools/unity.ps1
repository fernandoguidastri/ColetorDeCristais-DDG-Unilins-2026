# Atalho para compilar, construir e gerar o build do Coletor de Cristais pela linha de comando.
# O Unity precisa estar FECHADO neste projeto (ele trava a pasta).
#
# Uso (no PowerShell, na pasta do projeto):
#   .\tools\unity.ps1 compile    → só compila os scripts
#   .\tools\unity.ps1 build      → roda o construtor (Coletor de Cristais > Construir Projeto Completo)
#   .\tools\unity.ps1 windows    → gera o build para Windows em Build_Windows\
#   .\tools\unity.ps1 smoke      → teste automático no build (percorre todas as fases sozinho)
#   .\tools\unity.ps1 perf       → mede o FPS de cada fase numa janela 1920x1080 (abre o jogo na tela)
#   .\tools\unity.ps1 balance    → um robô joga 3 partidas aceleradas na arena e anota como foram
#   .\tools\unity.ps1 all       → construtor + build para Windows + teste automático
#
# Se o Unity estiver em outro lugar, defina a variável UNITY_EXE antes:
#   $env:UNITY_EXE = "C:\caminho\Unity.exe"

param(
    [ValidateSet("compile", "build", "windows", "smoke", "perf", "balance", "all")]
    [string]$Action = "compile"
)

$ErrorActionPreference = "Stop"
$project = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path

# Versão do editor lida do próprio projeto (ProjectSettings/ProjectVersion.txt).
$versionLine = Get-Content (Join-Path $project "ProjectSettings\ProjectVersion.txt") | Where-Object { $_ -like "m_EditorVersion:*" }
$version = ($versionLine -split ":")[1].Trim()

$unity = $env:UNITY_EXE
if (-not $unity) { $unity = "C:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe" }
if (-not (Test-Path $unity)) {
    Write-Host "Unity.exe não encontrado em: $unity" -ForegroundColor Red
    Write-Host "Defina `$env:UNITY_EXE com o caminho correto."
    exit 2
}

# O Unity aberto neste projeto impede o modo batch.
$running = Get-CimInstance Win32_Process -Filter "Name='Unity.exe'" -ErrorAction SilentlyContinue |
    Where-Object { $_.CommandLine -and $_.CommandLine.ToLower().Contains($project.ToLower()) }
if ($running) {
    Write-Host "O Unity está aberto neste projeto. Feche-o e rode de novo." -ForegroundColor Yellow
    exit 3
}

function Invoke-Unity([string]$method, [string]$logName) {
    $log = Join-Path $project "Logs\$logName"
    New-Item -ItemType Directory -Force (Split-Path $log) | Out-Null
    $unityArgs = "-batchmode -nographics -quit -projectPath `"$project`" -logFile `"$log`""
    if ($method) { $unityArgs += " -executeMethod $method" }

    $label = $method
    if (-not $label) { $label = "compilação" }
    Write-Host "==> Unity $version : $label (log: Logs\$logName)" -ForegroundColor Cyan
    $start = Get-Date
    $proc = Start-Process -FilePath $unity -ArgumentList $unityArgs -Wait -PassThru -WindowStyle Hidden
    $secs = [int]((Get-Date) - $start).TotalSeconds

    # Mostra só as linhas que interessam: erros de compilação, exceções e mensagens das nossas ferramentas.
    if (Test-Path $log) {
        $lines = Select-String -Path $log -Pattern "error CS", "Compilation failed", "Exception", "\[BatchTools\]", "\[ProjectBuilder\]", "Scripts have compiler errors" |
            ForEach-Object { $_.Line.Trim() } |
            Where-Object { $_ -notmatch "^\d+(\.\d+)? (kb|mb)\s" } |   # relatório de tamanho do build
            Select-Object -Unique | Select-Object -First 60
        foreach ($l in $lines) {
            if ($l -match "error|Exception|FALHOU|failed") { Write-Host "   $l" -ForegroundColor Red }
            else { Write-Host "   $l" }
        }
    }

    if ($proc.ExitCode -eq 0) {
        Write-Host "OK ($secs s)" -ForegroundColor Green
    } else {
        Write-Host "FALHOU com código $($proc.ExitCode) ($secs s). Veja Logs\$logName" -ForegroundColor Red
    }
    return $proc.ExitCode
}

function Invoke-SmokeTest {
    $exe = Join-Path $project "Build_Windows\ColetorDeCristais.exe"
    if (-not (Test-Path $exe)) { Write-Host "Build não encontrado. Rode antes: .\tools\unity.ps1 windows" -ForegroundColor Red; return 4 }
    $log = Join-Path $project "Logs\smoke.log"
    Write-Host "==> Teste automático no build (log: Logs\smoke.log)" -ForegroundColor Cyan
    # -smokeshots: o teste salva fotos das telas em Logs\smoke_*.png (precisa de placa de vídeo, por isso sem -nographics).
    $proc = Start-Process -FilePath $exe -ArgumentList "-batchmode -smoketest -smokeshots -screen-width 1280 -screen-height 720 -logFile `"$log`"" -PassThru -WindowStyle Hidden
    if (-not $proc.WaitForExit(180000)) { $proc.Kill(); Write-Host "Tempo esgotado (3 min)." -ForegroundColor Red; return 5 }

    # A decisão (falhou / terminou) olha o log inteiro; a tela mostra só as primeiras 150 linhas.
    $lines = Select-String -Path $log -Pattern "\[SmokeTest\]", "Exception", "NullReference", "^\s*Error", "error" |
        ForEach-Object { $_.Line.Trim() } | Select-Object -Unique
    foreach ($l in ($lines | Select-Object -First 150)) {
        if ($l -match "FALHA|Exception|error|Error") { Write-Host "   $l" -ForegroundColor Red } else { Write-Host "   $l" }
    }
    $failed = ($lines | Where-Object { $_ -match "FALHA|Exception" }).Count -gt 0
    $finished = ($lines | Where-Object { $_ -match "\[SmokeTest\] FIM" }).Count -gt 0
    if ($finished -and -not $failed) { Write-Host "OK" -ForegroundColor Green; return 0 }
    Write-Host "FALHOU. Veja Logs\smoke.log" -ForegroundColor Red
    return 1
}

function Invoke-PerfTest {
    $exe = Join-Path $project "Build_Windows\ColetorDeCristais.exe"
    if (-not (Test-Path $exe)) { Write-Host "Build não encontrado. Rode antes: .\tools\unity.ps1 windows" -ForegroundColor Red; return 4 }
    $log = Join-Path $project "Logs\perf.log"
    Write-Host "==> Teste de desempenho em 1920x1080, janela normal (log: Logs\perf.log). Leva cerca de 1 minuto." -ForegroundColor Cyan
    # Sem -batchmode: a placa de vídeo desenha de verdade numa janela.
    $proc = Start-Process -FilePath $exe -ArgumentList "-perftest -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -logFile `"$log`"" -PassThru
    if (-not $proc.WaitForExit(240000)) { $proc.Kill(); Write-Host "Tempo esgotado (4 min)." -ForegroundColor Red; return 5 }
    $lines = Select-String -Path $log -Pattern "\[PerfTest\]", "Exception" | ForEach-Object { $_.Line.Trim() } | Select-Object -Unique
    foreach ($l in $lines) { Write-Host "   $l" }
    if (($lines | Where-Object { $_ -match "\[PerfTest\] FIM" }).Count -gt 0) { Write-Host "OK" -ForegroundColor Green; return 0 }
    Write-Host "FALHOU. Veja Logs\perf.log" -ForegroundColor Red
    return 1
}

function Invoke-BalanceTest {
    $exe = Join-Path $project "Build_Windows\ColetorDeCristais.exe"
    if (-not (Test-Path $exe)) { Write-Host "Build não encontrado. Rode antes: .\tools\unity.ps1 windows" -ForegroundColor Red; return 4 }
    $log = Join-Path $project "Logs\balance.log"
    Write-Host "==> Teste de balanceamento da arena: um robô joga 3 partidas aceleradas (log: Logs\balance.log). Leva alguns minutos." -ForegroundColor Cyan
    $proc = Start-Process -FilePath $exe -ArgumentList "-batchmode -nographics -balancetest -logFile `"$log`"" -PassThru -WindowStyle Hidden
    if (-not $proc.WaitForExit(900000)) { $proc.Kill(); Write-Host "Tempo esgotado (15 min)." -ForegroundColor Red; return 5 }
    $lines = Select-String -Path $log -Pattern "\[Balance\]", "Exception" | ForEach-Object { $_.Line.Trim() } | Select-Object -Unique
    foreach ($l in $lines) { if ($l -match "Exception") { Write-Host "   $l" -ForegroundColor Red } else { Write-Host "   $l" } }
    if (($lines | Where-Object { $_ -match "\[Balance\] FIM" }).Count -gt 0) { Write-Host "OK" -ForegroundColor Green; return 0 }
    Write-Host "FALHOU. Veja Logs\balance.log" -ForegroundColor Red
    return 1
}

$code = 0
switch ($Action) {
    "compile" { $code = Invoke-Unity "" "batch_compile.log" }
    "build"   { $code = Invoke-Unity "BatchTools.BuildProject" "batch_build.log" }
    "windows" { $code = Invoke-Unity "BatchTools.BuildWindows" "batch_windows.log" }
    "smoke"   { $code = Invoke-SmokeTest }
    "perf"    { $code = Invoke-PerfTest }
    "balance" { $code = Invoke-BalanceTest }
    "all" {
        $code = Invoke-Unity "BatchTools.BuildProject" "batch_build.log"
        if ($code -eq 0) { $code = Invoke-Unity "BatchTools.BuildWindows" "batch_windows.log" }
        if ($code -eq 0) { $code = Invoke-SmokeTest }
    }
}
exit $code
