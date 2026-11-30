# Plano de reformulação — Coletor de Cristais (entrega final)

Documento de trabalho do Claude Code e do aluno. Ele descreve o jogo que queremos ao final do semestre e o caminho para chegar lá, em fases que sempre terminam com o jogo jogável.

## 0. Como usar este plano

- **Prioridades:** **[E]** Essencial (o jogo não fica "completo" sem isso) · **[I]** Importante (deixa o jogo bom) · **[S]** Se der tempo (polimento extra).
- **Ordem:** fases em sequência. Dentro de cada fase, primeiro os [E], depois os [I] e por último os [S]. Os [S] podem ficar para depois que todas as fases tiverem os seus [E] e [I].
- **Fim de fase:** o jogo compila, o construtor roda, dá para jogar do menu ao fim, há commit e entrada no diário, e o checklist da seção 6 passa.
- **Prazo da entrega final:** `30/11/2026` (segunda-feira, à noite). Ver o **plano enxuto** na seção 1.1: com 4 dias, não há como reservar 5 dias para a Fase 6.
- **Se o prazo apertar, corte nesta ordem:** todos os [S] → [I] da Fase 5 → [I] da Fase 3 → [I] das Fases 2 e 4. Os [E] não saem sem conversar com o aluno.
  > Cada corte é registrado em `FUNCIONALIDADES.md` como "retirada", com o motivo. O DGD e o Post Mortem pedem isso.

## 1. Decisões a confirmar com o aluno antes da Fase 1

1. **Direção de arte.**
   - **A (padrão):** "caverna escura com cristais neon", tudo gerado por código: malhas procedurais, iluminação forte e pós-processamento. As licenças continuam simples.
   - **B:** incluir pacotes CC0 (por exemplo Kenney ou Quaternius) para personagens e cenário. O visual fica mais rico, mas cada pacote precisa ser baixado pelo aluno, importado, configurado e registrado nos créditos, e o PDF de licenças precisa ser refeito.
2. **Fases:** 3 fases, com o tutorial embutido na primeira (padrão), ou 4, com um tutorial separado.
3. **Gamepad:** suportar ou não. Exige o Active Input Handling em "Input System Package (New)" ou "Both" e ajuste no `GameInput`.
4. **Nome do aluno** na constante `CreditsData.Autor`, caso ainda esteja vazia.
5. **Feedback recebido** na Mostra de Games e em testes (seção 9). Melhorias ligadas a feedback ganham prioridade.

**Respostas do aluno (26/11/2026):**

1. Direção de arte **A** (tudo gerado por código).
2. **3 fases**, com o tutorial embutido na primeira.
3. Gamepad: **não é prioridade**, só se sobrar tempo (continua [S]).
4. Nome: **Fernando Guidastri Oliveira** (já em `CreditsData.Autor`).
5. O aluno **não apresentou na Mostra de Games**, então não há feedback de lá. Plano: teste com 2 ou 3 pessoas no domingo (seção 9).
6. NavMesh (pacote AI Navigation): só se sobrar tempo. Fica o desvio de obstáculos atual, melhorado onde for preciso.
7. A proposta inicial (DGD original) está defasada e não guia a implementação. Ela só será resumida no Post Mortem.

## 1.1 Plano enxuto (prazo de 4 dias)

O plano completo (seções 2 a 5) continua sendo a visão do jogo. Com o prazo de 30/11, o escopo foi reduzido ao que mais muda o jogo por hora de trabalho. O aluno faz build, vídeo, itch.io e documentos na segunda-feira. Por isso o desenvolvimento vai até domingo à noite.

| Dia | Trabalho |
|---|---|
| Qui 26/11 | Fase 0 (git, `BatchTools`, `tools/unity.ps1`, nome nos créditos) e início do leitor de fases em texto |
| Sex 27/11 | Fase 1: fases em texto, `GameManager` com várias fases, seleção de fases, salvamento (desbloqueio, estrelas, melhor tempo), "Próxima fase". Fase 3 [E]: escuridão, neblina, lanterna, pós-processamento, câmera, F12 |
| Sáb 28/11 | Fase 2 [E]: dash, pulso de cristal, vigia com cone de visão e "?"/"!", portas e alavancas, placas de dica. **À noite: build de teste no Windows** |
| Dom 29/11 | Fase 4: as 3 fases e o balanceamento. Se sobrar tempo, 1 item [I] (caçador ou lasers). À tarde, teste com 2 ou 3 pessoas. **A partir de ~20h, só correções**, depois build final e capturas |
| Seg 30/11 | Aluno: build final testado, vídeo, itch.io, DGD, Post Mortem, slides, ZIPs e envio. Claude: deixa prontos antes os rascunhos de `ITCH_PAGINA.md`, `ROTEIRO_VIDEO.md`, `LEIA-ME.txt` e esboços do DGD e do Post Mortem |

