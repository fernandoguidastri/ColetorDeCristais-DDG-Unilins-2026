# Diário de desenvolvimento — Coletor de Cristais

Registro cronológico do que foi feito, por quê, quais problemas apareceram e como foram resolvidos. Serve de base para o Post Mortem e para a seção de funcionalidades do DGD.

Modelo de entrada:

```
## AAAA-MM-DD — Título curto
- O que mudou:
- Por quê:
- Problemas encontrados:
- Como foram resolvidos:
- Como testar:
```

---

## 2026-10-08 — Primeira versão jogável (entrega anterior)

- **O que mudou:** criação do jogo por um script construtor (`ProjectBuilder.cs`), que gera texturas, materiais, animações, prefabs e as cenas Menu, Jogo, Vitória e Game Over.
  - Mecânicas: movimento com corrida e energia, 10 cristais, 2 kits de vida, 3 inimigos de patrulha e perseguição, armadilhas de espinhos e portal liberado com todos os cristais.
  - Interface: HUD com vida, energia, cristais e tempo, além de menu de pausa.
- **Por quê:** gerar tudo por código permite recriar o projeto inteiro a qualquer momento e mantém todos os recursos visuais como autoria própria.

## 2026-11-17 — Revisão e refinamento (pacote de atualização v1)

- **O que mudou:**
  - Áudio sintetizado por código (9 efeitos e 2 trilhas).
  - Transições com fade entre cenas e tela de créditos por categoria.
  - Partículas na coleta e no dano.
  - Objetivo dinâmico no HUD e barra de vida piscando com vida baixa.
  - Melhor tempo no menu e "Novo recorde!".
  - Fonte DejaVu Sans no lugar da fonte embutida do Unity.
  - Relação de assets e licenças em PDF.
- **Problemas encontrados e soluções:**
  - Pausar perto do portal e apertar E dava vitória → interação bloqueada na pausa.
  - Inimigos atravessavam muros e pilares → detecção de obstáculos com deslizamento.
  - Um inimigo nascia perto do jogador → rota e ponto de partida ajustados, e carência de 2,5 s.
  - O jogador levava dano com o jogo pausado → dano ignorado na pausa.
  - O inimigo acertava golpes em sequência → recuo de 1,3 s após acertar.

## 2026-11-24 — Revisão v2 antes de aplicar no Unity

- **Problema:** os scripts novos só tinham passado por checagem de sintaxe e nunca tinham sido compilados no Unity.
- **Solução:**
  - Conferência das APIs usadas no código-fonte do Unity 6000.6.5f1.
  - Compilação de teste nas três configurações de entrada (Input Manager, Input System e as duas juntas).
  - Execução do gerador de áudio para validar os WAVs.
- **Correções:**
  - Sair para o menu pela pausa fazia a partida voltar a rodar durante o fade → agora a partida fica congelada.
  - O EventSystem gravava referências temporárias do Input System na cena → removido.
  - O ajuste de duração das partículas podia gerar erro → o sistema é parado antes.
- **Licenças:** os arquivos da fonte eram uma cópia de distribuição Linux e a licença estava incompleta (faltava a parte Arev, de Tavmjong Bah). Agora o projeto usa os arquivos oficiais da versão 2.37 e o texto completo da licença. PDF de licenças refeito.
- **Créditos:** linha de autoria com o nome do aluno (`CreditsData.Autor`).

## 2026-11-24 — Perda do projeto e recuperação

- **Problema:** o projeto Unity original foi perdido.
- **Solução:**
  - Projeto novo no Unity 6000.6.5f1 com o template Universal 3D.
  - Cópia da pasta `Assets/_Project` do pacote v2 e execução do construtor.
  - O jogo foi recriado e rodou sem erros no mesmo dia.
- **Aprendizado:** gerar o jogo por código permitiu a recuperação completa. Faltava backup e controle de versão, e isso passou a fazer parte do plano (git + cópia na nuvem).

## 2026-11-26 — Planejamento da reformulação para a entrega final

- **Avaliação:** a versão atual cumpre a entrega anterior, mas é "crua" para a entrega final: uma única arena, um tipo de inimigo, poucas ações do jogador e visual simples.
- **Decisão:** reformular o jogo com o Claude Code no VS Code, editando direto na pasta do projeto, seguindo `docs/PLANO_REFORMULACAO.md` (fases sempre jogáveis e prioridades Essencial, Importante e Se der tempo).

## 2026-11-26 — Fase 0: preparação, decisões e plano enxuto

- **O que mudou:**
  - Repositório git criado, com o primeiro commit do estado que funcionava. O `.gitignore` agora também ignora o `.slnx` gerado pela IDE.
  - `BatchTools.cs`: roda o construtor e gera o build para Windows sem abrir o Unity (modo batch), terminando com código 0 ou 1.
  - Novo menu **Coletor de Cristais → Gerar Build Windows**: gera em `Build_Windows/` e copia `LICENSE_DejaVu.txt` para a pasta.
  - `tools/unity.ps1`: atalho de linha de comando (`compile`, `build`, `windows`, `all`) que mostra só os erros importantes do log.
  - O construtor ganhou `RunBuild()`, que retorna sucesso ou erro e não abre janelas em modo batch.
  - Nome do aluno nos créditos (`CreditsData.Autor`).
  - Versão do Unity corrigida nos documentos e nos créditos para **6000.6.11f1** (a versão real do projeto).
