# Post Mortem — Coletor de Cristais

> **Rascunho** em primeira pessoa, montado a partir do diário de desenvolvimento. O enunciado pede uma reflexão **honesta**: troque as frases pelas suas palavras, acrescente o que você sentiu e o que as pessoas disseram nos testes (procure os trechos marcados com ✏️), e exporte como `Post_Mortem.pdf`.

## 1. Qual era a proposta inicial?

A primeira versão (outubro) era um jogo de coleta numa arena única: coletar 10 cristais, desviar de 3 inimigos que patrulhavam e de armadilhas de espinhos, e escapar por um portal. Para a entrega final, planejei transformar o jogo em ação e furtividade, com:

- três fases;
- vigias com cone de visão;
- dash e pulso de cristal;
- visual de caverna escura.

✏️ *Confira com o DGD original e acrescente o que mais estava previsto lá.*

## 2. Qual resultado foi efetivamente alcançado?

Um jogo com **dois modos**:

- **Sobrevivência (modo principal):** um "survivors-like" numa caverna de cristal. As armas atacam sozinhas, a horda cresce a cada minuto e o jogador escolhe melhorias ao subir de nível. Depois de 10 minutos, é preciso chegar ao portal.
- **Exploração:** as três fases de furtividade planejadas, com vigias, caçadores, lasers, portas e alavancas, estrelas e cristais raros.

Tudo foi gerado por código: modelos, texturas, animações, sons e música, sem nenhum recurso externo além de duas fontes com licença livre.

## 3. Quais foram as principais dificuldades encontradas?

- **Prazo curto:** a reformulação inteira foi feita em 4 dias. Precisei priorizar o essencial e cortar ou adiar itens (NavMesh, sentinela, fuga final, gamepad).
- **O jogo parecia "cru"** perto dos jogos dos colegas.
- **Bugs:** depois de entrar no portal, os inimigos ainda acertavam o jogador. A opção de qualidade gráfica não funcionava no build.
- **Mudança de direção na véspera da entrega:** jogando, percebi que a base (movimento, dash, inimigos e cristais) servia muito bem a um jogo de sobrevivência contra hordas, e decidi transformar isso no modo principal. Era arriscado: os inimigos de furtividade não aguentariam centenas na tela, e faltavam armas, experiência e níveis.
- **Balanceamento:** na minha primeira partida na arena, morri antes dos 5 minutos.
- **Visual:**
  - A arena estava escura e "simples", só blocos.
  - Cristais e efeitos brilhantes "estouravam" para branco.
  - Os menus estavam com aparência básica.

## 4. Como os problemas foram resolvidos ou contornados?

- **Prazo:** um plano com prioridades (Essencial, Importante, Se der tempo), fases que sempre terminam com o jogo jogável, e um diário com cada decisão.
- **Visual cru:**
  - Antecipei a parte de atmosfera: paletas por fase, pós-processamento, lanterna e malhas procedurais (cristais facetados, rochas).
  - Na arena, troquei os blocos por formações de cristal com luz própria.
- **Bugs:** cada um foi corrigido e virou um passo do **teste automático**, para não voltar.
- **Mudança de direção sem quebrar o jogo:**
  - O modo novo foi feito **ao lado** do antigo. As fases de furtividade continuaram funcionando e passando no teste automático o tempo todo.
  - Para ter centenas de inimigos, criei um gerenciador único da horda: um só laço move todos, uma grade espacial evita que se amontoem, as paredes vêm de um mapa de células e os objetos são reaproveitados.
  - Resultado: mais de 300 FPS com 260 inimigos.
- **Balanceamento:**
  - Criei um **robô** que joga a arena sozinho, acelerado, e mostra em que minuto morre. Com ele, achei uma armadilha: o "cerco" de corredores era quase sem saída.
  - Depois do meu teste, suavizei a dificuldade (menos inimigos, menos dano, níveis mais rápidos).
- **Brilho estourado:** cores puras, menos emissão e materiais menos lisos, conferindo nas fotos do teste automático.
- **Menus:** botões e painéis arredondados, animação ao passar o mouse e uma fonte nova (Rajdhani, licença livre OFL) nos títulos.