**Atualização (27/11):** o cronograma por dia deixou de ser fixo. A pedido do aluno, adiantamos o que estava previsto para os dias seguintes enquanto ele tem tempo para acompanhar: Fase 3 e Fase 2 [E] feitas na sexta. Os limites continuam: desenvolvimento até domingo, só correções a partir de ~20h e entregáveis na segunda.

**Escopo (decidido com o aluno em 26/11):** nada é cortado de antemão. Os itens que não cabem no núcleo acima formam um **bloco extra**, feito **nesta ordem** depois que o núcleo do dia estiver pronto. Cada item vai num commit próprio. O que não couber até domingo à noite é registrado em `FUNCIONALIDADES.md` como "retirada (prazo)".

- **Voltam para a Fase 1** (baratos e úteis para o resto): `Balance`, `GameEvents`, opções de resolução e qualidade.
- **Divisão do construtor:** substituída por "arquivos novos do construtor nascem como `partial class`", sem refazer o código existente.
- **Bloco extra, em ordem** (custo estimado):
  1. ~~Lasers (~1h)~~ feito em 27/11
  2. ~~Cristal raro (~45 min)~~ feito em 27/11
  3. ~~Caçador + sistema de barulho (~2h)~~ feito em 27/11
  4. ~~Malhas procedurais: cristal facetado, portal em anel, rochas (~2h)~~ feito em 27/11 (Fase 3)
  5. Fuga final: núcleo, contagem, pedras (~2,5h)
  6. Sentinela com alarme (~1,5h)
  7. Música dinâmica (~1h)
  8. Tela final com créditos (~45 min)
  9. ~~Personagens redesenhados (~2h)~~ feito em 27/11 (Fase 3)
  10. Resultados e Game Over como sobreposição (~1,5h)
  11. Gamepad (~45 min), minimapa (~1h), NavMesh (~2h+, exige instalar o pacote)
- **Regra fixa:** domingo a partir de ~20h, só correções. Nenhum recurso novo entra depois disso.

## 1.2 Mudança de direção: Modo Sobrevivência (29/11)

Em 29/11 (domingo, véspera da entrega), o aluno pediu para levar o jogo para o gênero de sobrevivência contra hordas ("survivors-like"): jogando, ele percebeu que movimento, dash, pulso, inimigos e cristais já formavam a base desse gênero. O Claude avisou do risco do prazo; o aluno decidiu seguir, por ser "um grande diferencial na entrega".

**Decisões do aluno:**

1. As 3 fases de furtividade **continuam** como segundo modo ("Modo Exploração"). O modo novo é o principal ("JOGAR").
2. **Uma arena de ~10 minutos** (em vez de 3 arenas curtas).

**Como o risco foi controlado:** o modo novo foi feito **ao lado** do jogo existente (cena e scripts novos), sem mudar as regras das fases; o jogo ficou jogável o tempo todo. A regra "domingo a partir de ~20h, só correções" foi suspensa para este item, a pedido do aluno.

A seção 2 abaixo descreve o Modo Exploração; o Modo Sobrevivência está na Fase S (seção 5).

## 2. Visão do jogo reformulado

- **Pitch:** com uma lanterna presa ao traje, o jogador explora cavernas escuras atrás de cristais luminosos. Guardiões da mina patrulham os túneis, armadilhas protegem os veios mais ricos e um portal é a única saída.
- **Gênero:** ação e furtividade em 3D, câmera de cima em ângulo (estilo isométrico), partidas de 3 a 6 minutos por fase.
- **Plataforma:** PC (Windows), teclado (gamepad opcional).
- **Público-alvo (proposta):** jogadores casuais a partir de 10 anos que gostam de exploração e desafios leves de furtividade.
- **Pilares:**
  1. **Exploração com tensão:** escuridão, a lanterna e o brilho dos cristais guiam o caminho.
  2. **Furtividade legível:** o jogador sempre entende o que o inimigo vê e por que foi descoberto (cones de visão, "?" e "!", cores).
  3. **Vontade de repetir:** estrelas, melhores tempos e cristais raros escondidos.
- **Loop de uma fase:** entrar → explorar → coletar o mínimo de cristais para abrir o portal (extras rendem estrelas) → evitar ou atordoar guardiões, superar armadilhas e portas → atravessar o portal → tela de resultados → próxima fase.

## 3. Conteúdo do jogo