- **Decisões do aluno:** direção de arte A (tudo por código), 3 fases com tutorial na primeira, gamepad e NavMesh só se sobrar tempo.
- **Problema:** a entrega final é em **30/11**, só 4 dias depois do início. O plano completo previa semanas, com 5 dias só para o fechamento.
- **Solução:** um **plano enxuto** (seção 1.1 do plano), que prioriza o que mais muda o jogo:
  - Várias fases com progresso salvo.
  - Atmosfera escura com lanterna.
  - Dash, pulso, vigia com cone de visão, portas e alavancas.
  - Desenvolvimento até domingo e documentos na segunda.
  - Os outros itens foram cortados ou adiados por prazo.
- **Feedback:** o aluno não apresentou na Mostra de Games. Para ter feedback real no Post Mortem, foi planejado um teste com 2 ou 3 pessoas no domingo.
- **Verificação:** compilação e construtor rodados em modo batch, sem erros. O construtor gera os mesmos objetos de antes (as diferenças no git são só IDs internos dos assets recriados).
- **Como testar:** abrir o projeto no Unity, rodar **Coletor de Cristais → Construir Projeto Completo**, jogar do menu até o fim e conferir o nome em Créditos.

## 2026-11-26 — Fase 1: fases em texto, progresso salvo e opções

- **O que mudou:**
  - **Fases em arquivos de texto** (`Assets/_Project/Levels/LevelNN.txt`): cada caractere é uma célula de 2 m (`#` parede, `C` cristal, `S` espinho, `P` jogador, `X` portal, letras = rota dos vigias, `?` placa de dica). O construtor gera uma cena por arquivo. Formato documentado em `Levels/LEIA-ME.md`.
  - **Geometria otimizada:** paredes e piso viram uma malha cada. As células vizinhas são juntadas em retângulos maiores (algoritmo guloso), e a textura usa coordenadas de mundo para não esticar.
  - **Mínimo de cristais:** o portal abre com o mínimo da fase; os extras contam para estrela.
  - **3 estrelas por fase:** concluir, pegar todos os cristais e terminar abaixo do tempo-meta. A tela de vitória mostra cada critério com ✔/✘, e as estrelas aparecem uma a uma.
  - **Progresso salvo** (`SaveSystem`, PlayerPrefs com prefixo `cdc.v2.`): fases liberadas, estrelas e melhor tempo por fase.
  - **Menu:** seleção de fases com cartões (nome, estrelas, melhor tempo, bloqueio), total de estrelas, versão do jogo e botão Opções.
  - **Opções** (menu e pausa): volume da música e dos efeitos, tela cheia, resolução, qualidade gráfica e "Apagar progresso" (pede confirmação com um segundo clique).
  - **Pausa:** novos botões Reiniciar fase e Opções.
  - **`Balance.cs`:** todos os números do jogo num arquivo só. **`GameEvents.cs`:** eventos globais (cristal coletado, portal liberado, dano, inimigo alertou, fim de fase).
  - **Placas de dica (`?`)** mostram um texto no HUD quando o jogador se aproxima.
  - O espinho agora ocupa uma célula (2 m), e espinhos vizinhos sobem em "onda".
  - Duas fases provisórias: a arena antiga convertida (Level01) e uma fase pequena de teste (Level02). Os mapas definitivos ficam para a Fase 4.
- **Por quê:** fases em texto permitem criar e ajustar fases rápido, sem mexer em cenas à mão (regra do projeto). O progresso e as estrelas dão vontade de repetir as fases (pilar 3 do plano).
- **Problemas encontrados:**
  - Compilar não garante que o jogo funciona: erros como referência nula só aparecem jogando, e o aluno não pode testar tudo a cada mudança.
  - A regra "não vencer com o jogo pausado" só existia no `Portal`; outro código que chamasse `Win()` durante a pausa quebraria a regra.
  - O limite fixo da arena antiga (±19 m) no inimigo não serve para fases de tamanhos diferentes.
- **Como foram resolvidos:**
  - **Teste automático** (`SmokeTest.cs` + `tools/unity.ps1 smoke`): roda o `.exe` real sem janela, percorre todas as fases (pausa, coleta, vitória, próxima fase), testa o Game Over e salva fotos das telas em `Logs/`. Só é ativado com o parâmetro `-smoketest`.
  - `GameManager.Win()` agora ignora a chamada com o jogo pausado (o teste automático confere).
  - O limite da arena foi removido: as paredes de cada fase seguram o inimigo.
- **Decisão:** Vitória e Game Over continuam como cenas separadas (só ganharam "Próxima fase"); a troca por sobreposição foi para o bloco extra.
- **Como testar:** ver a mensagem da sessão (menu → Jogar → fase 1 → vencer → Próxima fase).

## 2026-11-27 — Correção do portal e Fase 3: visual e atmosfera

- **Feedback do aluno (teste da Fase 1):**
  - O jogo ainda parece "cru" perto dos jogos dos colegas (modelos melhores, mecânicas e menus mais polidos).
  - **Bug:** depois de apertar E no portal, os inimigos ainda acertavam durante a espera pela tela de vitória.
