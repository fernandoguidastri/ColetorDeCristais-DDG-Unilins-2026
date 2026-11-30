# DGD — Coletor de Cristais (versão final)

> **Rascunho** montado a partir do diário, da tabela de funcionalidades e do plano. Revise, ajuste o que quiser com as suas palavras, acrescente capturas de tela (pasta `Capturas/`, tecla F12) e exporte como `DGD_Atualizado.pdf`.

## 1. Identificação

| | |
|---|---|
| **Título** | Coletor de Cristais |
| **Autor** | Fernando Guidastri Oliveira |
| **Disciplina** | Desenvolvimento de Games — entrega final (30/11/2026) |
| **Plataforma** | PC (Windows), teclado e mouse |
| **Motor** | Unity 6 (6000.6.11f1), Universal Render Pipeline |
| **Versão** | 1.0 |

## 2. Conceito, gênero, tema e objetivo

- **Conceito:** no fundo de uma mina abandonada, os cristais despertaram os guardiões da caverna. Um explorador, armado só com o poder dos cristais, precisa sobreviver e escapar por um portal.
- **Gênero:** ação e sobrevivência contra hordas em 3D, com câmera de cima ("survivors-like"), mais um modo secundário de furtividade.
- **Tema:** exploração de cavernas de cristal; visual de "caverna de cristal viva", com cristais brilhantes coloridos.
- **Objetivo:**
  - **Modo Sobrevivência:** sobreviver 10 minutos à horda até o portal abrir e então chegar até ele.
  - **Modo Exploração:** coletar o mínimo de cristais de cada fase sem ser pego e escapar pelo portal.

## 3. Público-alvo

Jogadores casuais a partir de 10 anos que gostam de partidas curtas de ação (até 10 minutos), de evoluir o personagem a cada partida e de desafios leves de furtividade.

## 4. Mecânicas e interações

### 4.1 Modo Sobrevivência (principal)

- **Movimento:** o jogador só se move; as armas atacam sozinhas. Correr gasta energia; o **dash** (Espaço) é rápido e deixa o jogador invulnerável por um instante.
- **Armas automáticas** (5 níveis cada):
  - **Estilhaço de Cristal** (arma inicial): atira no inimigo mais próximo.
  - **Órbita de Cristais:** cristais giram em volta do jogador e ferem quem encostar.
  - **Onda de Choque:** de tempos em tempos, um anel fere e empurra os inimigos por perto.
  - **Raio de Cristal:** um feixe atravessa todos os inimigos numa linha.
- **Melhorias passivas** (5 níveis cada): Vigor (vida máxima), Botas Leves (velocidade), Ímã (alcance para puxar cristais), Força (dano) e Ritmo (velocidade das armas).
- **Experiência e níveis:** inimigos derrotados deixam cristais de experiência (ciano; dourado nos maiores), que voam até o jogador quando ele chega perto. A cada nível, o jogo para e o jogador escolhe 1 entre 3 melhorias sorteadas (mouse ou teclas 1, 2 e 3).
- **Pulso de cristal (Q):** fere e empurra os inimigos em volta (a saída de um cerco). Ganha uma carga a cada nível (máximo 3).
- **Ritmo da partida:**
  - Os inimigos nascem fora da tela, cada vez mais rápido e mais fortes.
  - Tipos novos entram com o tempo.
  - A cada minuto há um **cerco**: um anel de inimigos em volta do jogador.
  - Aos 5 minutos aparece o **Guardião** (chefe).
  - Aos 10 minutos o **portal abre**, junto com mais 2 chefes. Uma seta no chão mostra o caminho até ele.
- **Pontuação:** 3 estrelas (escapar, derrotar 1300 inimigos, chegar ao nível 25) e recordes salvos (maior tempo, mais abates, maior nível), que valem mesmo na derrota.
- **Linguagem de cores:** dourado = ataques do jogador; ciano = experiência; vermelho = inimigos.

### 4.2 Modo Exploração (3 fases de furtividade)

- Coletar o **mínimo de cristais** de cada fase para liberar o portal; os cristais extras valem estrela.
- **Furtividade legível:**
  - Os vigias enxergam num **cone desenhado no chão** e mostram "?" (desconfiado) e "!" (perseguindo).
  - Correr e o dash fazem **barulho**, e os inimigos vão investigar.
