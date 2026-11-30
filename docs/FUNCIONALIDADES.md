# Funcionalidades — implementadas, modificadas e retiradas

Base para a seção "Funcionalidades implementadas, modificadas ou retiradas em relação à proposta inicial" do DGD e para o Post Mortem.

## Proposta inicial *(preencher pelo aluno)*

Resumo do que foi proposto no início do semestre (DGD original): conceito, mecânicas, fases e elementos planejados.

- 

## Estado antes da reformulação (versão de 24/11/2026)

| Funcionalidade | Situação | Quando | Observação |
|---|---|---|---|
| Movimento com corrida e barra de energia | Implementada | 08/10 | `PlayerController` |
| Vida, dano com invulnerabilidade temporária e kits de vida | Implementada | 08/10 | `Health`, `Collectible` |
| 10 cristais e portal liberado com todos os cristais (ativado com E) | Implementada | 08/10 | `Portal`, `GameManager` |
| 3 inimigos de patrulha e perseguição | Implementada | 08/10 | `EnemyPatrol` |
| Armadilhas de espinhos temporizadas | Implementada | 08/10 | `SpikeTrap` |
| Menu, HUD, pausa, telas de vitória e game over | Implementada | 08/10 | Cenas separadas Victory e GameOver |
| Melhor tempo salvo, exibido no menu, e "Novo recorde!" | Implementada | 17/11 | `GameSession` |
| Áudio sintetizado (9 efeitos e 2 trilhas) | Implementada | 17/11 | `AudioSynth`, `AudioManager` |
| Transições com fade | Implementada | 17/11 | `ScreenFader` |
| Tela de créditos por categoria | Implementada | 17/11 | `CreditsData`, `CreditsPanel` |
| Partículas (coleta, cura, dano) | Implementada | 17/11 | |
| Objetivo dinâmico no HUD e vida piscando | Implementada | 17/11 | |
| Inimigos desviam de obstáculos, carência inicial e recuo após acertar | Modificada | 17/11 | Correção de bugs |
| Fonte embutida do Unity | Retirada | 17/11 | Substituída por DejaVu Sans (licença verificada) |
| Arquivos de exemplo do template (Readme, TutorialInfo) | Retirada | 24/11 | Não eram usados |

## Reformulação para a entrega final

Preenchida pelo Claude Code à medida que os itens do plano são concluídos ou cortados.