- **Correção do bug:** quando a fase termina (`GameManager.Ended`), `Health.TakeDamage` ignora o dano e o `EnemyPatrol` para de andar. O teste automático tenta matar o jogador logo depois da vitória e falha se conseguir.
- **Decisão:** a Fase 3 (visual) foi antecipada para hoje, antes da Fase 2 (mecânicas), porque a impressão de "jogo cru" vem primeiro do visual.
- **O que mudou (tudo gerado por código, novo arquivo `ProjectBuilder.Visuals.cs`):**
  - **Paletas por fase** (azul, âmbar, roxo): luz ambiente, neblina, cor das paredes e do chão e cor dos cristais de decoração. Cada fase escolhe a sua no `.txt` (`paleta:`).
  - **Pós-processamento URP:** um perfil por paleta (pasta `PostFX`) com brilho neon (Bloom), vinheta, tonemapping ACES e ajuste de cor, mais antisserrilhado SMAA.
  - **Iluminação:** caverna escura com neblina. A luz principal é a **lanterna no capacete** do jogador (a única luz com sombra), mais uma luz fraca em volta dele.
  - **Câmera mais alta (~58°):** com isso, o jogador nunca some atrás das paredes. Substituiu as "paredes semitransparentes" do plano, que davam mais trabalho.
  - **Malhas procedurais:** cristal facetado (6 lados), aglomerados de cristais, rochas (icosfera deformada com ruído) e anel do portal (toro).
  - **Modelos novos:**
    - O jogador virou um explorador (capacete com lanterna, mochila com cristal, faixa luminosa).
    - O guardião ganhou espinhos de cristal vermelhos.
    - O portal é um anel de pedra com um campo em espiral que gira e solta faíscas.
  - **Decoração automática:** rochas nos topos das paredes, aglomerados de cristais e rochas nas bordas, e luzes coloridas em alguns aglomerados. A posição vem de um "hash" da célula, então é sempre a mesma para o mesmo mapa e não precisa de posicionamento manual.
  - **Partículas:** poeira brilhante flutuando em volta do jogador e faíscas no portal aberto.
  - **Texturas novas:** rocha com rachaduras, piso de pedras e espiral do portal (ruído Perlin).
  - **Menu** com o mesmo clima: cristais, rochas, poeira e pós-processamento.
  - **F12** salva capturas em `Capturas/` (ao lado do `.exe` no build; na raiz do projeto no editor), com aviso na tela.
  - O teste automático agora também fotografa o portal aberto e um inimigo.
- **Problemas encontrados:**
  - O modo batch falhou com "No valid Unity Editor license found" (código 198), porque o Unity Hub estava fechado.
  - Na primeira versão, as fases ficaram escuras demais (não dava para distinguir parede de chão), os cristais do menu estouravam para branco e o portal aberto virava um borrão branco.
- **Como foram resolvidos:**
  - **Licença:** com o Unity Hub aberto e logado, o batch volta a funcionar. A regra foi anotada no `CLAUDE.md`.
  - **Visual:** três rodadas de ajuste olhando as fotos do teste automático. Mais luz ambiente, chão mais escuro que o topo das paredes, lanterna mirando mais longe, menos emissão nos cristais e um material próprio para o campo do portal (espiral com emissão moderada); a base do portal deixou de acender.
- **Como testar:** abrir o Unity, rodar **Coletor de Cristais → Construir Projeto Completo** e jogar as duas fases (paletas azul e âmbar). Conferir a lanterna, o portal abrindo e o F12.

## 2026-11-27 (tarde) — Fase 2: dash, pulso, vigia com cone de visão, portas e alavancas

- **Feedback do aluno sobre a Fase 3:** dá para ver bem onde andar, a lanterna acompanha a direção, o inimigo para ao entrar no portal e o F12 funciona. Pediu para **adiantar o cronograma**: fazer agora o que estava previsto para os dias seguintes.
- **O que mudou:**
  - **Dash (Espaço):** ~6 m em 0,2 s, custa 30 de energia, recarga de 0,8 s e invulnerável durante o movimento. Rastro de faíscas, som e tremor leve de câmera.
  - **Pulso de cristal (Q):** atordoa por 3 s os inimigos num raio de 5 m. Começa com 1 carga e ganha +1 a cada 4 cristais (máximo 3). Anel brilhante que se expande no chão; cargas no HUD (◆◇◇).
  - **Vigia refeito** (nova base `EnemyBase` para todos os inimigos):
    - Enxerga num **cone de 9 m e 60°**, desenhado no chão e cortado pelas paredes (o jogador vê exatamente o que o vigia vê).
    - Estados: patrulha → suspeita "?" (0,6 s vendo o jogador) → perseguição "!" → procura no último ponto visto → volta à rota. Muito perto (3,5 m), ele já persegue na hora.
    - **Olhos e cone mudam de cor:** verde (calmo), amarelo (desconfiado/procurando), vermelho (perseguindo), azul (atordoado).
    - Continuam valendo a carência de 2,5 s no início, o recuo depois de acertar e o "para tudo" no fim da fase.
  - **Barulho:** correr (raio de 6 m) e o dash (8 m) avisam os inimigos, e o vigia vai investigar. Andar não faz barulho. Isso dá sentido a escolher entre andar e correr.
  - **Portas e alavancas** (`D` e `K` no mapa): a n-ésima alavanca abre a n-ésima porta. Cada par tem uma cor de luz própria. A porta fechada bloqueia o jogador, os inimigos e a visão deles.
  - **HUD:** cargas do pulso, aviso "VOCÊ FOI VISTO" pulsando enquanto algum inimigo persegue e controles novos no rodapé e no menu.
  - **6 sons novos** sintetizados: dash, pulso, carga, suspeita, porta e alavanca. O construtor agora monta a lista de sons a partir do `enum Sfx` (som novo não fica de fora por esquecimento).
  - **Desempenho:** contador de FPS com **F3** (para testar em outros PCs) e teste de desempenho `.\tools\unity.ps1 perf`, que abre o jogo numa janela 1920x1080 e mede cada fase.
  - **Qualidade gráfica Alta/Média/Baixa** nas Opções (ver "problema" abaixo).
