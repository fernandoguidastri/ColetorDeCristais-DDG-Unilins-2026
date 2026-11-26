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