### 3.1 Controles

| Ação | Teclado | Gamepad [S] |
|---|---|---|
| Mover | WASD / setas | Analógico esquerdo |
| Correr (gasta energia, faz barulho) | Shift | Gatilho esquerdo |
| Dash | Espaço | A |
| Pulso de cristal | Q | X |
| Interagir (portal, alavanca) | E | B |
| Pausar | Esc | Start |
| Captura de tela | F12 | — |

### 3.2 Jogador

Os valores são o ponto de partida para o ajuste fino. Centralize-os numa classe `Balance` (constantes).

- **[E] Vida 100** e **energia 100**, como hoje. A energia é gasta ao correr e no dash e se regenera ao andar ou ficar parado.
- **[E] Dash:** cerca de 6 m em 0,2 s, custo de 30 de energia, recarga de 0,8 s e invulnerável durante o dash. Faíscas e som.
- **[E] Pulso de cristal:** gasta 1 carga e atordoa por 3 s os inimigos num raio de 5 m. O jogador começa cada fase com 1 carga e ganha mais 1 a cada 4 cristais (máximo de 3, mostrado no HUD). Efeito de anel se expandindo e som. Isso dá ao jogador uma resposta ativa às ameaças.
- **[I] Lanterna:** luz spot com sombra apontando para frente do jogador. Ela é a principal fonte de luz da fase.
- **[I] Barulho:** correr emite um "raio de ruído" de 6 m, o dash um de 8 m, e andar não faz barulho. Inimigos que ouvem vão investigar.
- **[I] Feedback:** tremor de câmera e tela vermelha ao levar dano (já existe), poeira nos passos, som de passos e "pitch" subindo ao coletar cristais em sequência rápida.

### 3.3 Inimigos

Todos compartilham uma base (`EnemyBase`) com máquina de estados, um componente de visão (cone + raycast, bloqueado por paredes) e, se aprovado, `NavMeshAgent` (pacote AI Navigation). Olhos emissivos mudam de cor conforme o estado: verde na patrulha, amarelo na suspeita, vermelho na perseguição e azul quando atordoado.

- **[E] Vigia** (evolução do inimigo atual):
  - Patrulha por pontos.
  - Visão em cone de 9 m e 60°, desenhado no chão como uma malha semitransparente.
  - Estados: Patrulha → Suspeita (exibe "?", vira para o ponto, 0,6 s) → Perseguição ("!") → Procura (vai ao último ponto visto) → Retorno à rota.
  - Dano 20. Mantém a carência inicial e o recuo após acertar.
- **[I] Caçador:**
  - Fica parado ou "dormindo" até ouvir barulho ou ver o jogador de perto (5 m).
  - Rápido (velocidade 5, contra 8 do jogador correndo) e desiste após 4 s sem ver o jogador.
  - Dano 25.
- **[I] Sentinela:**
  - Torre fixa que gira um feixe de visão de 12 m.
  - Ao ver o jogador, toca um alarme e chama ao local os inimigos num raio de 15 m.
  - Não causa dano e pode ser atordoada pelo pulso.
- **[S] Guardião:** vigia grande da fuga final (3.6). Persegue em velocidade um pouco menor que a corrida, ignora o pulso e é desviado por obstáculos.

### 3.4 Armadilhas e obstáculos

- **[E] Espinhos** (já existem): mantenha o ciclo escondido → aviso → ativo, com defasagem entre armadilhas vizinhas.
- **[E] Portas e alavancas:** a alavanca (E) abre uma porta ligada a ela. Serve para criar caminhos e pequenos quebra-cabeças.
- **[I] Lasers:** feixe intermitente entre dois postes, com dano 20. Um zumbido 3D indica que está ativo.
- **[S] Piso rachado:** desaba 0,8 s depois de pisado e volta após alguns segundos.
- **[S] Placa de pressão:** mantém uma porta aberta por um tempo limitado.

### 3.5 Coletáveis

- **[E] Cristal comum:** soma na contagem e gera cargas de pulso.
- **[E] Kit de vida:** +25 (já existe).
- **[I] Cristal raro:** 1 por fase, escondido. Aparece na seleção de fases.
- **[S] Power-ups** (escolha no máximo 2): Botas (velocidade +40% por 8 s), Escudo (bloqueia 1 dano) e Manto (invisível para os inimigos por 5 s).

### 3.6 Fases

O tamanho é medido em células de 2 m. Cada fase tem uma paleta própria (luz ambiente, neblina, cor dos cristais e grading).

