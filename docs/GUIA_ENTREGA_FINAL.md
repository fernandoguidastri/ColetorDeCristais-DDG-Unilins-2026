# Guia da entrega final, passo a passo

Ordem pensada para hoje (30/11): primeiro o que depende do jogo (capturas e vídeo), depois os textos (já há rascunhos), por fim a montagem automática da pasta. Tempo total estimado: **3h30 a 4h30**.

## 0. Antes de começar (5 min)

- O jogo final já está em `Build_Windows\ColetorDeCristais.exe` (versão 1.0, testado pelo teste automático).
- **Feche o Unity** quando for gerar o ZIP do projeto (passo 7).
- Se mudar algo no jogo, gere o build de novo: `powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\unity.ps1 all` (com o Unity fechado e o Unity Hub aberto).

## 1. Testar o build como o professor vai fazer (10 min)

1. Abra `Build_Windows\ColetorDeCristais.exe`.
2. Menu → **JOGAR** → jogue um pouco → Esc (pausa) → Menu.
3. **MODO EXPLORAÇÃO** → fase 1 → colete um cristal → Esc → Menu.
4. **OPÇÕES** (volume, tela cheia) e **CRÉDITOS**.
5. Se tudo abrir e responder, está pronto para a entrega.

## 2. Capturas de tela (15 min)

- No jogo, aperte **F12**: as imagens vão para `Build_Windows\Capturas\`.
- Tire pelo menos **5**, para ter folga para o itch.io e os slides:
  1. Menu principal.
  2. Arena com muitos inimigos e a Onda de Choque.
  3. Tela de "NÍVEL X! Escolha uma melhoria".
  4. Portal aberto com a seta ou o Guardião.
  5. Uma fase do Modo Exploração com o cone do vigia.
- Se precisar, as fotos do teste automático em `Logs\smoke_*.png` também servem (resolução 1280x720).

## 3. Vídeo de gameplay, 1 a 3 min (40 min)

- **Roteiro pronto:** `docs/ROTEIRO_VIDEO.md`.
- **Gravar:** com o jogo aberto, aperte **Win + Alt + R** (Barra de Jogo do Windows) para começar e parar. O vídeo vai para `Vídeos\Capturas`.
- Grave várias partidas curtas e junte os melhores trechos. O Clipchamp, que vem no Windows, serve para cortar.
- Exporte em **MP4** com o nome `Video_Gameplay.mp4`.
- Para mostrar o portal, jogue uma partida inteira até os 10 minutos. O vídeo precisa mostrar o jogo real.

## 4. Página no itch.io (30 min)

- **Texto pronto:** `docs/ITCH_PAGINA.md`, com descrição, controles, dicas, créditos e as configurações sugeridas.
- **Passos:**
  1. itch.io → **Upload new project**.
  2. Kind = **Downloadable** e Pricing = **No payments**.
  3. Envie o **Build_Windows.zip** (gerado no passo 7, ou compacte a pasta `Build_Windows` agora) e marque **Windows**.
  4. Capa de 630x500 e as capturas.
  5. Visibility = **Public** → **Save**.
- Copie o link da página: ele vai no `Link_Itch.io.txt`.

## 5. DGD atualizado (40 min)

- **Rascunho pronto:** `docs/ESBOCO_DGD.md`, com todas as seções que o enunciado pede.
  1. Copie para o Word ou o Google Docs e revise com as suas palavras.
  2. Coloque 3 ou 4 capturas (conceito, arena, tela de nível, exploração).
  3. Exporte como **`DGD_Atualizado.pdf`**.
- **Importante:** a fonte **Rajdhani** é um recurso novo de terceiros (licença OFL). Ela já está nos créditos do DGD e do jogo. Se você entregou antes um PDF de licenças, ele está desatualizado: a tabela da seção 10 do DGD já traz tudo.

## 6. Post Mortem (40 min)

- **Rascunho pronto:** `docs/ESBOCO_POST_MORTEM.md`, que responde às 10 perguntas do enunciado.
  - Complete os trechos marcados com ✏️ com a sua opinião e os testes com outras pessoas, se houve.
  - O professor avalia a **reflexão honesta**: deixe com a sua voz.
- Exporte como **`Post_Mortem.pdf`**.
- Fontes para consulta: `docs/DIARIO_DE_DESENVOLVIMENTO.md` (tudo o que aconteceu, com datas, problemas e soluções) e `docs/FUNCIONALIDADES.md`.

## 7. Slides (40 min)

- **Roteiro pronto:** `docs/ESBOCO_SLIDES.md`, com 12 slides, a imagem de cada um e o que falar.
- Pouco texto e muitas capturas. Salve como **PDF ou PPTX**.

## 8. Montar a pasta e o ZIP final (10 min)

1. **Com o Unity fechado**, rode na pasta do projeto:
   ```
   powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\entrega.ps1
   ```
2. O script cria na **Área de Trabalho** a pasta `ENTREGA_FINAL_FERNANDO_GUIDASTRI_OLIVEIRA`, com a estrutura do enunciado, e faz sozinho:
   - `02_Projeto_Unity\Projeto_Unity.zip` (Assets, Packages e ProjectSettings, sem a Library);
   - `03_Jogo_PC\Build_Windows.zip` (a pasta do build inteira, com o `.exe`, os dados, o `LEIA-ME.txt` e as licenças);
   - a cópia das capturas (F12) para `05_Midias\Capturas`;
   - o arquivo `04_Itch.io\Link_Itch.io.txt`, para você colar o link.
3. Coloque o que é seu:
   - `01_Documentacao\DGD_Atualizado.pdf` e `Post_Mortem.pdf`;
   - `05_Midias\Video_Gameplay.mp4`;
   - os slides em `06_ Apresentação em Slides\`;
   - o link no `Link_Itch.io.txt`.
4. **Rode o script de novo.** Ele confere item por item e, se não faltar nada, cria **`ENTREGA_FINAL_FERNANDO_GUIDASTRI_OLIVEIRA.zip`** na Área de Trabalho.
5. Envie esse ZIP pelo **Classroom**.

## 9. Checklist do enunciado

- [ ] DGD atualizado (PDF)
- [ ] Post Mortem (PDF)
- [ ] Projeto Unity em ZIP (Assets, Packages, ProjectSettings; **Unity 6000.6.11f1**: informe essa versão no DGD ou num texto junto)
- [ ] Build para Windows em ZIP, testado (passo 1)
- [ ] Página no itch.io publicada e o link no `Link_Itch.io.txt`
- [ ] Vídeo de gameplay de 1 a 3 min
- [ ] Pelo menos 3 capturas de tela
- [ ] Slides (PDF ou PPTX)
- [ ] Tudo organizado e compactado (passo 8)

## Apoio do Claude na documentação

O arquivo `docs/PROMPT_DOCUMENTACAO.md` tem um prompt pronto para uma conversa nova no Claude (claude.ai), com a lista de arquivos para anexar. Ele confere os rascunhos com o enunciado, faz as perguntas pessoais de uma vez e devolve o DGD, o Post Mortem e o texto dos slides prontos para exportar.

## Para a apresentação

- Deixe o build aberto no menu antes de começar. Se a máquina da sala for fraca: **Opções → Qualidade gráfica → Baixa**.
- **F3** mostra o FPS, caso alguém pergunte sobre desempenho.
- Perguntas prováveis:
  - Por que mudou para sobrevivência na véspera?
  - Como cabem centenas de inimigos sem travar?
  - O que é "gerado por código"?
  - Como testou?
  As respostas estão no diário (29/11 e 30/11) e no rascunho do Post Mortem.
