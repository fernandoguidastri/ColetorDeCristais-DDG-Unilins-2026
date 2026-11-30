# CLAUDE.md — Coletor de Cristais

Instruções para o Claude Code neste projeto. Leia este arquivo inteiro antes de qualquer tarefa.

## Sobre o projeto

- Jogo 3D **individual** da disciplina de Desenvolvimento de Games. Dois modos (desde 29/11):
  - **Sobrevivência** (principal, botão JOGAR): "survivors-like" numa arena; armas automáticas, horda crescente, cristais de experiência, escolha de melhorias ao subir de nível; após 10 min o portal abre e o jogador escapa por ele.
  - **Exploração** (as 3 fases de furtividade): coletar cristais, evitar vigias, caçadores e armadilhas e escapar pelo portal.
- **Unity 6 (6000.6.11f1)**, template **Universal 3D** (URP), alvo **PC Windows**.
- **Idioma:** responda sempre em **português do Brasil**. Comentários e textos do jogo em português; nomes de classes, métodos e variáveis em inglês (padrão atual do código).
- **Objetivo atual:** reformular o jogo para a **entrega final do semestre**, deixando-o bem mais completo.
  - Plano e roteiro: `docs/PLANO_REFORMULACAO.md` (leia antes de começar qualquer item).
  - Enunciado da entrega final: `docs/ENUNCIADO_ENTREGA_FINAL.md`.
  - Histórico e registros: `docs/DIARIO_DE_DESENVOLVIMENTO.md`, `docs/FUNCIONALIDADES.md`, `docs/ASSETS_E_LICENCAS.md`.
- O aluno vai **apresentar e defender** o projeto e escrever o Post Mortem. Ele precisa entender o que foi feito: explique as decisões em linguagem simples.

## Como o projeto funciona

**Tudo é gerado por código.** O construtor `ProjectBuilder` (menu **Coletor de Cristais → Construir Projeto Completo**) é uma `partial class` em `Assets/_Project/Scripts/Editor/`:

- `ProjectBuilder.cs`: texturas (ruído Perlin), materiais URP, animações e Animator Controllers, áudio (sintetizado por `AudioSynth.cs`) e prefabs.
- `ProjectBuilder.Levels.cs`: uma cena por arquivo `Levels/LevelNN.txt` (lido por `LevelParser.cs`). Piso e paredes viram malhas em `Meshes/`.
- `ProjectBuilder.Screens.cs`: menu (seleção de fases, opções), HUD e pausa, Vitória e Game Over.
- `ProjectBuilder.Visuals.cs`: paletas por fase (`paleta:` no `.txt`: azul, ambar, roxo), perfis de pós-processamento (`PostFX/`), neblina e luz, malhas procedurais (cristal, rochas, aglomerados, anel do portal), partículas de ambiente e decoração automática das paredes. **Ajustes visuais:** confira nas fotos do `smoke` (paredes e chão precisam se distinguir; nada emissivo pode estourar para branco).
- `ProjectBuilder.Gameplay.cs`: materiais transparentes (`MakeTransparentMat`), anel do pulso, rastro do dash, cone e ícone dos inimigos (`AddEnemyVision`, `AddEnemyIcon`), portas e alavancas (`MakeDoor`, `MakeLever`, cores de ligação).
- `ProjectBuilder.Survival.cs`: Modo Sobrevivência. Prefabs da horda (`Swarm_*`), cristais de experiência (`Gem_*`), estilhaço, órbita, raio e anel da onda; `SetupSurvival` (Horde com mapa de células, armas do jogador, seta do portal, `SurvivalDirector`), tela de nível (`MakeLevelUpPanel`) e HUD da arena (`MakeSurvivalHud`). As arenas vêm de `Levels/Arena*.txt` (`modo = sobrevivencia`) e passam pelo mesmo `BuildLevelScene`. **Cores da arena:** dourado = ataques do jogador, ciano = experiência, vermelho = inimigos.
- `ProjectBuilder.ArenaVisuals.cs`: visual "caverna de cristal viva" (só na arena; paleta `cristal`). As paredes internas (`InteriorWalls`) saem da malha e viram formações de cristal com caixa de colisão invisível, luz própria (pai `Cluster_*`, desligada na qualidade Baixa) e poça de luz; chão com veios, pedrinhas e lascas; esporos (`Spores`). Cores da decoração: violeta, azul e verde puros (nunca ciano, dourado, vermelho ou rosa). Cristais emissivos: cor pura, emissão ≤ 0,7 e pouco lisos, senão viram branco ou pastel.
- `ProjectBuilder.UIStyle.cs`: estilo da interface. Sprites arredondados gerados por código (`uiRound`, `uiBorder`, `uiRadial`, `uiFade`, usados em 9-slice), cores (`UIPanel`, `UIButtonBg`, `UIAccent`...) e ajudantes `MakeCard`, `Heading`, `HudText`, `SetButtonColors`, `SymbolLabel`. `MakeButton` já cria fundo arredondado, borda, rótulo em Rajdhani e `UIButtonFx` (animação ao passar o mouse, tempo unscaled). **Fontes:** `fontDisplay`/`fontDisplaySemi` (Rajdhani) em títulos, botões e HUD; a DejaVu (`GetFont`) em textos longos e em **qualquer texto com símbolos** (★ ☆ ◆ ◇ ✔ ✘ → ◀ ▶), que a Rajdhani não tem.
- Sons: cada valor do `enum Sfx` vira `Audio/Sfx_<Nome>.wav`; som novo = valor no enum + função no `AudioSynth.RenderAll` (o construtor acusa erro se faltar).