1. **[E] Galeria de Entrada** (tutorial embutido, cerca de 20x14 células, paleta azul/ciano):
   - Placas de dica ativadas por área: mover, correr, coletar, dash, pulso, alavanca e portal.
   - 2 vigias, espinhos, 1 porta com alavanca, 8 cristais (mínimo 6).
2. **[E] Minas Abandonadas** (cerca de 30x20, paleta âmbar/verde):
   - Corredores e salas, com caçadores e lasers como novidades, além de vigias e 2 portas.
   - Cristal raro atrás de um caminho opcional. 12 cristais (mínimo 9).
3. **[E] Coração de Cristal** (cerca de 34x24, paleta roxa/magenta, mais escura):
   - Sentinelas como novidade, junto com vigias e caçadores. 14 cristais (mínimo 10) e o **Núcleo de Cristal**.
   - **[I] Fuga final:** ao pegar o Núcleo, o portal muda de lugar e começa uma contagem regressiva de 60 s. Pedras caem (círculos de aviso antes), a música muda e, [S], o Guardião aparece.

Curva de dificuldade: a fase 1 ensina o básico; a partir da fase 2, cada fase traz no máximo 2 elementos novos e os combina com os anteriores.

### 3.7 Pontuação e progressão

- **[E] 3 estrelas por fase:** ★ concluir · ★ coletar todos os cristais comuns · ★ terminar abaixo do tempo-meta.
- **[E] Salvamento (PlayerPrefs, com chaves versionadas):** fases desbloqueadas, estrelas, melhor tempo e cristal raro por fase, além das opções. Inclua a opção "Apagar progresso" (com confirmação) nas Opções.
- **[E] Desbloqueio:** concluir uma fase libera a próxima.
- **[I]** O menu mostra o total de estrelas e o progresso de cristais raros.

### 3.8 Interface

- **[E] Menu principal:**
  - Botões: Jogar (seleção de fases), Opções, Como jogar, Créditos e Sair.
  - Mostra a versão do jogo no canto (ex.: `v1.0`).
  - Fundo animado com um cristal e partículas.
- **[E] Seleção de fases:** um cartão por fase com nome, estrelas, melhor tempo, cristal raro e um cadeado quando bloqueada.
- **[E] HUD:**
  - Vida, energia e cargas de pulso.
  - Cristais (x/mínimo e total), tempo e objetivo atual.
  - Dicas do tutorial.
  - Indicador de perigo quando um inimigo está em perseguição.
- **[E] Pausa:** Continuar, Reiniciar fase, Opções, Créditos e Menu principal.
- **[E] Resultados** (sobreposição na própria cena): tempo, cristais, estrelas ganhas (animadas), "Novo recorde!" e os botões Próxima fase, Repetir e Menu.
- **[E] Game Over** (sobreposição): Tentar de novo e Menu. Isso substitui as cenas separadas Victory e GameOver; registre como "modificada".
- **[E] Opções:**
  - Volume de música e de efeitos.
  - Tela cheia, resolução e qualidade gráfica (`QualitySettings`).
  - [S] Liga/desliga o tremor de câmera.
- **[I] Final do jogo:** depois da fase 3, tela de agradecimento com créditos rolando e total de estrelas.
- **[S] Minimapa:** câmera ortográfica numa RenderTexture no canto da tela, com ícones.

### 3.9 Áudio (tudo sintetizado pelo `AudioSynth`, autoria própria)

- **[E] Novos efeitos:** passos, dash, pulso, atordoado, "?" (suspeita), "!" (alerta), porta, alavanca, estrela, hover de botão e tique da contagem.
- **[I] Efeitos 3D** (`spatialBlend = 1`): zumbido do laser, passos dos inimigos e alarme da sentinela. Eles dão informação de furtividade.
- **[I] Música dinâmica:**
  - Uma trilha de exploração por paleta de fase e uma camada de perseguição.
  - O `AudioManager` faz crossfade quando algum inimigo está perseguindo.
  - Trilha própria na fuga final.
- **[E]** Volumes ligados às Opções.

### 3.10 Visual e atmosfera (direção A)

- **[E] Pós-processamento URP:**
  - Volume global com Bloom (brilho dos emissivos), Vignette, Tonemapping (ACES) e Color Adjustments.
  - Um perfil por paleta de fase.
- **[E] Iluminação:**
  - Ambiente escuro com neblina exponencial e a lanterna do jogador.
  - Luzes pontuais sem sombra nos cristais e no portal.
  - Só a lanterna projeta sombra (desempenho).
- **[E] Leitura da câmera:**
  - Ângulo de cerca de 55° a 60° e paredes mais baixas (cerca de 2 m), para o jogador nunca sumir atrás delas.
  - [I] Paredes entre a câmera e o jogador ficam semitransparentes.