- **Pulso de cristal (Q):** atordoa os inimigos por perto. As cargas vêm dos cristais coletados.
- **Obstáculos:** espinhos que sobem em "onda", lasers que piscam antes de ligar (o dash atravessa) e portas abertas por alavancas da mesma cor.
- **Cristal raro** escondido em cada fase.
- **3 estrelas por fase:** concluir, pegar todos os cristais e ficar abaixo do tempo-meta. As fases são liberadas em sequência.

## 5. Personagens, objetos e inimigos

| Elemento | Descrição |
|---|---|
| Explorador (jogador) | Capacete com lanterna (a principal luz nas fases), mochila com um cristal, faixa luminosa no peito |
| Rastejante | Pequeno e lento; vem em grande número (arena) |
| Corredor | Rápido, quase a velocidade do jogador andando (arena) |
| Brutamontes | Lento, com muita vida, quase não é empurrado (arena) |
| Guardião | Chefe enorme com coroa de cristais dourados (arena) |
| Vigia | Patrulha com cone de visão e estados "?" e "!" (exploração) |
| Caçador | Dorme com um círculo de percepção no chão; acorda com barulho ou com o jogador por perto (exploração) |
| Cristais | Comum (portal e estrelas), raro (escondido), de experiência (arena) |
| Kit de vida | Recupera vida (no mapa e, na arena, cai de inimigos) |
| Portal | Anel de pedra com campo em espiral; é a saída das fases e da arena |
| Portas, alavancas, lasers, espinhos, placas de dica | Obstáculos e tutorial do Modo Exploração |

## 6. Fases e ambientes

- **Arena "Caverna da Horda"** (Modo Sobrevivência):
  - Caverna aberta de 80 x 68 m, paleta "cristal".
  - Formações de cristal violeta, azul e verde, com luz própria, servem de obstáculo.
  - O chão tem veios de cristal, poças de luz e esporos luminosos.
- **Modo Exploração** (dificuldade crescente; cada fase traz no máximo 2 novidades):
  1. **Galeria de Entrada** (paleta azul): tutorial em 6 placas de dica, com 2 vigias, espinhos, uma porta e 8 cristais.
  2. **Minas Abandonadas** (paleta âmbar): caçadores e lasers como novidade, com um caminho opcional até o cristal raro.
  3. **Coração de Cristal** (paleta roxa): junta tudo; o portal fica na câmara central, atrás de uma porta e de um laser.

## 7. Controles

| Ação | Tecla |
|---|---|
| Mover | WASD ou setas |
| Correr (gasta energia) | Shift |
| Dash | Espaço |
| Pulso de cristal | Q |
| Escolher melhoria (arena) | Clique ou 1, 2, 3 |
| Portal e alavancas | E |
| Pausar | Esc ou P |
| Captura de tela | F12 |
| Contador de FPS | F3 |

## 8. Interface e elementos de jogo

- **Menu principal:**
  - Botões JOGAR, MODO EXPLORAÇÃO, OPÇÕES, CRÉDITOS e SAIR.
  - Recordes da arena e estrelas do Modo Exploração.
  - Versão do jogo e cena 3D de fundo.
- **Seleção de fases:** cartões com estrelas, melhor tempo, cristal raro e cadeado nas fases bloqueadas.
- **Opções:** volume da música e dos efeitos, tela cheia, resolução, qualidade gráfica (Alta, Média ou Baixa) e "Apagar progresso".
- **HUD:**
  - Vida, energia, cargas do pulso, tempo, objetivo e avisos.
  - Na exploração: cristais e o aviso "VOCÊ FOI VISTO".
  - Na arena: barra de experiência e nível, abates, armas atuais, barra do Guardião e seta para o portal.
- **Tela de nível (arena):** 3 cartões com a borda na cor do tipo (azul = arma, dourado = melhoria).
- **Pausa, Vitória e Game Over:** estrelas animadas, critérios de cada estrela e recordes.
- **Créditos:** por categoria (nome, autor, fonte e licença).
- **Estilo:**
  - Botões e painéis arredondados, com animação e som ao passar o mouse.
  - Títulos na fonte Rajdhani e textos longos na DejaVu Sans.