Ao rodar, ele **apaga e recria** os assets gerados. Arquivos novos do construtor também nascem como `partial class`.

| Tipo | Pastas | Regra |
|---|---|---|
| Fonte de verdade | `Assets/_Project/Scripts/**`, `Assets/_Project/Levels/**` (fases em texto; formato em `Levels/LEIA-ME.md`) | Editar aqui |
| Fontes e licenças | `Assets/_Project/Fonts/**` (arquivos oficiais da DejaVu 2.37 e da Rajdhani + `LICENSE_DejaVu.txt` e `LICENSE_Rajdhani_OFL.txt`) | Não alterar |
| Gerado pelo construtor | `Textures`, `Materials`, `Animations`, `Audio`, `Prefabs`, `Scenes`, `Meshes`, `PostFX` (em `Assets/_Project`) | **Nunca editar à mão** (nem os YAML `.unity`, `.prefab`, `.mat`, `.controller`, `.anim`, `.asset`). Toda mudança vai para o construtor |
| Template / Unity | `Assets/Settings` (URP), `InputSystem_Actions`, `Packages`, `ProjectSettings` | Não mexer sem pedir ao aluno |

Scripts de jogo (sem namespace, sem asmdef):

- `Balance`: **todos os números de ajuste** (velocidades, dano, tempos). Os scripts leem as constantes diretamente; não crie campos públicos de ajuste nos componentes.
- `GameEvents`: eventos globais estáticos (cristal coletado, portal liberado, dano, inimigo alertou, fim de fase). Quem se inscreve cancela no `OnDestroy`.
- `GameManager`: cristais (mínimo e total vêm do `LevelInfo` da cena), tempo, pausa (`Paused`), fim de partida (`Ended`), estrelas, reiniciar e sair. `Win()` é ignorado na pausa. `GameSession`: resultado da última partida (atravessa a troca de cena). `SaveSystem`: progresso por fase e opções (PlayerPrefs, prefixo `cdc.v2.`).
- `PlayerController`: movimento com `CharacterController`, corrida com energia (faz barulho), dash (Espaço, `TryDash`), piscar na invulnerabilidade. `CrystalPulse`: pulso (Q, `TryPulse`) com cargas. `Health`: vida, eventos `Damaged`, `Died`, `SetInvulnerable` (dash).
- `EnemyBase`: base de todos os inimigos (lista estática `All`, estados, visão em cone com raycast, movimento com desvio de paredes, dano ao encostar, recuo, `Stun`, reação ao `GameEvents.Noise`, cor dos olhos/cone e ícone por estado). `EnemyPatrol` é o **vigia** (patrulha → "?" → "!" → procura → retorno). `VisionCone`: cone no chão cortado pelas paredes. `EnemyIcon`: "?"/"!"/estrela num Canvas de mundo. **Inimigo novo herda de `EnemyBase`** e implementa `Think()` e `Damage` (e, se quiser, `OnStateChanged` para ícone/olhos próprios). `EnemyHunter` é o **caçador** ('G'): dorme com círculo de percepção no chão, acorda com o jogador por perto ou barulho, desiste após 4 s.
- `Laser` ('L' 'L'): feixe intermitente com aviso, dano, zumbido com volume calculado pela distância ao jogador (a câmera fica longe). Cristal raro: `CollectibleType.RareCrystal` ('R'), `GameManager.CollectRare`, salvo por `SaveSystem.RecordWin(..., rare)` só na vitória.
- **Modo Sobrevivência** (só na arena; não usa `EnemyBase`):
  - `SurvivalDirector` (no objeto GameManager da arena): tempo até o portal, ritmo da horda (taxa, tipos por tempo, cercos, chefes), experiência e níveis, HUD da arena, seta do portal. `GameManager.survival` aponta para ele; `GameManager.IsSurvival`.
  - `Horde`: gerenciador único da horda (um laço move todos; separação por grade espacial; paredes pelo `walkable[]` gerado do mapa; pool de inimigos e cristais). Dano: `Damage`, `DamageInRadius`, `Kill`. **Laços que podem matar inimigos percorrem `Active` de trás para frente** (a remoção troca o último para o lugar do morto).
  - `HordeEnemy` (sem `Update` próprio; tipos no `enum EnemyKind`), `PlayerWeapons` (armas automáticas e passivas, adicionado ao jogador só na arena), `Upgrades` (`enum UpgradeId`, nomes, textos por nível, sorteio), `LevelUpPanel` (escolha com mouse ou 1, 2, 3).
  - `GameManager.SetChoosing`: a escolha de melhoria para o jogo como a pausa, mas separada dela (`Time.timeScale = Paused || Choosing ? 0 : SpeedFactor`).
  - `BalanceTest`: robô que joga a arena acelerado, ativo só com `-balancetest` (`GameManager.SpeedFactor`, `GameManager.DontSave`, `PlayerController.BotControlled`).