- **Por quê:** são as mecânicas [E] do plano. Elas dão ao jogador escolhas (correr ou não, quando usar o pulso, desviar do cone) e tornam a furtividade "legível", que é o pilar 2 do jogo.
- **Problemas encontrados:**
  - O seletor "Qualidade" das Opções (Fase 1) não fazia nada no build: o nível "Mobile" do template está excluído do Windows nas Project Settings, então só sobrava "PC".
  - O aluno tem um PC muito bom, então "roda liso aqui" não prova que roda em PCs comuns.
- **Como foram resolvidos:**
  - **Qualidade própria do jogo** (`GraphicsQuality`), sem mexer nas Project Settings: Alta (sombra suave, pós-processamento, antisserrilhado), Média (sombra dura, sem antisserrilhado) e Baixa (sem sombra, sem pós-processamento, sem luzes e poeira decorativas). Vale na hora, inclusive na pausa.
  - **Medição real:** no PC do aluno (RTX 5060 Ti, Ryzen 5 7600) em 1080p, cerca de **1200 FPS** na Alta (1% pior acima de 780) e 1600 na Baixa. Isso deixa muita margem: mesmo um PC 15 a 30 vezes mais fraco fica perto ou acima de 60 FPS, e a qualidade Baixa ainda ajuda. No teste de domingo, pedir às pessoas para apertar F3 e anotar o FPS.
- **Teste automático:** agora também confere o dash (gasta energia), o vigia perseguindo o jogador à sua frente, o pulso atordoando, a alavanca abrindo a porta e as qualidades Alta e Baixa.
- **Como testar:** ver a mensagem da sessão.

## 2026-11-27 (noite) — Bloco extra: lasers, cristal raro e Caçador

- **O que mudou:**
  - **Lasers** (`L L` no mapa): feixe entre dois postes que liga por 2 s e desliga por 1,6 s. Antes de ligar, pisca fininho por 0,5 s (aviso). Dano 20. O **dash atravessa sem dano** (invulnerável), o que liga as mecânicas entre si. Luz vermelha no chão e zumbido que fica mais alto perto do jogador. Lasers diferentes ficam fora de sincronia.
  - **Cristal raro** (`R`, no máximo 1 por fase): maior, dourado, com brilhinhos. Não conta para o portal nem para as estrelas. Só fica salvo se o jogador **vencer** a fase. Aparece na tela de vitória ("◆ Cristal raro encontrado!" ou a dica de que existe um escondido), nos cartões da seleção de fases e no total do menu ("Cristais raros: x / y").
  - **Caçador** (`G`): segundo tipo de inimigo, com silhueta diferente (baixo, comprido, roxo, espinhos laranja e patas).
    - Dorme na toca com "zZ" e um **círculo azul no chão** que mostra o alcance em que percebe o jogador (5 m).
    - Se o jogador entra no círculo à vista, ou faz barulho por perto (corrida, dash), acorda com "!" e um rosnado e espera meio segundo, para dar tempo de reagir.
    - Persegue rápido: empata com o jogador andando, mas correndo dá para fugir. Desiste depois de 4 s sem ver o jogador e volta a dormir. O pulso o atordoa. Dano 25.
  - 3 sons novos: cristal raro, zumbido do laser (loop sem emenda) e rosnado.
- **Por quê:** itens 1 a 3 do bloco extra, na ordem combinada. Lasers e Caçador são as novidades previstas para a fase 2 (Minas Abandonadas); o cristal raro dá vontade de explorar e repetir (pilar 3).
- **Decisões:**
  - O caçador usa um círculo (360°) em vez de cone: ele "sente" o jogador por perto, e o círculo no chão deixa isso claro, seguindo a ideia de "furtividade legível".
  - O zumbido do laser não usa som 3D do Unity: a câmera (onde fica o "ouvido") está a ~15 m do jogador, então o volume pela distância é calculado no próprio laser.
- **Problemas encontrados:**
  - O feixe do laser saiu fino e quase branco: emissão forte demais "lava" a cor no tonemapping ACES.
  - O caçador ficou avermelhado (herdou a textura do vigia) e se confundia com ele.
  - No teste automático apareceu "7/6 cristais" (o teste soma os cristais direto e depois o jogador encosta num cristal de verdade).
- **Como foram resolvidos:** feixe mais grosso com emissão menor e vermelho mais puro; caçador roxo com textura de rocha; o `GameManager` nunca passa do total de cristais da fase.
- **Teste automático:** agora confere que o laser ligado causa dano, que o caçador começa dormindo e acorda com o jogador por perto, e que o cristal raro é coletado e fica salvo depois da vitória.

## 2026-11-27 (noite) — Fase 4: as três fases definitivas

