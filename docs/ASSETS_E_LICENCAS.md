# Assets e licenças — Coletor de Cristais

Unity 6 (6000.6.11f1), template Universal 3D.

| Categoria | Recurso | Autor / criador | Fonte | Licença |
|---|---|---|---|---|
| Modelos 3D | Personagem, inimigo, cristal, kit de vida, armadilha e portal (primitivas Cube, Sphere, Capsule, Cylinder montadas por código) | Unity Technologies (primitivas); montagem: autoria própria | Recurso interno do Unity | Termos de uso do Unity |
| Texturas | Tex_Floor, Tex_Brick, Tex_Hazard, Tex_Crystal, Tex_Suit, Tex_Enemy | Autoria própria (geradas por código) | ProjectBuilder.cs | Sem recurso de terceiros |
| Materiais | 17 materiais (Mat_*) | Autoria própria | ProjectBuilder.cs | Sem recurso de terceiros (shader Lit: Unity Companion License) |
| Animações | Player_Idle/Walk/Run/Hit, Enemy_Patrol/Chase, Crystal_Spin, Portal_Pulse | Autoria própria (por código) | ProjectBuilder.cs | Sem recurso de terceiros |
| Áudios e músicas | 9 efeitos sonoros e 2 trilhas (WAV) | Autoria própria (síntese por código) | AudioSynth.cs | Sem recurso de terceiros |
| Fontes | DejaVu Sans e DejaVu Sans Bold, versão 2.37 (arquivos oficiais, sem modificação) | Bitstream, Inc. (Vera); Tavmjong Bah (glifos Arev); DejaVu Fonts Team | https://dejavu-fonts.github.io (pacote dejavu-fonts-ttf-2.37) | Bitstream Vera Fonts License e Arev Fonts License; alterações do DejaVu em domínio público (ver Assets/_Project/Fonts/LICENSE_DejaVu.txt) |
| Scripts | Scripts C# do jogo | Autoria própria, com auxílio de IA (Claude, Anthropic) | Assets/_Project/Scripts | Sem recurso de terceiros |
| Pacotes | Universal RP, Input System, UGUI | Unity Technologies | Unity Package Manager | Unity Companion License |
| Engine | Unity 6 (6000.6.11f1) | Unity Technologies | https://unity.com | Termos de uso do Unity |

## Substituições e remoções

- Removida: fonte padrão embutida do Unity (LegacyRuntime.ttf). Utilizada no lugar: DejaVu Sans e DejaVu Sans Bold (licença verificada e creditada na tela de Créditos).
- Removidos: Readme e pasta TutorialInfo do template Universal 3D (não eram usados no jogo).

## Observações

- O texto de `LICENSE_DejaVu.txt` deve acompanhar as cópias distribuídas do jogo (por exemplo, ao lado do `.exe` no build para Windows).
- Se novos recursos de terceiros forem adicionados, acrescente uma linha em `Assets/_Project/Scripts/CreditsData.cs` (tela de créditos) e nesta tabela, com autor, fonte e licença.
