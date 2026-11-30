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
        s += Entrada("Personagem, guardiões, caçador, horda do Modo Sobrevivência, kit de vida, armadilhas e portal  –  Formas primitivas (Cube, Sphere, Capsule, Cylinder) do Unity, montadas por código  –  Unity Technologies (primitivas) e autoria própria (montagem)  –  unity.com  –  Licença: termos de uso do Unity");
        s += Entrada("Cristais facetados, rochas, aglomerados de cristais e anel do portal  –  Malhas procedurais geradas por código  –  Autoria própria  –  Sem recursos de terceiros");
        s += "\n";

        s += Categoria("TEXTURAS E MATERIAIS");
        s += Entrada("10 texturas (rocha, piso de pedra, cristal, traje, inimigo, espiral do portal, brilho e outras), todos os materiais e os efeitos de pós-processamento  –  Gerados por código (ruído Perlin)  –  Autoria própria  –  Sem recursos de terceiros");
        s += "\n";

        s += Categoria("ANIMAÇÕES");
        s += Entrada("Player_Idle, Player_Walk, Player_Run, Player_Hit, Enemy_Patrol, Enemy_Chase, Crystal_Spin e Portal_Pulse  –  Criadas por código (Animation Clips e Animator)  –  Autoria própria  –  Sem recursos de terceiros");
        s += "\n";

        s += Categoria("ÁUDIOS E MÚSICAS");
        s += Entrada("26 efeitos sonoros e 2 trilhas (menu e jogo)  –  Sintetizados por código (ondas senoidal, triangular, quadrada e ruído)  –  Autoria própria  –  Sem recursos de terceiros");
        s += "\n";

        s += Categoria("FONTES");
        s += Entrada("DejaVu Sans e DejaVu Sans Bold 2.37  –  Bitstream, Inc., Tavmjong Bah (glifos Arev) e DejaVu Fonts Team  –  dejavu-fonts.github.io  –  Licença: Bitstream Vera e Arev Fonts (uso e redistribuição livres)");
        s += Entrada("Rajdhani Bold e Rajdhani SemiBold (títulos, botões e HUD)  –  Indian Type Foundry  –  Google Fonts (github.com/google/fonts)  –  Licença: SIL Open Font License 1.1 (uso e redistribuição livres)");
        s += "\n";

        s += Categoria("OUTROS RECURSOS");
        s += Entrada("Unity 6 (6000.6.11f1)  –  Unity Technologies  –  unity.com  –  Licença: termos de uso do Unity");
        s += Entrada("Pacotes Universal RP, Input System e UGUI  –  Unity Technologies  –  Unity Package Manager  –  Licença: Unity Companion License");
        s += Entrada("Programação e desenvolvimento assistidos por IA  –  Claude (Anthropic)  –  claude.ai");

        return s;
    }
}