- **O que mudou:** as fases provisórias foram substituídas pelas definitivas, uma paleta por fase e dificuldade crescente (cada fase traz no máximo 2 novidades).
  - **1. Galeria de Entrada** (azul, 28x15): tutorial embutido em 6 placas, na ordem em que o jogador encontra cada coisa (andar e coletar; o cone dos vigias; correr faz barulho; dash nos espinhos; alavanca e porta; pulso). 2 vigias, 1 porta, uma coluna de espinhos separando a alavanca, 8 cristais (mínimo 6). O cristal raro fica num canto atrás de espinhos.
  - **2. Minas Abandonadas** (âmbar, 32x22): novidades caçador e laser. Corredor com laser → salão com um caçador dormindo perto de cristais → galeria com 3 lasers fora de sincronia (onde fica a alavanca da porta do portal) → caverna com 2 vigias, pilares e outro caçador → sala do portal. Caminho opcional: uma alavanca no salão do caçador abre a sala do cristal raro. 12 cristais (mínimo 9).
  - **3. Coração de Cristal** (roxo, 34x24): junta tudo (5 vigias, 2 caçadores, 5 lasers, espinhos e 2 portas). O portal fica na câmara central, atrás de uma porta e de um laser. A alavanca da câmara está num laboratório onde dorme um caçador. O cristal raro fica num esconderijo cuja alavanca está no canto oposto do mapa. 14 cristais (mínimo 10).
- **Como os mapas foram feitos:** um pequeno script "pintor" (fora do projeto) monta cada mapa a partir de retângulos (salas e corredores) e posições de objetos. Isso evitou erros de contagem de caracteres em mapas de 30+ colunas. O resultado é o texto normal do `LevelNN.txt`, que pode ser editado à mão.
- **Verificações novas no construtor** (`LevelParser`), que param o construtor com a linha e a coluna do problema:
  - A **rota de cada vigia** não pode atravessar parede nem porta (ele anda em linha reta).
  - **A fase precisa poder ser concluída andando:** o construtor "caminha" a partir do início, abrindo cada porta só quando a alavanca dela é alcançada, e confere que o portal, todos os cristais, o cristal raro e as alavancas são alcançáveis.
  - Ambas foram testadas com uma fase quebrada de propósito (vigia atravessando parede; cristal emparedado) e acusaram o erro corretamente.
- **Decisões:**
  - A fase 3 ficou sem sentinelas e sem a fuga final (núcleo). São os itens 5 e 6 do bloco extra e entram se sobrar tempo, com o aluno de acordo em priorizar as fases.
  - Os **tempos-meta** (90, 120 e 170 s) são estimativas pelo tamanho do caminho: andando a 5 m/s, mais o tempo esperando vigias e lasers. Serão ajustados na rodada de balanceamento, com o tempo real de uma partida boa + ~20%.
- **Teste automático:** percorre as 3 fases (laser, vigia, pulso, 2 alavancas por fase, caçador, cristal raro salvo) e libera tudo no fim (9 estrelas).

## 2026-11-29 — Mudança de direção: Modo Sobrevivência ("survivors-like")

- **Pedido do aluno:** jogando, ele sentiu que a ideia de um jogo de sobrevivência contra hordas (gênero "survivors-like") "já estava praticamente lá": inimigos, cristais que podem virar experiência e uma movimentação boa (dash).
- **Conversa antes de decidir:** o Claude recomendou não trocar na véspera da entrega (prazo 30/11), por três motivos:
  - O coração do gênero ainda não existia: inimigos sem vida (o pulso só atordoava), armas automáticas, subir de nível com escolhas e hordas com centenas de inimigos.
  - Os inimigos de furtividade foram feitos para uns 5 por fase. Cada um tem visão com raycast, cone desenhado no chão e colisão com as paredes, o que é pesado demais para centenas.
  - O DGD e o Post Mortem precisariam descrever um jogo novo.
  O aluno decidiu seguir ("vai ser um grande diferencial na entrega").
- **Decisões do aluno:**
  - As 3 fases de furtividade ficam como segundo modo ("Modo Exploração").
  - Uma arena de ~10 minutos, em vez de 3 arenas curtas.
