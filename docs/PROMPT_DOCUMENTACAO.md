# Prompt para o Claude: apoio na documentação da entrega final

**Como usar:**

1. Abra uma conversa nova no Claude (claude.ai).
2. **Anexe os arquivos** da lista abaixo, que estão na pasta `docs/` do projeto.
3. Cole o texto entre as linhas `---` e envie.

**Arquivos para anexar** (na ordem de importância):

1. `ENUNCIADO_ENTREGA_FINAL.md`: o que o professor pede
2. `ESBOCO_DGD.md`: rascunho do DGD
3. `ESBOCO_POST_MORTEM.md`: rascunho do Post Mortem
4. `ESBOCO_SLIDES.md`: roteiro dos slides
5. `DIARIO_DE_DESENVOLVIMENTO.md`: o que aconteceu, com datas, problemas e soluções
6. `FUNCIONALIDADES.md`: funcionalidades implementadas, modificadas e retiradas
7. `ASSETS_E_LICENCAS.md`: créditos e licenças
8. `ITCH_PAGINA.md` e `ROTEIRO_VIDEO.md`: textos da página e do vídeo
9. `GUIA_ENTREGA_FINAL.md`: passo a passo da entrega
10. Opcional: 3 a 5 capturas de tela do jogo (pasta `Capturas/`)

---

Olá, Claude! Sou o Fernando Guidastri Oliveira, aluno da disciplina de Desenvolvimento de Games. Hoje (30/11) é o dia da **entrega final** do meu jogo, **Coletor de Cristais**, e da apresentação. O jogo está pronto e testado. Preciso da sua ajuda para fechar a **documentação**, e quero que ela tenha a minha voz e seja fiel ao que eu realmente fiz.

**Contexto do jogo (resumo)**

- Jogo 3D em Unity 6 (6000.6.11f1, URP) para Windows, com tudo gerado por código: modelos, texturas, sons e música. Os únicos recursos de terceiros são duas fontes com licença livre.
- **Modo Sobrevivência** (principal): um "survivors-like" numa caverna de cristal.
  - As armas atacam sozinhas, a horda cresce a cada minuto, e os cristais dos inimigos dão experiência.
  - A cada nível, o jogador escolhe 1 entre 3 melhorias.
  - Depois de 10 minutos, o portal abre e é preciso chegar até ele.
- **Modo Exploração**: 3 fases de furtividade, com vigias com cone de visão, caçadores, lasers, portas e alavancas.
- Fiz o desenvolvimento com o apoio do Claude Code. Na véspera da entrega, mudei a ideia principal do jogo para o modo de sobrevivência. Está tudo registrado no diário.

**O que anexei**

O enunciado da entrega, rascunhos já prontos do DGD, do Post Mortem e dos slides, o diário de desenvolvimento, a tabela de funcionalidades, os créditos e licenças, os textos do itch.io e do vídeo, e o guia de entrega. Leia tudo antes de começar.

**O que preciso, nesta ordem**

1. **Conferência rápida:** compare os rascunhos com o enunciado e me diga, em uma lista curta, se falta alguma seção ou item obrigatório.
2. **Minhas respostas pessoais:** os rascunhos têm trechos marcados com ✏️, que dependem de mim (opinião, aprendizado, testes com outras pessoas). Faça **todas essas perguntas de uma vez**, numeradas e curtas, e espere as minhas respostas antes de escrever as versões finais.
3. **DGD final:** a partir do `ESBOCO_DGD.md` e das minhas respostas, monte o texto final do DGD, pronto para colar no Word ou no Google Docs e exportar em PDF.
   - Títulos claros e tabelas onde ajudar.
   - Indique com `[IMAGEM: ...]` onde colocar cada captura de tela.
4. **Post Mortem final:** a partir do `ESBOCO_POST_MORTEM.md` e das minhas respostas, em primeira pessoa e com tom honesto e reflexivo, respondendo às 10 perguntas do enunciado.
5. **Slides:** a partir do `ESBOCO_SLIDES.md`, escreva o conteúdo de cada slide (título, no máximo 3 a 4 frases curtas e a imagem sugerida), mais uma **fala de apoio** curta para cada slide, para eu ensaiar uma apresentação de uns 10 minutos.
6. **Revisão final:**
   - Revise os textos do itch.io e do roteiro do vídeo.
   - Liste **perguntas prováveis da banca**, com respostas curtas baseadas no diário. Por exemplo: por que mudei para sobrevivência na véspera, como o jogo aguenta centenas de inimigos, o que é "gerado por código", como testei.

**Regras importantes**

- **Não invente nada.** Funcionalidades, números, datas, feedbacks e resultados precisam vir dos arquivos anexados ou das minhas respostas. Se faltar uma informação, pergunte ou marque `[CONFIRMAR: ...]`.
  - **Não invente testes com outras pessoas:** só inclua os que eu contar.
  - O diário diz que **não apresentei na Mostra de Games**: mantenha isso.
- O DGD descreve o jogo **como ele ficou**, não o que foi planejado e não feito. O que foi cortado aparece só na seção de funcionalidades retiradas e no Post Mortem.
- Mantenha os **créditos e licenças** exatamente como em `ASSETS_E_LICENCAS.md`, incluindo a fonte Rajdhani (SIL Open Font License) e o uso de IA (Claude, da Anthropic).
- Escreva em **português do Brasil**, com linguagem simples e direta, sem jargão desnecessário. Eu vou defender o projeto na apresentação e preciso entender cada frase.
- Textos enxutos: o professor avalia clareza e reflexão, não quantidade de páginas.
- Entregue cada documento separado e completo (não em pedaços), para eu copiar de uma vez.

Pode começar pela etapa 1.

---

**Dicas para a conversa**

- Responda às perguntas da etapa 2 com sinceridade e do seu jeito: é isso que deixa o Post Mortem com a sua cara.
- Se o Claude oferecer criar os documentos ou os slides direto (como arquivo ou documento editável), aceite. Depois é só exportar em PDF ou PPTX.
- Antes de exportar, leia tudo uma vez com calma: você vai precisar defender cada frase na apresentação.