## 5. Quais aspectos do projeto funcionaram bem?

- **Gerar tudo por código:** dá para recriar o projeto inteiro com um clique, as licenças ficam simples e cada mudança visual fica registrada no código.
- **Fases em arquivo de texto:** criar e ajustar fases ficou rápido, e o construtor acusa erros (fase impossível de concluir, rota de vigia atravessando parede).
- **Testes automáticos:**
  - O teste de fumaça joga o build sozinho e tira fotos das telas.
  - O robô de balanceamento joga a arena acelerado.
  - O teste de desempenho mede o FPS em 1080p.
  Assim eu sabia que o jogo funcionava sem precisar testar tudo à mão a cada mudança.
- **Linguagem visual clara:** cone de visão e "?" e "!" na furtividade; dourado, ciano e vermelho na arena.
- ✏️ *O que você mais gostou de ver pronto?*

## 6. O que poderia ter sido melhor?

- A mudança para o modo de sobrevivência veio muito tarde (na véspera), e sobrou pouco tempo para testes com outras pessoas.
- O Modo Exploração recebeu menos acabamento depois da mudança. Por exemplo, não ganhou o visual claro da arena.
- Só existe uma arena, e as armas e os inimigos poderiam ser mais variados.
- O balanceamento foi feito com o robô e com o meu teste. Faltou testar com mais jogadores.
- ✏️ *Algo que você faria diferente no seu processo?*

## 7. Quais feedbacks foram recebidos durante a Mostra de Games e nos testes posteriores?

- **Mostra de Games:** não apresentei o jogo na Mostra.
- **Meus testes:**
  - O jogo parecia "cru".
  - Os inimigos acertavam depois da vitória.
  - Na arena, morri antes dos 5 minutos.
  - A arena estava escura e simples.
  - Os menus estavam simples.
- ✏️ *Testes com outras pessoas (se houve): quem jogou, onde travou, o que disse.*

## 8. Quais melhorias foram realizadas a partir dos feedbacks?

| Feedback | Melhoria |
|---|---|
| Jogo "cru" | Atmosfera de caverna, pós-processamento, lanterna, modelos procedurais |
| Dano depois da vitória | Nada fere o jogador depois do fim da fase; os inimigos param (e o teste automático confere) |
| Morri antes dos 5 min na arena | Dificuldade suavizada; o robô passou a chegar perto do fim em todas as partidas |
| Arena escura e simples | Visual "caverna de cristal viva": paleta clara, formações de cristal com luz, veios e esporos |
| Menus simples | Botões e painéis arredondados, animações, fonte nova e telas de resultado com fundo iluminado |

## 9. O que foi aprendido durante o desenvolvimento?

- Planejar por prioridades e manter o jogo sempre jogável (cada etapa termina com algo testável).
- Geração procedural: texturas com ruído Perlin, malhas criadas por código e som sintetizado.
- Pipeline de renderização URP: bloom, tonemapping, iluminação, e como evitar que cores "estourem".
- Desempenho com muitos inimigos: um gerenciador único, grade espacial e reaproveitamento de objetos.
- Que testes automáticos e simulações (o robô) ajudam a balancear e a não quebrar o que já funcionava.
- Como trabalhar com uma IA de programação: pedir explicações, decidir e registrar cada escolha.
- ✏️ *Seu aprendizado pessoal.*

## 10. O que seria implementado ou melhorado caso houvesse mais tempo?

- Mais arenas, com visuais e inimigos diferentes (inimigos que atiram, chefes com padrões de ataque).
- Baús e power-ups no chão, e uma progressão permanente entre partidas (gastar os cristais raros em melhorias).
- Música dinâmica que acompanha a intensidade da horda.
- Suporte a gamepad.
- No Modo Exploração: o visual novo, a sentinela com alarme e a fuga final planejadas, e inimigos com NavMesh.
- Mais testes com jogadores para afinar a dificuldade.