- `SpikeTrap`: ciclo escondido → aviso → ativo. `Door` + `Lever`: alavanca (E) abre a porta ligada. `ExpandingRing`: anel do pulso.
- `Collectible`: cristal e kit de vida. `Portal`: liberado com o mínimo de cristais, ativado com E. `HintZone`: placa de dica.
- `GraphicsQuality`: qualidade Alta/Média/Baixa própria do jogo (`SaveSystem.Quality`), aplicada a cada cena (sombra da lanterna, pós-processamento, luzes e poeira decorativas). Não usa os níveis do `QualitySettings` (no Windows só existe "PC").
- `FpsCounter`: F3 mostra o FPS. `PerfTest`: medição de desempenho, ativa só com `-perftest`.
- `GameInput`: **única porta de entrada** do teclado (funciona com o Input Manager antigo e com o Input System).
- Interface: `HUDController`, `MainMenu`, `LevelSelect`, `OptionsMenu`, `EndScreen`, `CreditsPanel` + `CreditsData` (texto dos créditos), `ScreenFader` (transições com tempo unscaled). `AudioManager` (enum `Sfx`, música, pausa do áudio, volumes do `SaveSystem`), `CameraFollow` (seguir e tremer).
- `ScreenshotCapture`: F12 salva capturas em `Capturas/` (criado sozinho ao carregar a primeira cena, sobrevive às trocas de cena).
- `SmokeTest`: teste automático, ativo só com o parâmetro `-smoketest`. **Ao criar uma tela ou um sistema novo, inclua um passo no teste.**

## Regras de trabalho

1. **Siga o plano.** Trabalhe por fases e por itens de `docs/PLANO_REFORMULACAO.md`, um item por vez, na ordem de prioridade. Marque `[x]` ao concluir. Se precisar mudar o plano, registre o motivo no diário.
2. **O jogo fica sempre jogável.** Ao fim de cada item, o projeto compila, o construtor roda sem erros e dá para jogar do menu até o fim de uma fase. Não deixe nada pela metade entre sessões.
3. **Mudanças por código, não por cena** (ver tabela acima).
4. **Pergunte antes de:** instalar pacotes (peça ao aluno para instalar pelo Package Manager e explique o porquê), mudar Player Settings ou Active Input Handling, apagar arquivos fora das pastas geradas, trocar a direção de arte, cortar ou adiar itens [E] (Essencial).
5. **Recursos de terceiros:** prefira gerar por código (é o que mantém as licenças simples). Recurso externo só com licença que permita uso e redistribuição em jogo publicado (CC0 é o ideal). Cada recurso externo precisa de registro **no mesmo commit** em `CreditsData.cs` (formato: Nome do recurso – Autor – Fonte – Licença), em `docs/ASSETS_E_LICENCAS.md` e com o arquivo de licença guardado ao lado do recurso. Nada de personagens, marcas ou músicas protegidos.
6. **Registre tudo.** A cada item concluído, acrescente uma entrada em `docs/DIARIO_DE_DESENVOLVIMENTO.md` (data, o que mudou, por quê, problemas, solução) e atualize `docs/FUNCIONALIDADES.md` (implementada / modificada / retirada). Esses registros viram o DGD e o Post Mortem.
7. **Git:** commits pequenos, mensagens em português (ex.: `Fase 2: dash com custo de energia`). Nunca versionar `Library`, `Temp`, `Logs`, `obj`, `UserSettings` nem pastas de build (o `.gitignore` já cobre). Antes de uma mudança grande, confirme que está tudo commitado.
8. **Ao terminar um item, diga ao aluno:** o que mudou (2–4 linhas), **como testar no Unity** (passo a passo curto) e o que observar. Se algo depende de ação dele no editor, peça de forma explícita.
9. **Ao mover ou renomear scripts**, mova o `.meta` junto (`git mv Arquivo.cs ...` e `git mv Arquivo.cs.meta ...`). O nome do arquivo tem que ser igual ao nome da classe `MonoBehaviour`.

