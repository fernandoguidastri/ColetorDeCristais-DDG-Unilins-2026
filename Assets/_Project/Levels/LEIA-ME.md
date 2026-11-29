# Fases em texto — formato

Cada fase é um arquivo `LevelNN.txt` nesta pasta (`Level01.txt`, `Level02.txt`...).
O construtor (**Coletor de Cristais → Construir Projeto Completo**) lê os arquivos **em ordem alfabética** e gera uma cena por fase com o mesmo nome (`Level01`, `Level02`...). A ordem dos arquivos é a ordem da campanha: terminar uma fase libera a seguinte.

Depois de editar um arquivo, rode o construtor de novo. Se houver erro no arquivo, o construtor para antes de apagar qualquer coisa e mostra o nome do arquivo, a linha e o problema.

## Seções

```
// Linhas que começam com // são comentários (fora do [mapa]).

[fase]
nome = Galeria de Entrada      // nome mostrado no HUD, na seleção de fases e nos resultados
paleta = azul                  // paleta de cores da fase (azul, ambar, roxo)
cristais_minimos = 6           // cristais necessários para abrir o portal
tempo_meta = 90                // segundos; terminar abaixo disso vale uma estrela

[mapa]
##########
#P..a...C#
#..##..b.#
#C.?S...X#
##########

[inimigos]
vigia: a b                     // um vigia que patrulha a → b → a ...

[dicas]
? = Texto da primeira placa    // uma linha por "?" do mapa, na ordem de leitura
```

## Legenda do mapa

Cada caractere é uma célula de **2 m x 2 m** (`Balance.CellSize`). A primeira linha do mapa é o norte da fase.

| Caractere | Significado |
|---|---|
| `#` | Parede (paredes vizinhas viram um bloco só) |
| `.` | Chão |
| espaço | Vazio (sem chão) |
| `P` | Início do jogador (exatamente 1) |
| `X` | Portal de saída (exatamente 1). Ocupa uns 4 m de largura: deixe espaço dos lados |
| `C` | Cristal comum |
| `H` | Kit de vida (+25) |
| `S` | Espinhos. Espinhos vizinhos sobem em sequência ("onda") |
| `?` | Placa de dica. O texto vem da seção `[dicas]`, na ordem de leitura (linha por linha, da esquerda para a direita) |
| `D` | Porta de metal. Fecha o corredor (bloqueia o jogador, os inimigos e a visão deles). Coloque entre duas paredes |
| `K` | Alavanca. A n-ésima `K` do mapa (ordem de leitura) abre a n-ésima `D`; as duas ganham a mesma cor de luz |
| `L` | Poste de laser. Dois `L` formam um laser: cada `L` (em ordem de leitura) se liga ao próximo `L` à direita na mesma linha ou, se não houver, abaixo na mesma coluna, sem parede/porta no meio. O feixe liga e desliga (pisca antes de ligar) |
| `R` | Cristal raro (no máximo 1 por fase). Não conta para o portal nem para as estrelas; fica salvo ao vencer e aparece na seleção de fases. Esconda-o fora do caminho principal |
| `G` | Caçador (inimigo de posição única). Dorme ali; acorda se o jogador entrar no círculo dele (5 m) ou fizer barulho por perto |
| `a`–`z` | Pontos de rota dos inimigos (cada letra aparece uma vez) |

## Inimigos

- `vigia: a b c`: patrulha os pontos em ordem e volta ao primeiro. Nasce no primeiro ponto. Enxerga num cone de 9 m (desenhado no chão), desconfia ("?"), persegue ("!"), procura onde viu o jogador e volta à rota. Também vai investigar barulho (corrida e dash).
- O caminho entre dois pontos seguidos deve ser livre de paredes (o vigia anda em linha reta e só desliza nas paredes).

## Regras conferidas pelo construtor

- Todas as linhas do mapa podem ter larguras diferentes (as curtas são completadas com vazio), mas o mais seguro é deixar o mapa retangular e cercado de `#`.
- `cristais_minimos` não pode ser maior que o número de `C`.
- O número de `?` precisa ser igual ao número de linhas em `[dicas]`.
- Cada ponto de rota usado em `[inimigos]` precisa existir exatamente uma vez no mapa.
- O número de `D` precisa ser igual ao número de `K`.
- Todo `L` precisa de par; no máximo 1 `R`.
- A rota de cada vigia (de ponto em ponto, e do último de volta ao primeiro) não pode passar por parede ou porta.
- **A fase precisa poder ser concluída andando:** a partir do `P`, com cada porta abrindo só depois que a sua alavanca foi alcançada, o portal, todos os `C`, o `R` e as alavancas precisam ser alcançáveis (espinhos e lasers contam como passáveis).

## Arenas do Modo Sobrevivência (`ArenaNN.txt`)

Arquivos `Arena*.txt` geram as cenas do Modo Sobrevivência (botão **JOGAR** do menu). Usam o mesmo formato, com estas diferenças:

```
[fase]
nome = Caverna da Horda
modo = sobrevivencia      // obrigatório nas arenas
paleta = roxo
duracao = 600             // segundos até o portal abrir
meta_abates = 1200        // estrela: derrotar este número de inimigos
meta_nivel = 20           // estrela: chegar a este nível

[mapa]
...
```

- Os inimigos **nascem sozinhos** durante a partida (fora da tela), por isso a arena não tem `[inimigos]`, `[dicas]`, vigias, caçadores, portas, alavancas, lasers nem cristal raro. Caracteres aceitos: `# . P X C H S`.
- `C` vale experiência extra (`Balance.MapCrystalXp`); `H` é kit de vida; `X` é o portal, que só abre no fim da `duracao`.
- **Todo o chão precisa estar ligado ao `P`**: um "bolsão" fechado faria inimigos nascerem onde ninguém chega. O construtor confere.
- Prefira pedras pequenas (1 ou 2 células) espalhadas: os inimigos andam em linha reta até o jogador e só deslizam nas paredes, então paredes compridas os deixam presos.
- O ritmo da horda (quantos inimigos, quando aparecem os tipos novos, chefes, cercos) fica em `Balance.cs`, seção "MODO SOBREVIVÊNCIA".