- **Como o risco foi controlado:** tudo foi feito **ao lado** do jogo existente (cena, scripts e parte do construtor novos). As regras das fases não mudaram, e o teste automático continuou passando nas 3 fases a cada rodada.
- **O que mudou:**
  - **Arena "Caverna da Horda"** (`Levels/Arena01.txt`, 80 x 68 m, paleta roxa): mesmo formato de texto das fases, com `modo = sobrevivencia`, `duracao`, `meta_abates` e `meta_nivel`. O construtor confere que todo o chão está ligado ao início.
  - **Loop:** sobreviver 10 minutos; o portal abre (com 2 chefes); chegar nele no meio da horda e apertar E. Uma seta no chão aponta o portal.
  - **Horda** (`SurvivalDirector`): inimigos nascem fora da tela, cada vez mais rápido. Ficam +15% mais fortes por minuto e os tipos novos entram com o tempo:
    - Rastejante: desde o início.
    - Corredor: a partir de ~1:15.
    - Brutamontes: a partir de ~2:50.
    - Guardião (chefe): aos 5:00.
    A cada minuto há um "cerco", um anel de inimigos em volta do jogador.
  - **Gerenciador único da horda** (`Horde`), a peça técnica principal:
    - Um só laço move todos os inimigos.
    - Cada inimigo é afastado dos vizinhos ("separação"), para a horda se espalhar em vez de virar uma pilha. Os vizinhos são achados por uma grade espacial.
    - As paredes vêm de um mapa de células gerado do `.txt`: nada de física ou raycast por inimigo.
    - Inimigos mortos e cristais coletados são desligados e reaproveitados (pool).
  - **Armas automáticas** (`PlayerWeapons`), cada uma com 5 níveis:
    - Estilhaço de Cristal (arma inicial): atira no inimigo mais próximo.
    - Órbita de Cristais: cristais girando em volta do jogador.
    - Onda de Choque: um anel que fere e empurra.
    - Raio de Cristal: atravessa todos os inimigos numa linha.
  - **Melhorias passivas**: Vigor (vida), Botas Leves (velocidade), Ímã (alcance dos cristais), Força (dano) e Ritmo (velocidade das armas).
  - **Experiência e níveis:** inimigos derrotados deixam cristais (ciano; dourado nos maiores), que voam até o jogador quando ele chega perto. Ao subir de nível, o jogo para e aparecem 3 cartões sorteados (`Upgrades`, `LevelUpPanel`), escolhidos com o mouse ou com 1, 2 e 3.
  - **Pulso (Q) na arena:** também fere e empurra (uma "bomba" para sair de um cerco). Ganha +1 carga a cada nível.
  - **HUD:**
    - Barra de experiência no topo, com o nível.
    - Abates no lugar dos cristais.
    - Armas atuais no rodapé.
    - Barra de vida do Guardião.
  - **Resultados:**
    - Vitória e Game Over mostram tempo, abates, nível e as metas das estrelas: ★ escapar, ★ 1500 abates, ★ nível 25.
    - Recordes da arena salvos mesmo na derrota (`SaveSystem.RecordArena`) e mostrados no menu.
  - **Menu:** "JOGAR" abre a arena; o botão novo "MODO EXPLORAÇÃO" abre a seleção das 3 fases. O texto do menu explica os dois modos.
  - **Sons:** 7 sons novos sintetizados (tiro, acerto, morte, cristal, nível, onda, raio). `AudioManager.PlayLimited` impede o mesmo som de tocar várias vezes no mesmo instante; sem isso, 30 inimigos morrendo juntos viram um chiado.
- **Problemas encontrados:**
  - Licença: o modo batch falhou com o Unity Hub fechado (código 198, já conhecido). Resolvido com o aluno abrindo o Hub.
  - O teste automático "falhou" mesmo terminando sem erros: o `tools/unity.ps1` só analisava as 60 primeiras linhas do relatório, e com a arena a linha "FIM" ficou de fora.
  - Nas fotos da primeira versão:
    - Os tiros e os cristais de experiência tinham a mesma cor (ciano), e não dava para distinguir ataque de recompensa.
    - O Raio virava 4 faixas brancas largas (emissão forte demais com o bloom).
    - Inimigos grandes piscando ao levar dano viravam manchas brancas.
    - A arena estava escura demais para ver a horda chegar.
  - Quando o portal abria, o objetivo continuava mostrando "abre em 00:00", porque o texto só era refeito quando o segundo mudava.
  - Risco de lógica: armas que matam inimigos dentro de um laço sobre a lista de inimigos vivos. Quem morre sai da lista, e isso pode pular inimigos.
- **Como foram resolvidos:**
  - O script analisa o log inteiro e mostra até 150 linhas.
  - **Linguagem de cores da arena:** dourado = ataques do jogador, ciano = experiência, vermelho = inimigos.
  - O Raio ficou mais fino e com menos emissão; a piscada de dano ficou rosa-clara com pouca emissão.
  - Na arena, a luz ambiente é 60% maior, a neblina 40% menor e a luz em volta do jogador vai mais longe. Nas fases de furtividade o escuro continua, porque lá ele faz parte do clima.
  - O objetivo é refeito na hora em que o portal abre.
  - Os laços que podem matar percorrem a lista de trás para frente: a remoção leva o último da lista para o lugar do morto, e esse último já foi visitado.
- **Testes:**
  - **Teste automático** (`SmokeTest`), parte nova da arena:
    - A horda nasce sozinha e encostar num inimigo machuca.
    - O Estilhaço derrota inimigos e os cristais dão experiência.
    - Subir de nível para o jogo, e abrir e fechar a pausa por cima da escolha não solta o tempo.
    - `Win()` é ignorado durante a escolha.
    - 23 escolhas seguidas levam todas as armas ao nível 5, e 150 inimigos com tudo ligado não geram erro.
    - O pulso fere a horda; o portal abre no fim do tempo, com chefes.
    - A vitória e a derrota registram o recorde.
  - **Robô de balanceamento** (`BalanceTest`, `tools/unity.ps1 balance`): joga 3 partidas aceleradas (5x) como um iniciante cuidadoso. Ele foge dos inimigos, contorna pedras, usa dash e pulso quando cercado, pega cristais quando está seguro e prefere armas novas. Anota nível, abates, vida e inimigos vivos minuto a minuto. As partidas simuladas não gravam recordes.
- **Como testar:** abrir o build (ou o Unity) → **JOGAR** → sobreviver o máximo possível. Conferir:
  - As escolhas de nível (mouse e teclas 1, 2, 3).
  - O cerco a cada minuto e o Guardião aos 5:00.
  - O portal aos 10:00, com a seta no chão.
  - Os recordes no menu.
  - O **MODO EXPLORAÇÃO**, que precisa continuar igual.
