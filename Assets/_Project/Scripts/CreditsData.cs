/// <summary>
/// Texto da tela de créditos, organizado por categoria no formato:
/// Nome do recurso – Autor – Fonte – Licença.
/// Para incluir um novo recurso de terceiros, basta acrescentar uma linha em Entrada(...).
/// </summary>
public static class CreditsData
{
    // >>> Escreva aqui o seu nome (ele aparece no topo da tela de créditos). <<<
    // Enquanto estiver vazio, a linha de autoria não é exibida.
    public const string Autor = "Fernando Guidastri Oliveira";

    const string TitleColor = "#66F2FF";

    static string Categoria(string nome)
    {
        return "<b><color=" + TitleColor + ">" + nome + "</color></b>\n";
    }

    static string Entrada(string texto)
    {
        return "•  " + texto + "\n";
    }

    public static string BuildText()
    {
        string s = "";

        if (!string.IsNullOrEmpty(Autor.Trim()))
        {
            s += Categoria("JOGO");
            s += Entrada("Coletor de Cristais  –  Desenvolvimento: " + Autor.Trim() + "  –  Disciplina de Desenvolvimento de Games");
            s += "\n";
        }

        s += Categoria("MODELOS 3D");
        s += Entrada("Personagem, inimigo, cristal, kit de vida, armadilha e portal  –  Formas primitivas (Cube, Sphere, Capsule, Cylinder) do Unity, montadas por código  –  Unity Technologies (primitivas) e autoria própria (montagem)  –  unity.com  –  Licença: termos de uso do Unity");
        s += "\n";

        s += Categoria("TEXTURAS E MATERIAIS");
        s += Entrada("Tex_Floor, Tex_Brick, Tex_Hazard, Tex_Crystal, Tex_Suit, Tex_Enemy e 17 materiais  –  Gerados por código (ruído Perlin)  –  Autoria própria  –  Sem recursos de terceiros");
        s += "\n";

        s += Categoria("ANIMAÇÕES");
        s += Entrada("Player_Idle, Player_Walk, Player_Run, Player_Hit, Enemy_Patrol, Enemy_Chase, Crystal_Spin e Portal_Pulse  –  Criadas por código (Animation Clips e Animator)  –  Autoria própria  –  Sem recursos de terceiros");
        s += "\n";

        s += Categoria("ÁUDIOS E MÚSICAS");
        s += Entrada("9 efeitos sonoros e 2 trilhas (menu e jogo)  –  Sintetizados por código (ondas senoidal, triangular, quadrada e ruído)  –  Autoria própria  –  Sem recursos de terceiros");
        s += "\n";

        s += Categoria("FONTES");
        s += Entrada("DejaVu Sans e DejaVu Sans Bold 2.37  –  Bitstream, Inc., Tavmjong Bah (glifos Arev) e DejaVu Fonts Team  –  dejavu-fonts.github.io  –  Licença: Bitstream Vera e Arev Fonts (uso e redistribuição livres)");
        s += "\n";

        s += Categoria("OUTROS RECURSOS");
        s += Entrada("Unity 6 (6000.6.11f1)  –  Unity Technologies  –  unity.com  –  Licença: termos de uso do Unity");
        s += Entrada("Pacotes Universal RP, Input System e UGUI  –  Unity Technologies  –  Unity Package Manager  –  Licença: Unity Companion License");
        s += Entrada("Programação e desenvolvimento assistidos por IA  –  Claude (Anthropic)  –  claude.ai");

        return s;
    }
}