## Compilar, construir e ver erros

**Unity aberto (modo normal):** o Unity recompila quando a janela dele ganha foco. Peça ao aluno para voltar ao Unity, esperar a compilação e rodar o menu do construtor. Para ver erros sem depender de cópia, leia o log do editor:
`%LOCALAPPDATA%\Unity\Editor\Editor.log` (no PowerShell: `$env:LOCALAPPDATA\Unity\Editor\Editor.log`). Procure `error CS`, `Exception` e `Compilation failed`, de baixo para cima.

**Unity fechado (modo batch):** com o Unity fechado neste projeto (ele trava a pasta), dá para compilar e construir pela linha de comando. **O Unity Hub precisa estar aberto e logado**; sem ele, o batch falha com "No valid Unity Editor license found" (código 198). Confirme o caminho do executável (padrão do Unity Hub abaixo; se não existir, pergunte ao aluno):

```
"C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "<pasta do projeto>" -logFile "<pasta do projeto>\Logs\batch.log"
```

- **Atalho pronto:** `.\tools\unity.ps1 compile|build|windows|smoke|perf|balance|all` (`perf` abre o jogo numa janela 1920x1080 e mede o FPS de cada fase em cada qualidade, e a arena com o máximo de inimigos; `balance` roda 3 partidas da arena com o robô, sem janela) (lê a versão de `ProjectVersion.txt`, recusa rodar com o Unity aberto e mostra só as linhas importantes do log). Chame com `powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\unity.ps1 <ação>`.
- **Verificação padrão ao fim de cada item:** `all` (construtor + build + teste automático). O `smoke` roda o `.exe` sem janela, percorre todas as fases e salva fotos das telas em `Logs/smoke_*.png`. **Olhe as fotos** (ferramenta Read) para conferir mudanças visuais.
- Só compilar: o comando acima.
- Construir o projeto: acrescente `-executeMethod BatchTools.BuildProject`. Gerar o build para Windows: `-executeMethod BatchTools.BuildWindows`. A classe `BatchTools` é criada na Fase 0 do plano. Ela chama o construtor sem janelas de diálogo e termina com `EditorApplication.Exit(0)` em caso de sucesso, ou `Exit(1)` em caso de erro.
- Sempre leia o log depois e procure `error CS`, `Exception` e `Compilation failed`.

## Armadilhas conhecidas (Unity 6000.6 e este projeto)

- **APIs que mudaram na 6000.6** (conferido no código-fonte do Unity 6000.6.5f1):
  - `GetInstanceID()` é **erro de compilação**: use `GetEntityId()`. Evite APIs baseadas em instance ID.
  - `FindObjectOfType` e `FindFirstObjectByType` estão obsoletos: use `FindAnyObjectByType<T>()`.
  - `FindObjectsByType` com `FindObjectsSortMode` está obsoleto: use `FindObjectsByType<T>()` ou `FindObjectsByType<T>(FindObjectsInactive)`.
  - `Rigidbody.velocity` → `linearVelocity`; `PhysicMaterial` → `PhysicsMaterial`.
- **Entrada:** sempre via `GameInput`. Nunca use `UnityEngine.Input` direto em outros scripts (quebra quando o projeto usa só o Input System). O EventSystem é criado pelo construtor conforme o backend ativo. Não chame `AssignDefaultActions()` no editor: grava na cena referências a objetos temporários. Para gamepad, `GameInput` precisa priorizar o Input System quando `ENABLE_INPUT_SYSTEM` estiver definido.
- **UI:** `UnityEngine.UI.Text` (legado) com a fonte DejaVu Sans; toda a UI é criada pelo construtor (helpers como `MakeText` e `MakeButton`). Referência de layout: `CanvasScaler` 1920x1080.
- **URP:**
  - Shader `Universal Render Pipeline/Lit`, com cor em `_BaseColor`, textura em `_BaseMap` e emissão com a keyword `_EMISSION` + `_EmissionColor`.
  - O pós-processamento só aparece com `renderPostProcessing = true` na câmera (`GetUniversalAdditionalCameraData()`) e um `Volume` com `VolumeProfile`.
  - Material transparente criado por código: `_Surface = 1`, `_Blend = 0`, `_SrcBlend = 5`, `_DstBlend = 10`, `_ZWrite = 0`, keyword `_SURFACE_TYPE_TRANSPARENT` e `renderQueue = 3000`. Confira no Inspector.