- **Rodadas de balanceamento com o robô** (3 partidas cada; o robô escolhe melhorias quase ao acaso, então "espalha" os níveis como um iniciante):

  | Rodada | Resultado das 3 partidas | O que mudou depois |
  |---|---|---|
  | 1ª (números iniciais) | Escapou com 3 estrelas (nível 22, 1543 abates); morreu aos 5:32; morreu aos 7:40 | Experiência mais rápida no meio da partida (curva 0,35 → 0,25 e ímã 2,6 → 3,2 m), Guardião com dano 30 → 25, metas das estrelas 1200 → 1500 abates e nível 20 → 25 (a vitória bateu as duas com folga) |
  | 2ª | Morreu aos 5:59, de novo logo depois do Guardião (bateria interrompida para corrigir a causa) | O **cerco** passou a ser sempre de rastejantes: depois de ~3 min, ele era um anel de ~27 corredores, quase tão rápidos quanto o jogador, uma armadilha quase sem saída. Arma inicial mais forte (a cada 0,8 s, dano 12) e horda crescendo um pouco mais devagar (+0,8 inimigo/s por minuto) |
  | 3ª | Escapou com 1 estrela (nível 16); morreu aos 8:21 (nível 19); morreu aos 5:20 (tudo no nível 1–2) | Mantido. A pressão forte aparece entre 6 e 8 minutos, e montagens muito espalhadas param no Guardião (5:00) |

  O robô não substitui gente jogando: ele foge muito bem (sabe onde está cada inimigo) e escolhe mal as melhorias. A próxima rodada de ajuste depende do aluno jogar a arena.
- **Desempenho** (`tools/unity.ps1 perf`, PC do aluno, 1080p): o teste agora mede também a arena no pior caso (260 inimigos em volta do jogador e todas as armas no nível máximo).
  - Fases de furtividade: ~1150 FPS, sem mudança.
  - Arena: média de 392 FPS e 1% pior de 106 FPS na qualidade Alta; 422 e 187 na Baixa.
  - A qualidade Baixa quase não muda a arena, então o limite é o processador (a lógica da horda), não a placa de vídeo. Mesmo um PC 4 a 5 vezes mais lento fica perto de 60 FPS no pior momento.

## 2026-11-29 (noite) — Teste do aluno na arena: visual da "caverna de cristal viva" e dificuldade suavizada

- **Feedback do aluno** (jogou a arena):
  - "Tudo bem balanceado", mas ele **morreu antes dos 5 minutos**: sinal de que a arena estava difícil demais.
  - A ambientação estava **escura demais e muito "simples"**: blocos retos no escuro.
- **Decisões do aluno:**
  - Direção visual "caverna de cristal viva" (continua uma caverna, mas clara e rica), entre três opções. As outras eram um vale a céu aberto e ruínas com tochas.
  - Mudar **só a arena**: nas fases de furtividade, o escuro faz parte da tensão dos cones de visão.
- **O que mudou no visual** (novo arquivo do construtor `ProjectBuilder.ArenaVisuals.cs`):
  - **Paleta "cristal"** só para a arena: luz ambiente bem maior, neblina rala, luz de cima mais forte, vinheta mais leve e pós-processamento um pouco mais claro. A paleta agora tem vinheta e exposição próprias.
  - **Formações de cristal no lugar dos blocos:**
    - As pedras do meio do mapa (paredes que não encostam na borda) viram um monte de rochas com cristais gigantes por cima: violeta, azul ou verde.
    - Cada formação tem luz colorida própria e uma "poça de luz" no chão.
    - A colisão continua sendo a mesma caixa do bloco, então a jogabilidade não mudou.
  - **Chão vivo:** veios de cristal brilhando, pedrinhas, lascas de cristal e poças de luz soltas.
  - **Paredes da borda:** o dobro de rochas e cristais, com cores sorteadas.
  - **Esporos luminosos** flutuando em volta do jogador.
  - As cores da decoração evitam as da jogabilidade: nada de ciano (experiência), dourado (ataques do jogador) ou vermelho e rosa (inimigos).
  - Tudo continua gerado por código, sem recursos de terceiros. A posição de cada enfeite vem de `CellHash`, então o mesmo mapa gera sempre a mesma decoração.
- **Problemas encontrados no visual:**
  - Os cristais grandes saíam quase brancos. A luz da formação ficava dentro deles, e o material liso fazia um reflexo branco forte.
  - Depois disso, eles ainda ficavam em tom pastel: as cores-base tinham muito "branco" misturado, e a emissão era alta.
  - Os veios do chão pareciam linhas de neon e chamavam atenção demais.
  - O teste de desempenho travou: a janela do jogo perdeu o foco, e o Unity pausa o jogo em segundo plano.
- **Como foram resolvidos** (três rodadas olhando as fotos do teste automático):
  - A luz das formações subiu para cima dos cristais, e o material ficou menos liso (0,35).
  - Cores puras (violeta 0,55/0,12/1; azul 0,12/0,35/1; verde 0,1/1/0,35), com menos emissão.
  - Os veios ficaram mais finos, mais escuros e mais raros.
  - O teste de desempenho agora roda mesmo sem foco (`Application.runInBackground`).
- **Dificuldade suavizada** (valores antigos anotados em comentário no `Balance.cs`):
  - Horda: 1,0 inimigo/s no início, +0,65/s por minuto (antes 1,2 e +0,8); limite de vivos de 40 + 18 por minuto (antes 45 + 22).
  - Inimigos: vida +12% por minuto (antes 15%). Dano ao encostar 6/8/15/22 (antes 8/10/18/25).
  - Tipos novos mais tarde: corredores aos 1:40, brutamontes aos 3:30.
  - Cercos menores: 10 + 2 por minuto.
  - O dobro de chance de kits de vida.
  - Níveis mais rápidos: 4 + 4n + 0,25n² de experiência por nível.
  - Meta de abates da estrela: 1300 (nasce menos inimigo).
