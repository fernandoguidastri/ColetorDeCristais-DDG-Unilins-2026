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
