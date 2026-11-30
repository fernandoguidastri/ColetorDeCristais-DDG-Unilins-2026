# Monta a pasta da entrega final no formato do enunciado (docs/ENUNCIADO_ENTREGA_FINAL.md).
#
# Uso (no PowerShell, na pasta do projeto, com o Unity FECHADO):
#   powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\entrega.ps1
#   powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\entrega.ps1 -Destino "D:\Entregas"
#
# O que ele faz sozinho:
#   02_Projeto_Unity\Projeto_Unity.zip   ← Assets, Packages e ProjectSettings (sem Library, Temp, Logs...)
#   03_Jogo_PC\Build_Windows.zip         ← a pasta Build_Windows inteira (gere antes: .\tools\unity.ps1 windows)
#   05_Midias\Capturas\                  ← as capturas tiradas com F12 (pasta Capturas do projeto e do build)
#   04_Itch.io\Link_Itch.io.txt          ← arquivo para você colar o link da página
# O que fica com você: os PDFs (DGD e Post Mortem), o vídeo, o link do itch.io e os slides.
# No fim, ele lista o que ainda falta e compacta tudo num ZIP final, se estiver completo.

param(
    [string]$Destino = [Environment]::GetFolderPath("Desktop")
)

$ErrorActionPreference = "Stop"
$project = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$nome = "ENTREGA_FINAL_FERNANDO_GUIDASTRI_OLIVEIRA"
$raiz = Join-Path $Destino $nome

$pastas = @("01_Documentacao", "02_Projeto_Unity", "03_Jogo_PC", "04_Itch.io", "05_Midias", "05_Midias\Capturas", "06_ Apresentação em Slides")
foreach ($p in $pastas) { New-Item -ItemType Directory -Force (Join-Path $raiz $p) | Out-Null }
Write-Host "Pasta da entrega: $raiz" -ForegroundColor Cyan

# O Unity aberto pode estar gravando arquivos no meio da compactação.
$aberto = Get-CimInstance Win32_Process -Filter "Name='Unity.exe'" -ErrorAction SilentlyContinue |
    Where-Object { $_.CommandLine -and $_.CommandLine.ToLower().Contains($project.ToLower()) }
if ($aberto) { Write-Host "Feche o Unity antes de rodar (ele pode estar gravando arquivos do projeto)." -ForegroundColor Yellow; exit 3 }

# 02 — Projeto Unity (só o que o enunciado pede; a Library o Unity recria ao abrir).
$zipProjeto = Join-Path $raiz "02_Projeto_Unity\Projeto_Unity.zip"
Write-Host "==> Compactando o projeto (Assets, Packages, ProjectSettings)..." -ForegroundColor Cyan
if (Test-Path $zipProjeto) { Remove-Item $zipProjeto }
Compress-Archive -Path (Join-Path $project "Assets"), (Join-Path $project "Packages"), (Join-Path $project "ProjectSettings") -DestinationPath $zipProjeto
Write-Host ("    OK: Projeto_Unity.zip ({0:N1} MB)" -f ((Get-Item $zipProjeto).Length / 1MB)) -ForegroundColor Green

# 03 — Build para Windows (a pasta inteira, não só o .exe).
$build = Join-Path $project "Build_Windows"
$zipBuild = Join-Path $raiz "03_Jogo_PC\Build_Windows.zip"
if (Test-Path (Join-Path $build "ColetorDeCristais.exe")) {
    Write-Host "==> Compactando o build (pasta Build_Windows inteira)..." -ForegroundColor Cyan
    if (Test-Path $zipBuild) { Remove-Item $zipBuild }
    Compress-Archive -Path $build -DestinationPath $zipBuild
    Write-Host ("    OK: Build_Windows.zip ({0:N1} MB)" -f ((Get-Item $zipBuild).Length / 1MB)) -ForegroundColor Green
} else {
    Write-Host "    Build não encontrado. Rode antes: .\tools\unity.ps1 windows" -ForegroundColor Red
}