| Funcionalidade | Situação | Quando | Observação (motivo, feedback relacionado) |
|---|---|---|---|
| Nome do autor na tela de créditos | Implementada | 26/11 | `CreditsData.Autor` |
| Build para Windows por menu e por linha de comando (`BatchTools`, `tools/unity.ps1`) | Implementada | 26/11 | Ferramenta de desenvolvimento; copia a licença da fonte para o build |
| Divisão do construtor em arquivos parciais | Modificada | 26/11 | Prazo de 4 dias: só os arquivos novos do construtor ficam separados (`partial class`); o código antigo não foi dividido |
| Backup do projeto no GitHub (repositório privado) | Implementada | 26/11 | Resposta ao risco "perder o projeto de novo" |
| Fases definidas em arquivos de texto, geradas pelo construtor | Implementada | 26/11 | `LevelParser`, `ProjectBuilder.Levels.cs`; formato em `Levels/LEIA-ME.md` |
| Arena única (cena Game) | Retirada | 26/11 | Substituída pelas cenas `Level01`, `Level02`... geradas a partir dos `.txt` |
| Portal liberado com todos os cristais | Modificada | 26/11 | Agora abre com o **mínimo** da fase; cristais extras valem estrela |
| 3 estrelas por fase (concluir, todos os cristais, tempo-meta) | Implementada | 26/11 | Mostradas na vitória (animadas) e na seleção de fases |
| Melhor tempo único | Modificada | 26/11 | Agora há melhor tempo **por fase**, salvo pelo `SaveSystem` |
| Progresso salvo e desbloqueio de fases | Implementada | 26/11 | `SaveSystem` (PlayerPrefs, prefixo `cdc.v2.`) |
| Seleção de fases no menu | Implementada | 26/11 | Cartões com estrelas, melhor tempo e bloqueio |
| Tela de Vitória com "Próxima fase" e critérios das estrelas | Modificada | 26/11 | Continua como cena separada (sobreposição foi para o bloco extra) |
| Opções (volumes, tela cheia, resolução, qualidade, apagar progresso) | Implementada | 26/11 | `OptionsMenu`; no menu e na pausa |
| Pausa com Reiniciar fase e Opções | Modificada | 26/11 | |
| Placas de dica do tutorial | Implementada | 26/11 | `HintZone`; o texto vem da seção `[dicas]` da fase |
| Espinhos de 1 célula com efeito "onda" | Modificada | 26/11 | Antes ocupavam 4 m x 4 m e eram posicionados à mão |
| Valores de jogo centralizados (`Balance`) e eventos globais (`GameEvents`) | Implementada | 26/11 | Arquitetura; facilita o balanceamento |
| Versão do jogo no menu | Implementada | 26/11 | `Application.version` |
| Teste automático no build | Implementada | 26/11 | Ferramenta de desenvolvimento (`SmokeTest`, `tools/unity.ps1 smoke`) |
| Nenhum dano depois de entrar no portal (inimigos param) | Modificada | 27/11 | Correção de bug relatado pelo aluno |
| Atmosfera de caverna: paletas por fase, neblina, luz escura | Implementada | 27/11 | Feedback "jogo cru"; `ProjectBuilder.Visuals.cs` |
| Pós-processamento (bloom, vinheta, ACES, cor) | Implementada | 27/11 | Um perfil por paleta |
| Lanterna no capacete do jogador | Implementada | 27/11 | Única luz com sombra |
| Câmera mais alta (~58°) | Modificada | 27/11 | Substitui as paredes semitransparentes do plano |
| Cristal facetado, rochas, aglomerados e portal em anel (malhas procedurais) | Implementada | 27/11 | Antes eram cubos e cilindros |
| Visual novo do jogador (explorador) e do guardião | Modificada | 27/11 | |
| Decoração automática das fases (rochas e cristais nas paredes) | Implementada | 27/11 | Gerada a partir do mapa |
| Partículas de ambiente (poeira) e faíscas do portal | Implementada | 27/11 | |
| Texturas de tijolo e piso xadrez | Retirada | 27/11 | Substituídas por rocha e piso de pedra |
| Captura de tela com F12 | Implementada | 27/11 | `ScreenshotCapture`; para o DGD, os slides e o itch.io |
| Estalactites | Retirada | 27/11 | A câmera de cima não as mostraria |
| Dash (Espaço) com custo de energia, recarga e invulnerabilidade | Implementada | 27/11 | Fase 2 do plano |
| Pulso de cristal (Q) com cargas, atordoamento e HUD | Implementada | 27/11 | Resposta ativa às ameaças |
| Inimigo de patrulha | Modificada | 27/11 | Virou o **vigia**: cone de visão desenhado no chão, estados com "?"/"!", procura e retorno, olhos coloridos por estado; base `EnemyBase` |
| Detecção por raio fixo (6 m em volta) | Retirada | 27/11 | Substituída pelo cone de visão bloqueado por paredes |
| Barulho (correr e dash atraem os vigias) | Implementada | 27/11 | O Caçador (que também ouve) ainda vai entrar |
| Portas e alavancas (cores de ligação) | Implementada | 27/11 | `D` e `K` no mapa |
| Aviso "VOCÊ FOI VISTO" no HUD | Implementada | 27/11 | Indicador de perigo do plano |
| Contador de FPS (F3) e teste de desempenho (`unity.ps1 perf`) | Implementada | 27/11 | Validar desempenho em outros PCs |
| Qualidade gráfica (Opções) | Modificada | 27/11 | Agora Alta/Média/Baixa próprias do jogo; antes dependia dos níveis do Unity e não funcionava no build |
| NavMesh | Retirada (por ora) | 27/11 | Decisão do aluno: só se sobrar tempo; o desvio de paredes atual atende às fases |
| Lasers intermitentes (aviso antes de ligar; o dash atravessa) | Implementada | 27/11 | Item 1 do bloco extra |
| Cristal raro (1 por fase, salvo ao vencer, na seleção de fases e no menu) | Implementada | 27/11 | Item 2 do bloco extra; pilar "vontade de repetir" |
| Caçador (dorme, círculo de percepção, acorda com barulho, desiste após 4 s) | Implementada | 27/11 | Item 3 do bloco extra |
| Fase 1 "Galeria de Entrada" com tutorial embutido (6 placas) | Implementada | 27/11 | Substitui a arena antiga convertida |
| Fase 2 "Minas Abandonadas" (caçadores e lasers) | Implementada | 27/11 | Substitui o mapa provisório de teste |
| Fase 3 "Coração de Cristal" (tudo junto, portal na câmara central) | Implementada | 27/11 | Sem sentinelas e sem fuga final por enquanto (bloco extra) |
| Arena aberta da versão anterior | Retirada | 27/11 | Virou a fase 1 com salas, corredores e tutorial |
| Verificação automática dos mapas (rotas dos vigias e fase concluível andando) | Implementada | 27/11 | Ferramenta de desenvolvimento no construtor |

## Mudança de direção: Modo Sobrevivência (29/11)

Decisão do aluno em 29/11 (véspera da entrega): ao jogar, ele percebeu que movimento, dash, pulso, inimigos e cristais já formavam a base de um jogo de sobrevivência contra hordas (gênero "survivors-like"). O modo novo virou o **modo principal** ("JOGAR"); as 3 fases de furtividade continuam como **Modo Exploração**. Detalhes e motivos no diário (29/11).