- **[I] Malhas procedurais:** cristal facetado (prisma hexagonal com pontas, sombreamento plano), aglomerados de cristais decorativos, rochas (icosfera deformada com ruído), estalactites e portal em anel (toro).
- **[I] Personagens:** jogador com proporções melhores, visor emissivo, mochila e lanterna. Inimigos com silhuetas diferentes por tipo e olhos emissivos por estado.
- **[I] Partículas:** poeira no ar, faíscas do dash, anel do pulso, brilho do portal e pedras da fuga.
- **[S] Câmera:** leve antecipação na direção do movimento e zoom curto em momentos importantes (portal liberado, fuga).

## 4. Arquitetura técnica (alvo)

- **Pastas de scripts:** `Scripts/Core` (GameManager, SaveSystem, GameEvents, Balance, GameInput), `Scripts/Player`, `Scripts/Enemies`, `Scripts/Level` (portas, alavancas, armadilhas, portal, coletáveis), `Scripts/UI`, `Scripts/Audio` e `Scripts/Editor/Builder`. Ao mover arquivos, mova os `.meta` junto.
- **Construtor modular:** divida `ProjectBuilder.cs` em `partial class ProjectBuilder` por área (Textures, Materials, Meshes, Audio, Animations, Prefabs, UI, Levels, PostFX). Mantenha os nomes dos menus.
- **Fases em texto:** um arquivo `.txt` por fase em `Assets/_Project/Levels/`. O construtor lê cada arquivo e gera uma cena (`Level01`, `Level02`, `Level03`). Ao gerar as paredes, junte células vizinhas em blocos maiores para reduzir o número de objetos. Documente o formato final em `Assets/_Project/Levels/LEIA-ME.md`. Sugestão de formato (pode ser ajustado):

  ```
  [fase]
  nome = Galeria de Entrada
  paleta = azul
  cristais_minimos = 6
  tempo_meta = 90

  [mapa]
  ####################
  #P...a......#....C.#
  #....##..S..D..H...#
  #C...##.b...#......#
  #....K....?.#....X.#
  ####################

  [inimigos]
  vigia: a b

  [dicas]
  ? = Aperte ESPAÇO para dar um dash
  ```

  Legenda sugerida:
  - `#` parede · `.` chão · `P` início · `X` portal
  - `C` cristal · `R` cristal raro · `N` núcleo · `H` kit de vida
  - `S` espinhos · `L` poste de laser (dois `L` alinhados formam um laser)
  - `D` porta · `K` alavanca: a n-ésima `K` abre a n-ésima `D`, na ordem de leitura
  - `?` placa de dica (na ordem da seção `[dicas]`) · `a`–`z` pontos de rota
  - `G` caçador · `T` sentinela (inimigos de posição única)
- **Fluxo de cenas:** `MainMenu` → seleção de fases (painel no menu) → `LevelNN` (resultados e game over como sobreposições) → próxima fase ou menu → após a última fase, a tela final. O `GameManager` de cada fase lê seus dados (nome, mínimo de cristais, tempo-meta) de um componente `LevelInfo` criado pelo construtor.
- **Desacoplamento:** uma classe estática `GameEvents` com eventos (cristal coletado, inimigo alertou, jogador atingido, portal liberado), para que HUD, áudio e câmera reajam sem referências cruzadas.
- **Salvamento:** `SaveSystem` envolvendo PlayerPrefs, com prefixo versionado (ex.: `cdc.v2.`).
- **Ferramentas:** `BatchTools.cs` (BuildProject e BuildWindows para o modo batch) e `tools/unity.ps1` (atalho para compilar, construir e gerar o build e mostrar os erros do log).
- **[S] Testes automáticos:** testes EditMode (Unity Test Framework) para o leitor de fases.

## 5. Roteiro por fases

### Fase 0 — Preparação (sem mudar o jogo)

- [x] [E] Verificar que `git` está disponível. Iniciar o repositório com o `.gitignore` fornecido e fazer o primeiro commit do estado atual (que funciona).
- [x] [E] Ler todo o código atual e confirmar que o construtor roda sem erros.
- [x] [E] Criar `BatchTools.cs` e `tools/unity.ps1` e testar a compilação em modo batch (com o Unity fechado).
- [x] [E] Confirmar com o aluno as decisões da seção 1 e o prazo, e propor o cronograma.
- [x] [E] Dividir `ProjectBuilder.cs` em arquivos parciais: **substituído** por arquivos novos do construtor como `partial class`, sem refazer o código existente (seção 1.1).

