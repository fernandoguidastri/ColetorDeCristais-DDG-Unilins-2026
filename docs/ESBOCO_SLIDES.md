# Roteiro dos slides da apresentação final

> O enunciado pede: conceito, principais mecânicas, processo de desenvolvimento, resultados, testes e melhorias, **com imagens do próprio jogo e pouco texto**. Sugestão: 12 slides, uns 10 minutos. Use as capturas da pasta `Capturas/` (F12) e as fotos `Logs/smoke_*.png`.

| # | Slide | Imagem | O que falar (texto curto no slide, o resto você fala) |
|---|---|---|---|
| 1 | **Coletor de Cristais** (título, seu nome, disciplina) | Menu principal | — |
| 2 | **Conceito** | Arena cheia de inimigos com a Onda de Choque | Explorador numa caverna de cristal; sobreviver à horda e escapar pelo portal. Dois modos: Sobrevivência (principal) e Exploração |
| 3 | **Como se joga: Sobrevivência** | Tela "NÍVEL X! Escolha uma melhoria" | Você só se move, as armas atacam sozinhas; cristais = experiência; 1 de 3 melhorias por nível; 10 min, depois o portal |
| 4 | **Armas e inimigos** | Montagem: horda + Guardião com a barra de vida | 4 armas e 5 melhorias com 5 níveis; Rastejante, Corredor, Brutamontes, Guardião; cercos a cada minuto |
| 5 | **Modo Exploração** | Vigia com o cone de visão e "!" | Furtividade legível: cone no chão, "?" e "!", barulho, caçador dormindo, lasers, portas e alavancas |
| 6 | **Tudo gerado por código** | Formações de cristal da arena + um trecho curto de código | Modelos, texturas, animações, sons e música criados por código; fases em arquivos de texto |
| 7 | **Processo** | Linha do tempo (out → 26/11 → 27/11 → 29/11 → 30/11) | Plano por prioridades; diário; Git. Fases: base → visual → mecânicas → fases → Modo Sobrevivência → acabamento |
| 8 | **A virada para a sobrevivência** | Antes (fase de furtividade escura) x depois (arena) | Percebi que a base servia a um "survivors-like"; feito ao lado do jogo antigo, sem quebrar nada |
| 9 | **Desafios técnicos** | Arena com 260 inimigos (foto do teste) | Centenas de inimigos: gerenciador único, grade espacial e reaproveitamento → mais de 300 FPS; cores que "estouravam" para branco |
| 10 | **Testes** | Fotos do teste automático lado a lado | Teste de fumaça (joga o build sozinho), robô de balanceamento (mortes aos 5:20 → todas as partidas chegando perto do fim) e teste de FPS |
| 11 | **Feedbacks e melhorias** | Antes e depois: arena escura x caverna de cristal; menu antigo x novo | "Cru" → atmosfera; morri antes dos 5 min → dificuldade suavizada; escuro e simples → caverna viva; menus simples → acabamento |
| 12 | **Resultado e próximos passos** | Tela de Vitória com estrelas | O que deu certo, o que faria diferente, o que viria com mais tempo (mais arenas, baús, gamepad, música dinâmica) |

**Dicas**

- Uma ideia por slide, com no máximo 3 a 4 linhas curtas. As explicações vão na fala.
- Se puder, deixe o jogo aberto para mostrar ao vivo uns 30 segundos de arena (ou toque um trecho do vídeo).
- Para as fotos de "antes", use as capturas antigas da pasta `Logs` ou do histórico do Git (`git log` → commits de 27/11).