## 9. Recursos e tecnologias

- **Unity 6 + URP:**
  - Renderização Forward+, que suporta dezenas de luzes coloridas.
  - Pós-processamento: brilho (bloom), vinheta, tonemapping ACES e ajuste de cor.
  - Neblina e lanterna com sombra.
- **Tudo gerado por código:** um script construtor (`ProjectBuilder`) cria texturas (ruído Perlin), materiais, malhas procedurais (cristais facetados, rochas, anel do portal), animações, prefabs, cenas e interface. **Os sons e as músicas são sintetizados por código** (`AudioSynth`).
- **Fases em arquivos de texto:** cada caractere é uma célula de 2 m. O construtor valida os mapas: rota dos vigias, se a fase pode ser concluída andando e se o chão da arena está todo ligado.
- **Horda com centenas de inimigos:**
  - Um único gerenciador move todos.
  - Uma grade espacial acha os vizinhos (separação).
  - As paredes vêm de um mapa de células, sem física por inimigo.
  - Objetos são reaproveitados (pooling).
  - Desempenho no pior caso (260 inimigos e todas as armas): mais de 300 FPS na máquina de desenvolvimento.
- **Testes automáticos:**
  - Teste de fumaça no build: percorre todas as fases e a arena e tira fotos das telas.
  - Robô de balanceamento: joga a arena acelerado e anota até onde chega.
  - Teste de desempenho em 1080p.
- **Outros:** salvamento com PlayerPrefs, Input System, controle de versão com Git e GitHub, e desenvolvimento assistido por IA (Claude, da Anthropic).

## 10. Créditos e licenças

| Recurso | Autor / fonte | Licença |
|---|---|---|
| Modelos (primitivas montadas por código e malhas procedurais), texturas, materiais, animações, 26 efeitos sonoros e 2 músicas | Autoria própria (gerados por código) | Sem recursos de terceiros |
| Fonte DejaVu Sans e DejaVu Sans Bold 2.37 | Bitstream, Tavmjong Bah e DejaVu Fonts Team — dejavu-fonts.github.io | Bitstream Vera e Arev Fonts License (arquivo `LICENSE_DejaVu.txt`) |
| Fonte Rajdhani Bold e SemiBold | Indian Type Foundry — Google Fonts | SIL Open Font License 1.1 (arquivo `LICENSE_Rajdhani_OFL.txt`) |
| Unity 6 e pacotes (Universal RP, Input System, UGUI) | Unity Technologies | Termos de uso do Unity e Unity Companion License |
| Programação assistida por IA | Claude (Anthropic) | — |

## 11. Funcionalidades implementadas, modificadas e retiradas

> Lista completa em `docs/FUNCIONALIDADES.md`. Resumo das principais:

- **Implementadas:**
  - Modo Sobrevivência completo: arena, horda, 4 inimigos, 4 armas, 5 passivas, níveis, chefes, recordes.
  - Fases em texto com validação automática.
  - Estrelas, progresso salvo e seleção de fases.
  - Dash, pulso de cristal e barulho.
  - Vigia com cone de visão e caçador.
  - Lasers, portas e alavancas, cristal raro.
  - Visual de caverna com pós-processamento e lanterna.
  - Opções e qualidade gráfica; captura com F12; contador de FPS.
  - Áudio sintetizado.
  - Testes automáticos.
- **Modificadas:**
  - O inimigo de patrulha virou o vigia com cone de visão.
  - O portal passou a abrir com o mínimo de cristais.
  - O melhor tempo passou a ser por fase.
  - A câmera ficou mais alta (no lugar de paredes transparentes).
  - O jogo principal virou sobrevivência, e a furtividade virou o Modo Exploração.
  - A interface ganhou o acabamento final.
- **Retiradas:**
  - A arena única original (virou as fases).
  - A detecção por raio fixo (virou o cone).
  - Texturas de tijolo, estalactites e a tela "Como jogar" separada (os controles ficam no menu e no LEIA-ME).
  - NavMesh, sentinela, fuga final e gamepad (prazo).