**Pronto quando:** o jogo está igual ao de hoje, tudo está versionado e dá para compilar e construir pela linha de comando.

### Fase 1 — Fundação: fases em texto, fluxo e salvamento

- [x] [E] Leitor de fases em texto e geração de cena por fase. Converter a arena atual em `Level01.txt` provisório, que precisa jogar como hoje.
- [x] [E] `LevelInfo`, um `GameManager` adaptado a várias fases e um "mínimo de cristais" no lugar de "todos os cristais".
- [x] [E] `SaveSystem`, desbloqueio de fases e seleção de fases no menu.
- [x] [E] Resultados e Game Over com Próxima fase, Repetir e Menu. **Modificado:** continuam como cenas separadas (Victory e GameOver). A troca por sobreposição foi para o bloco extra (seção 1.1).
- [x] [E] Opções com volumes, tela cheia, resolução e qualidade, salvas (e "Apagar progresso" com confirmação).
- [x] [E] `GameEvents` e `Balance`.
- [x] (extra) Teste automático no build (`tools/unity.ps1 smoke`): percorre todas as fases sozinho e tira fotos das telas.

**Pronto quando:** dá para jogar duas fases de teste em sequência, o progresso fica salvo ao fechar o jogo e as opções funcionam.

### Fase 2 — Jogabilidade central

- [x] [E] Dash com energia, recarga e invulnerabilidade.
- [x] [E] Pulso de cristal com cargas, atordoamento e HUD.
- [x] [E] Vigia refeito: estados, visão em cone com raycast, cone desenhado no chão, "?" e "!", olhos por estado. **Decisão:** sem NavMesh (o aluno deixou para "se sobrar tempo"); mantido o desvio de paredes, agora na base comum `EnemyBase`.
- [x] [E] Portas e alavancas.
- [x] [I] Sistema de barulho (correr e dash) e Caçador.
- [ ] [I] Sentinela com alarme.
- [x] [I] Lasers.
- [ ] [S] Piso rachado, placa de pressão e power-ups.

**Pronto quando:** numa fase de teste, todos os elementos [E] e [I] funcionam juntos, sem erros no Console, e as correções da lista do `CLAUDE.md` continuam valendo.

### Fase 3 — Visual e atmosfera

- [x] [E] Tecla F12 que salva capturas em `Capturas/` (no build, ao lado do executável; no editor, na raiz do projeto).
- [x] [E] Pós-processamento (Volume e perfil por paleta) e câmera com `renderPostProcessing`.
- [x] [E] Iluminação escura, neblina e lanterna do jogador. Ajustar o ângulo da câmera e a altura das paredes.
- [x] [I] Malhas procedurais (cristal facetado, rochas, aglomerados, portal em anel). **Modificado:** sem estalactites, porque a câmera de cima não as mostraria.
- [x] [I] Personagens redesenhados: explorador e guardião. Os inimigos novos da Fase 2 ganham visual próprio quando forem criados.
- [x] [I] Partículas de ambiente (poeira e faíscas do portal). As de habilidades entram com o dash e o pulso. **Modificado:** em vez de paredes semitransparentes, a câmera ficou mais alta (~58°), e o jogador não some atrás das paredes.
- [ ] [S] Antecipação e zoom de câmera.

**Pronto quando:** as capturas de tela das três paletas parecem de um jogo acabado, e o jogo roda a 60 fps em 1080p num PC comum (conferir com Stats e Profiler).

### Fase 4 — Conteúdo: as três fases

- [x] [E] Galeria de Entrada com tutorial (6 placas de dica: andar/coletar, cone dos vigias, correr e barulho, dash nos espinhos, alavanca, pulso). 2 vigias, 1 porta, 8 cristais (mínimo 6), cristal raro atrás de espinhos.
- [x] [E] Minas Abandonadas (32x22): caçadores e lasers como novidade, 2 vigias, 2 portas (uma delas abre o caminho opcional do cristal raro), 12 cristais (mínimo 9).
- [x] [E] Coração de Cristal (34x24): 5 vigias, 2 caçadores, 5 lasers, espinhos, 2 portas, portal na câmara central, 14 cristais (mínimo 10). **Modificado:** sem sentinelas e sem núcleo/fuga por enquanto (itens 5 e 6 do bloco extra); entram se sobrar tempo.
- [ ] [I] Fuga final (Núcleo, contagem, pedras, música).
- [ ] [I] Cristais raros escondidos e tempos-meta ajustados (jogar cada fase e registrar o tempo de uma partida boa + cerca de 20%). **Cristal raro escondido nas 3 fases** (27/11). Tempos-meta provisórios (90, 120, 170 s), estimados pelo tamanho do caminho; ajustar na rodada de balanceamento.
- [ ] [S] Guardião.
- [ ] [E] Rodada de balanceamento: o aluno joga as três fases e o Claude ajusta `Balance` a partir do que ele relatar.