| Funcionalidade | Situação | Quando | Observação (motivo, feedback relacionado) |
|---|---|---|---|
| Modo Sobrevivência: arena "Caverna da Horda" (80 x 68 m), sobreviver 10 min até o portal abrir e escapar por ele | Implementada | 29/11 | Novo modo principal; arena em `Levels/Arena01.txt` (`modo = sobrevivencia`) |
| Horda: inimigos nascem fora da tela, cada vez mais rápido, mais fortes (+15% de vida por minuto) e de tipos novos com o tempo | Implementada | 29/11 | `SurvivalDirector`; até 260 inimigos ao mesmo tempo |
| 4 inimigos da horda: Rastejante, Corredor, Brutamontes e Guardião (chefe aos 5 min e 2 na abertura do portal) | Implementada | 29/11 | `HordeEnemy`; visuais derivados do guardião e do caçador |
| "Cerco" a cada minuto (anel de inimigos em volta do jogador) | Implementada | 29/11 | Momento de tensão que obriga a usar dash e pulso |
| Gerenciador único da horda (movimento, separação, paredes por mapa de células, reaproveitamento de objetos) | Implementada | 29/11 | `Horde`; desempenho com centenas de inimigos, sem física nem raycast por inimigo |
| Armas automáticas: Estilhaço de Cristal, Órbita de Cristais, Onda de Choque e Raio de Cristal (5 níveis cada) | Implementada | 29/11 | `PlayerWeapons`; o jogador só se move, as armas atacam sozinhas |
| Melhorias passivas: Vigor, Botas Leves, Ímã, Força e Ritmo (5 níveis cada) | Implementada | 29/11 | `Upgrades` (textos) e `Balance` (números) |
| Cristais de experiência deixados pelos inimigos, atraídos pelo jogador | Implementada | 29/11 | Os cristais do jogo viraram a "experiência" (o tema continua o mesmo) |
| Subir de nível: o jogo para e o jogador escolhe 1 de 3 melhorias (mouse ou teclas 1, 2, 3) | Implementada | 29/11 | `LevelUpPanel`; a pausa por cima não "solta" o tempo |
| HUD da arena: barra de experiência, nível, abates, armas atuais, barra do Guardião e seta para o portal | Implementada | 29/11 | |
| Recordes da arena (maior tempo, mais abates, maior nível, estrelas, vitórias) e 3 estrelas (escapar, meta de abates, meta de nível) | Implementada | 29/11 | `SaveSystem.RecordArena`; o recorde vale mesmo na derrota |
| Pulso de cristal (Q) | Modificada | 29/11 | Na arena, também fere e empurra; ganha +1 carga a cada nível |
| Cristais 'C' e kits de vida no mapa | Modificada | 29/11 | Na arena, os cristais do mapa dão experiência extra; kits também caem de inimigos |
| Menu principal | Modificada | 29/11 | "JOGAR" abre a arena; novo botão "MODO EXPLORAÇÃO" abre a seleção das 3 fases; recordes da arena no menu |
| Telas de Vitória e Game Over | Modificada | 29/11 | Mostram tempo, abates, nível, metas das estrelas e recorde da arena |
| 7 sons novos sintetizados (tiro, acerto, morte, cristal, nível, onda, raio) e limite de repetição de sons | Implementada | 29/11 | `AudioManager.PlayLimited` evita chiado com dezenas de inimigos morrendo juntos |
| Linguagem de cores da arena (dourado = ataques do jogador, ciano = experiência, vermelho = inimigos) | Implementada | 29/11 | Na primeira versão, tiros e cristais tinham a mesma cor |
| Teste de balanceamento com robô (`tools/unity.ps1 balance`) | Implementada | 29/11 | Ferramenta de desenvolvimento: simula partidas aceleradas e anota nível, abates e minuto da morte |
| Fases de furtividade (vigias, caçadores, lasers, portas, tutorial) | Modificada | 29/11 | Mantidas como "Modo Exploração" (segundo modo), sem mudanças de regra |
| Visual da arena: "caverna de cristal viva" (paleta clara própria, formações de cristal com luz no lugar dos blocos, veios, pedrinhas, lascas e poças de luz no chão, esporos) | Implementada | 29/11 | Feedback do aluno: arena "escura demais e muito simples". Só na arena; as fases de furtividade continuam escuras |
| Dificuldade da arena | Modificada | 29/11 | Teste do aluno: morreu antes dos 5 min. Menos inimigos e dano, tipos novos mais tarde, cercos menores, mais kits de vida, níveis mais rápidos |
| Interface com acabamento final: botões arredondados com borda e animação ao passar o mouse, painéis em cartões, títulos com brilho, HUD com barras arredondadas | Modificada | 30/11 | Feedback do aluno: menus "simples demais" |
| Fonte Rajdhani (OFL) nos títulos, botões e HUD | Implementada | 30/11 | Recurso de terceiros com licença registrada; a DejaVu continua nos textos com símbolos |
| LEIA-ME.txt no build (como jogar, controles, créditos) | Implementada | 30/11 | Item da Fase 6 do plano |