- **Partículas:** chame `Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear)` antes de mudar `main.duration`.
- **Áudio:** não crie `AudioMixer` por código (não há API pública para os grupos). Os volumes das Opções ficam no `SaveSystem` (PlayerPrefs) e o `AudioManager` os aplica. A fonte de som da UI usa `ignoreListenerPause`; a pausa usa `AudioListener.pause`.
- **Pausa:** `Time.timeScale = 0`. Tudo que anda durante a pausa (menus, fades) usa tempo unscaled. Dano, interação e vitória ficam bloqueados na pausa.
- **NavMesh (pacote AI Navigation):** `NavMeshSurface.BuildNavMesh()` chamado pelo construtor não salva os dados sozinho. Gere o NavMesh em tempo de execução no início da fase ou salve `navMeshData` como asset.
- **Modo batch:** pule `EditorUtility.DisplayDialog` e `SaveCurrentModifiedScenesIfUserWantsTo` quando `Application.isBatchMode` for verdadeiro.
- **Correções que não podem voltar** (teste depois de mexer nos sistemas envolvidos):
  - E perto do portal com o jogo pausado não dá vitória.
  - O dano é ignorado na pausa.
  - Inimigos não atravessam paredes.
  - Os inimigos só enxergam o jogador 2,5 s após o início.
  - O inimigo recua 1,3 s depois de acertar.
  - Sair para o menu pela pausa mantém a partida congelada durante o fade.
  - Depois do fim da fase (`GameManager.Ended`), nada fere o jogador e os inimigos param.
  - Dash e pulso não funcionam com o jogo pausado (`Time.timeScale` 0).
  - Portas fechadas bloqueiam o jogador, os inimigos e a visão deles.
  - Arena: com a escolha de melhoria aberta, o jogo fica parado (também depois de abrir e fechar a pausa), e nem o portal nem `Win()` funcionam.
  - Arena: depois do fim da partida, a horda e as armas param.

## Créditos e licenças

- Hoje todo o conteúdo é de autoria própria, gerado por código. Recursos de terceiros: Unity e pacotes (Unity Companion License); fonte DejaVu Sans 2.37 (Bitstream Vera e Arev Fonts License, texto em `Assets/_Project/Fonts/LICENSE_DejaVu.txt`); fonte Rajdhani (Indian Type Foundry, SIL Open Font License 1.1, texto em `Assets/_Project/Fonts/LICENSE_Rajdhani_OFL.txt`, desde 30/11). O auxílio de IA aparece nos créditos como "Claude (Anthropic)".
- A tela de créditos vem de `CreditsData.cs`. A constante `Autor` guarda o nome do aluno. Mantenha as categorias e o formato Nome – Autor – Fonte – Licença.
- `LICENSE_DejaVu.txt` e `LICENSE_Rajdhani_OFL.txt` precisam ir junto no build para Windows (ao lado do `.exe`); o `BatchTools` copia as duas e o `docs/LEIA-ME_BUILD.txt` (como `LEIA-ME.txt`).
- Se surgir recurso novo de terceiros, avise o aluno: o PDF de licenças entregue antes precisará ser atualizado.

## Entrega final (resumo; detalhes no enunciado)

Itens: DGD atualizado (PDF), Post Mortem (PDF), projeto Unity em ZIP (Assets, Packages e ProjectSettings, sem Library), build para Windows (pasta inteira em ZIP, testada), página no itch.io, vídeo de gameplay (1 a 3 min), ao menos 3 capturas de tela e os slides da apresentação. Tudo organizado em `ENTREGA_FINAL_NOME_DO_ALUNO/` (estrutura no enunciado).

O que fazer aqui ao longo do caminho:

- Manter o diário e a tabela de funcionalidades.
- Gerar o build pelo menu ou em modo batch.
- Criar (Fase 3 do plano) e manter a tecla F12 de captura de tela.
- No fim, rascunhar em `docs/` o texto da página do itch.io e o roteiro do vídeo.

O DGD, o Post Mortem e os slides finais serão escritos a partir desses registros e precisam descrever o jogo como ele realmente ficou.