**Pronto quando:** dá para jogar a campanha completa do início ao fim, com dificuldade crescente e sem bloqueios (toda fase pode ser concluída).

### Fase 5 — Interface, áudio e polimento

- [x] [E] Menu principal, seleção de fases, HUD e pausa com o visual final (30/11: botões e painéis arredondados, fonte Rajdhani, animação ao passar o mouse). **Modificado:** sem tela "Como jogar" separada; os controles e o resumo dos dois modos ficam no menu, no HUD e no `LEIA-ME.txt` do build.
- [ ] [E] Novos efeitos sonoros.
- [ ] [I] Efeitos 3D e música dinâmica (crossfade de perseguição, trilha da fuga).
- [ ] [I] Tela final com créditos rolando.
- [ ] [I] Revisar todos os textos (ortografia, acentos, clareza).
- [ ] [S] Gamepad, minimapa e liga/desliga do tremor de câmera.

**Pronto quando:** um jogador que nunca viu o jogo entende o que fazer só pelo tutorial e pelo HUD.

### Fase S — Modo Sobrevivência (29/11, ver seção 1.2)

- **Loop:** sobreviver 10 min na arena (inimigos nascem sem parar e ficam mais fortes) → o portal abre → chegar nele no meio da horda e apertar E. Inimigos derrotados deixam cristais de experiência; cada nível dá a escolha de 1 entre 3 melhorias.
- [x] [E] Arena em texto (`Arena01.txt`, `modo = sobrevivencia`) e cena gerada pelo construtor; validação própria (todo o chão ligado ao início).
- [x] [E] Horda com gerenciador único (`Horde`): nascimento fora da tela, movimento com separação, paredes por mapa de células, objetos reaproveitados.
- [x] [E] 4 tipos de inimigo (Rastejante, Corredor, Brutamontes, Guardião) e ritmo por tempo (`SurvivalDirector`): cercos a cada minuto, chefe aos 5 min, 2 chefes no portal.
- [x] [E] Armas automáticas (Estilhaço, Órbita, Onda de Choque, Raio) e passivas (Vigor, Botas, Ímã, Força, Ritmo), 5 níveis cada.
- [x] [E] Experiência, níveis e tela de escolha (mouse ou 1, 2, 3); a pausa por cima da escolha não solta o tempo.
- [x] [E] HUD da arena, seta para o portal, telas de Vitória e Game Over com os números da arena, recordes salvos.
- [x] [E] Menu: "JOGAR" (arena) e "MODO EXPLORAÇÃO" (seleção das 3 fases).
- [x] [I] Sons novos e limite de repetição de sons.
- [x] [I] Teste automático da arena no `SmokeTest` e robô de balanceamento (`tools/unity.ps1 balance`); arena no teste de desempenho.
- [ ] [E] Rodada de balanceamento com o aluno jogando a arena (o robô dá só o ponto de partida).
- [ ] [S] Mais variedade: baús/power-ups no chão, inimigos que atiram, segunda arena.

**Pronto quando:** dá para jogar a arena do menu até a vitória ou a derrota, sem erros, com dificuldade crescente e a 60 fps com o máximo de inimigos.

### Fase 6 — Fechamento e entrega (reservar pelo menos 5 dias)

- [x] [E] Player Settings, com confirmação do aluno (30/11): Product Name "Coletor de Cristais", Company Name "Fernando Guidastri", versão `1.0` (definidos por código em `SetBuildSettings`). **Adiado:** janela 1920x1080 por padrão e ícone gerado por código (o jogo abre na resolução das Opções).
- [ ] [E] Menu **Coletor de Cristais → Gerar Build Windows** (e versão batch):
  - Gera em `Build_Windows/` (fora de `Assets`).
  - Copia `LICENSE_DejaVu.txt`, `LICENSE_Rajdhani_OFL.txt` e um `LEIA-ME.txt` com controles e créditos para a pasta (feito em 30/11).
- [ ] [E] Teste completo no **build** (não só no editor), com o checklist da seção 6.
- [ ] [E] Atualizar `CreditsData.cs`, `docs/ASSETS_E_LICENCAS.md`, `docs/FUNCIONALIDADES.md` e o diário.
- [x] [E] Rascunhar `docs/ITCH_PAGINA.md` (descrição, objetivo, controles, como jogar, créditos) e `docs/ROTEIRO_VIDEO.md` (o que mostrar em 1–3 min e em que ordem). Feito em 29/11, já com o Modo Sobrevivência.
- [ ] [E] Lembrar o aluno dos itens que ele produz fora do Unity: DGD, Post Mortem, slides, vídeo, página do itch.io e ZIPs na estrutura do enunciado.