- **Robô depois da suavização:** escapou com 2 estrelas (nível 22, 1325 abates); morreu aos 9:54 (nível 21); morreu aos 9:33 (nível 19). Antes, as mortes eram entre 5:20 e 8:21. Agora todas as partidas chegam perto do fim, e o último minuto continua difícil.
- **Desempenho** (pior caso: 260 inimigos e armas no máximo, PC do aluno, 1080p): Alta 314 FPS de média e 86 no 1% pior; Baixa 412 e 174. Antes do visual novo, a Alta dava 392 e 106. A qualidade Baixa desliga as luzes das formações.
- **Como testar:** JOGAR. Conferir:
  - Se a arena está clara o suficiente e se os inimigos (vermelhos) e os cristais de experiência (ciano) continuam fáceis de ver no meio da decoração.
  - Se dá para chegar mais longe que antes.
  - Que o Modo Exploração continua com o visual antigo.

## 2026-11-30 — Acabamento da interface ("perfumaria") para a apresentação

- **Feedback do aluno:** o jogo ficou "mais moderno", mas os menus continuavam simples: botões retangulares chapados e a mesma fonte em tudo.
- **O que mudou** (novo arquivo do construtor `ProjectBuilder.UIStyle.cs` + script `UIButtonFx`):
  - **Fonte nova nos títulos, botões e HUD:** Rajdhani Bold e SemiBold (Indian Type Foundry, Google Fonts). É uma fonte técnica e condensada, que combina com o clima de mina e cristais.
    - A licença **SIL Open Font License 1.1** permite usar e redistribuir em jogo publicado.
    - Registro feito em `CreditsData.cs` e `ASSETS_E_LICENCAS.md`, com a licença em `Fonts/LICENSE_Rajdhani_OFL.txt`. O build copia essa licença para o lado do `.exe`.
    - A DejaVu continua nos textos longos e em tudo que tem símbolos (★ ◆ ✔ → ◀ ▶), porque a Rajdhani não tem esses símbolos (conferido no arquivo da fonte antes de usar).
  - **Botões novos:** fundo arredondado com leve degradê, borda clara e rótulo com sombra. Ao passar o mouse, o botão cresce um pouco, a borda acende e toca um "tique" sintetizado (som novo `Hover`). Tudo usa tempo não escalado, então funciona na pausa. Cores: verde para a ação principal (JOGAR, Próxima fase), vermelho para a destrutiva (Apagar progresso), azul para o resto.
  - **Painéis:** opções, seleção de fases, créditos e pausa ficam num cartão arredondado com borda, sobre um fundo escurecido.
  - **Menu principal:** título maior com brilho, uma linha de destaque e uma sombra lateral que deixa o texto legível sobre a cena 3D.
  - **Vitória e Game Over:** brilho radial na cor da tela (verde ou vermelho) e os números num cartão.
  - **Tela de nível:** brilho dourado atrás do título. A borda de cada cartão mostra o tipo: azul = arma, dourado = melhoria, verde = cura.
  - **HUD:** barras arredondadas, textos em Rajdhani com contorno escuro (legíveis sobre o chão claro da arena) e a barra do Guardião no mesmo estilo.
  - Os sprites arredondados (retângulo, borda, brilho radial, esmaecimento) são **gerados por código** e usados em "9-slice": os cantos não esticam, só o meio. Assim um único sprite pequeno serve para botões de qualquer tamanho.
  - **LEIA-ME.txt** no build, com como jogar, controles e créditos (`docs/LEIA-ME_BUILD.txt`, copiado pelo `BatchTools`).
- **Problemas encontrados:**
  - A Rajdhani não tem os símbolos usados pelo jogo; sem cuidado, estrelas e setas sumiriam.
  - Na tela de nível, o aviso do HUD aparecia por baixo do título. No Game Over, o título encostava no cartão.
- **Como foram resolvidos:**
  - Antes de usar a fonte, o arquivo foi conferido: ela tem todos os acentos do português, mas não tem ★ ◆ ✔ → ◀ ▶. Os textos com esses símbolos continuam na DejaVu (as setas das Opções usam `SymbolLabel`).
  - Os títulos foram reposicionados e o fundo da tela de nível ficou mais escuro.
- **Teste automático:** passa em todas as telas e agora também fotografa a tela de créditos.
- **Fechamento para a entrega** (mesmo dia):
  - **Player Settings**, com a confirmação do aluno: nome "Coletor de Cristais", empresa "Fernando Guidastri", versão 1.0. São definidos por código no construtor, para ficarem registrados. Efeito colateral aceito: o progresso salvo no PC recomeça, porque o Windows guarda os dados sob o nome da empresa e do jogo.
  - **Script `tools/entrega.ps1`:** monta a pasta no formato do enunciado. Ele compacta o projeto (sem a Library) e o build, copia as capturas, confere o que falta e gera o ZIP final.
  - **Rascunhos para o aluno revisar:**
    - `docs/ESBOCO_DGD.md`: todas as seções pedidas.
    - `docs/ESBOCO_POST_MORTEM.md`: as 10 perguntas, em primeira pessoa, com trechos para ele completar.
    - `docs/ESBOCO_SLIDES.md`: 12 slides.
    - `docs/GUIA_ENTREGA_FINAL.md`: o passo a passo.