# 05 — Capturas de tela (F12 no editor salva em Capturas\ do projeto; no build, ao lado do .exe).
$destCapturas = Join-Path $raiz "05_Midias\Capturas"
foreach ($origem in @((Join-Path $project "Capturas"), (Join-Path $build "Capturas"))) {
    if (Test-Path $origem) { Copy-Item (Join-Path $origem "*.png") $destCapturas -Force -ErrorAction SilentlyContinue }
}

# 04 — Link do itch.io
$link = Join-Path $raiz "04_Itch.io\Link_Itch.io.txt"
if (-not (Test-Path $link)) { Set-Content -Path $link -Encoding utf8 -Value "Cole aqui o link da página do jogo no itch.io (ex.: https://seu-usuario.itch.io/coletor-de-cristais)" }

# O que ainda falta
Write-Host ""
Write-Host "==> Conferência" -ForegroundColor Cyan
$faltando = @()
function Confere([string]$caminho, [string]$descricao) {
    if (Test-Path $caminho) { Write-Host "    [ok] $descricao" -ForegroundColor Green }
    else { Write-Host "    [  ] $descricao" -ForegroundColor Yellow; $script:faltando += $descricao }
}
Confere (Join-Path $raiz "01_Documentacao\DGD_Atualizado.pdf") "01_Documentacao\DGD_Atualizado.pdf"
Confere (Join-Path $raiz "01_Documentacao\Post_Mortem.pdf") "01_Documentacao\Post_Mortem.pdf"
Confere $zipProjeto "02_Projeto_Unity\Projeto_Unity.zip"
Confere $zipBuild "03_Jogo_PC\Build_Windows.zip"
$linkOk = (Test-Path $link) -and ((Get-Content $link -Raw) -match "https?://") -and -not ((Get-Content $link -Raw) -match "seu-usuario")
if ($linkOk) { Write-Host "    [ok] 04_Itch.io\Link_Itch.io.txt com o link" -ForegroundColor Green }
else { Write-Host "    [  ] 04_Itch.io\Link_Itch.io.txt (cole o link da página)" -ForegroundColor Yellow; $faltando += "link do itch.io" }
Confere (Join-Path $raiz "05_Midias\Video_Gameplay.mp4") "05_Midias\Video_Gameplay.mp4"
$capturas = @(Get-ChildItem $destCapturas -Filter *.png -ErrorAction SilentlyContinue).Count
if ($capturas -ge 3) { Write-Host "    [ok] 05_Midias\Capturas ($capturas imagens)" -ForegroundColor Green }
else { Write-Host "    [  ] 05_Midias\Capturas (pelo menos 3 imagens; tem $capturas)" -ForegroundColor Yellow; $faltando += "capturas de tela" }
$slides = @(Get-ChildItem (Join-Path $raiz "06_ Apresentação em Slides") -Include *.pdf, *.pptx -Recurse -ErrorAction SilentlyContinue).Count
if ($slides -ge 1) { Write-Host "    [ok] 06_ Apresentação em Slides" -ForegroundColor Green }
else { Write-Host "    [  ] 06_ Apresentação em Slides (PDF ou PPTX)" -ForegroundColor Yellow; $faltando += "slides" }

Write-Host ""
if ($faltando.Count -eq 0) {
    $zipFinal = Join-Path $Destino ($nome + ".zip")
    if (Test-Path $zipFinal) { Remove-Item $zipFinal }
    Compress-Archive -Path $raiz -DestinationPath $zipFinal
    Write-Host ("Tudo pronto! ZIP final: {0} ({1:N1} MB). Envie pelo Classroom." -f $zipFinal, ((Get-Item $zipFinal).Length / 1MB)) -ForegroundColor Green
} else {
    Write-Host ("Faltam {0} item(ns). Coloque-os na pasta e rode o script de novo: ele recompacta e gera o ZIP final." -f $faltando.Count) -ForegroundColor Yellow
}