**Pronto quando:** o build abre em outro PC, o jogo pode ser jogado do início ao fim e todos os itens do checklist do enunciado estão prontos.

## 6. Checklist de testes (rodar ao fim de cada fase)

- [ ] Console sem erros ao compilar, ao construir e durante o jogo.
- [ ] Menu → seleção de fases → jogar → resultados → próxima fase → … → tela final.
- [ ] Pausa: congela inimigos, armadilhas, tempo e áudio. Continuar, Reiniciar, Opções, Créditos e Menu funcionam. Sair pela pausa não descongela a partida durante o fade.
- [ ] Nenhuma vitória, dano ou interação acontece com o jogo pausado.
- [ ] Inimigos não atravessam paredes nem portas fechadas. A carência inicial e o recuo após acertar continuam funcionando.
- [ ] Game Over → Tentar de novo reinicia a fase do zero.
- [ ] Progresso e opções continuam após fechar e abrir o jogo. "Apagar progresso" funciona.
- [ ] Todas as fases podem ser concluídas e nenhuma área deixa o jogador preso.
- [ ] Créditos completos e corretos, com o nome do aluno.
- [ ] Desempenho: cerca de 60 fps em 1080p no PC do aluno. Medir com `.\tools\unity.ps1 perf` (todas as fases, nas qualidades Alta, Média e Baixa) e, em outros PCs, com o contador F3.

## 7. Riscos

| Risco | Como evitar |
|---|---|
| Escopo grande demais para o prazo | Prioridades [E]/[I]/[S], fases sempre jogáveis, cortes na ordem da seção 0 |
| Construtor monolítico difícil de manter | Divisão em arquivos parciais na Fase 0 |
| Pacote AI Navigation ou pós-processamento com configuração diferente da esperada | Testar numa cena de teste antes de integrar; registrar no diário |
| Câmera escondendo o jogador atrás de paredes | Paredes baixas + ângulo alto (E) e transparência (I) |
| Muitas luzes deixando o jogo lento | Só a lanterna com sombra; luzes de cristal sem sombra e com alcance curto |
| Perder o projeto de novo | Git com commits frequentes + cópia do repositório ou ZIP na nuvem ao fim de cada fase |

## 8. Material para a entrega final (produzir ao longo do caminho)

- `docs/DIARIO_DE_DESENVOLVIMENTO.md`: dificuldades e soluções (Post Mortem).
- `docs/FUNCIONALIDADES.md`: o que foi implementado, modificado e retirado em relação à proposta inicial (DGD e Post Mortem).
- Capturas com F12 ao fim das Fases 3, 4 e 5 (para o DGD, os slides, o itch.io e o item de capturas).
- `docs/ITCH_PAGINA.md` e `docs/ROTEIRO_VIDEO.md` (Fase 6).

## 9. Feedback da Mostra de Games e de testes *(preencher)*

| Origem (Mostra / teste / professor) | Feedback recebido | Melhoria planejada (item do plano) | Status |
|---|---|---|---|
| Mostra de Games | Nenhum: o aluno não apresentou o jogo na Mostra | — | — |
| Aluno (teste da Fase 1, 27/11) | O jogo parece "cru" perto dos jogos dos colegas (modelos, mecânicas e menus mais polidos; ex.: um jogo de cristais numa floresta "infinita") | Fase 3 inteira antecipada para 27/11 (atmosfera, luz, modelos); mecânicas na Fase 2 e menus na Fase 5 | Visual feito; resto planejado |
| Aluno (teste da Fase 1, 27/11) | Depois de apertar E no portal, os inimigos ainda acertavam durante a espera pela tela de vitória | Nada fere o jogador depois do fim da fase; os inimigos param | Corrigido (teste automático confere) |
| Aluno (teste da arena, 29/11) | Arena "bem balanceada", mas morreu antes dos 5 min; ambientação "escura demais e muito simples" | Visual "caverna de cristal viva" só na arena e dificuldade suavizada (Fase S) | Feito |
| Teste (domingo, 29/11) | *(preencher após o teste com 2 ou 3 pessoas)* | | Planejado |

> O Post Mortem pergunta pelos feedbacks da Mostra e dos testes posteriores. Como não houve Mostra, o teste de domingo é a fonte de feedback. Anote o que as pessoas disserem e onde travaram, sem explicar o jogo antes.
