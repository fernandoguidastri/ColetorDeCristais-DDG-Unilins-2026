using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Dados de uma fase lidos de um arquivo Levels/LevelNN.txt (formato em Levels/LEIA-ME.md).</summary>
public class LevelData
{
    public string fileName;            // "Level01.txt"
    public string sceneName;           // "Level01"
    public string name = "Fase";
    public string palette = "azul";
    public int minCrystals = 1;
    public float targetTime = 120f;

    public string[] map;               // linhas do mapa, todas com a mesma largura
    public int Width { get { return map.Length > 0 ? map[0].Length : 0; } }
    public int Height { get { return map.Length; } }

    /// <summary>Rotas dos vigias: cada uma é uma sequência de letras de pontos de rota (a–z).</summary>
    public List<char[]> guardRoutes = new List<char[]>();
    /// <summary>Textos das placas de dica, na ordem em que os "?" aparecem no mapa.</summary>
    public List<string> hints = new List<string>();
    /// <summary>Pares de postes de laser (coluna, linha), encontrados pelo leitor.</summary>
    public List<Vector2Int[]> laserPairs = new List<Vector2Int[]>();

    public char At(int col, int row)
    {
        if (row < 0 || row >= Height || col < 0 || col >= Width) return ' ';
        return map[row][col];
    }

    public int Count(char c)
    {
        int n = 0;
        foreach (string line in map) foreach (char ch in line) if (ch == c) n++;
        return n;
    }
}

/// <summary>
/// Lê os arquivos de fase em texto. Erros de formato viram exceções com o nome do arquivo e a linha,
/// para o construtor parar e mostrar uma mensagem clara.
/// </summary>
public static class LevelParser
{
    /// <summary>Caracteres válidos no mapa (além das letras minúsculas, que são pontos de rota).</summary>
    public const string Legend = "#. PXCHS?DKLRG";

    public static List<LevelData> LoadAll(string folder)
    {
        List<LevelData> list = new List<LevelData>();
        if (!Directory.Exists(folder)) throw new System.Exception("Pasta de fases não encontrada: " + folder);

        string[] files = Directory.GetFiles(folder, "Level*.txt");
        System.Array.Sort(files, System.StringComparer.Ordinal);
        foreach (string f in files) list.Add(Parse(f));

        if (list.Count == 0) throw new System.Exception("Nenhum arquivo Level*.txt em " + folder);
        return list;
    }

    public static LevelData Parse(string path)
    {
        LevelData d = new LevelData();
        d.fileName = Path.GetFileName(path);
        d.sceneName = Path.GetFileNameWithoutExtension(path);

        string[] lines = File.ReadAllLines(path, System.Text.Encoding.UTF8);
        string section = "";
        List<string> mapLines = new List<string>();

        for (int i = 0; i < lines.Length; i++)
        {
            string raw = lines[i].TrimEnd('\r');
            string line = raw.Trim();
            int lineNo = i + 1;

            if (line.StartsWith("[") && line.EndsWith("]"))
            {
                section = line.Substring(1, line.Length - 2).Trim().ToLowerInvariant();
                continue;
            }

            if (section == "mapa")
            {
                if (line.Length == 0) continue;
                mapLines.Add(raw.TrimEnd());
                continue;
            }

            // Comentários: linha inteira ou no fim da linha ("chave = valor   // comentário").
            int comment = line.IndexOf("//");
            if (comment >= 0) line = line.Substring(0, comment).Trim();
            if (line.Length == 0) continue;

            switch (section)
            {
                case "fase": ParseProperty(d, line, lineNo); break;
                case "inimigos": ParseEnemy(d, line, lineNo); break;
                case "dicas": ParseHint(d, line); break;
                default: throw Error(d, lineNo, "texto fora de uma seção ([fase], [mapa], [inimigos] ou [dicas])");
            }
        }

        BuildMap(d, mapLines);
        Validate(d);
        return d;
    }

    static void ParseProperty(LevelData d, string line, int lineNo)
    {
        int eq = line.IndexOf('=');
        if (eq < 0) throw Error(d, lineNo, "esperado 'chave = valor'");
        string key = line.Substring(0, eq).Trim().ToLowerInvariant();
        string value = line.Substring(eq + 1).Trim();

        switch (key)
        {
            case "nome": d.name = value; break;
            case "paleta": d.palette = value.ToLowerInvariant(); break;
            case "cristais_minimos": d.minCrystals = ParseInt(d, value, lineNo); break;
            case "tempo_meta": d.targetTime = ParseInt(d, value, lineNo); break;
            default: throw Error(d, lineNo, "chave desconhecida '" + key + "'");
        }
    }

    static void ParseEnemy(LevelData d, string line, int lineNo)
    {
        int colon = line.IndexOf(':');
        if (colon < 0) throw Error(d, lineNo, "esperado 'vigia: a b c'");
        string type = line.Substring(0, colon).Trim().ToLowerInvariant();
        string[] parts = line.Substring(colon + 1).Split(new[] { ' ', ',', '\t' }, System.StringSplitOptions.RemoveEmptyEntries);

        List<char> route = new List<char>();
        foreach (string p in parts)
        {
            if (p.Length != 1 || p[0] < 'a' || p[0] > 'z') throw Error(d, lineNo, "ponto de rota inválido '" + p + "' (use letras de a a z)");
            route.Add(p[0]);
        }
        if (route.Count == 0) throw Error(d, lineNo, "rota vazia");

        switch (type)
        {
            case "vigia": d.guardRoutes.Add(route.ToArray()); break;
            default: throw Error(d, lineNo, "tipo de inimigo desconhecido '" + type + "'");
        }
    }

    static void ParseHint(LevelData d, string line)
    {
        // Aceita "? = texto" ou só "texto".
        if (line.StartsWith("?"))
        {
            line = line.Substring(1).TrimStart();
            if (line.StartsWith("=")) line = line.Substring(1).TrimStart();
        }
        d.hints.Add(line);
    }

    static void BuildMap(LevelData d, List<string> mapLines)
    {
        if (mapLines.Count == 0) throw Error(d, 0, "seção [mapa] vazia ou ausente");

        int width = 0;
        foreach (string l in mapLines) width = Mathf.Max(width, l.Length);

        d.map = new string[mapLines.Count];
        for (int r = 0; r < mapLines.Count; r++)
        {
            string l = mapLines[r].PadRight(width, ' ');   // linhas curtas: o resto vira vazio
            for (int c = 0; c < l.Length; c++)
            {
                char ch = l[c];
                bool waypoint = ch >= 'a' && ch <= 'z';
                if (!waypoint && Legend.IndexOf(ch) < 0)
                    throw Error(d, 0, "caractere desconhecido '" + ch + "' no mapa (linha " + (r + 1) + ", coluna " + (c + 1) + ")");
            }
            d.map[r] = l;
        }
    }

    static void Validate(LevelData d)
    {
        if (d.Count('P') != 1) throw Error(d, 0, "o mapa precisa de exatamente um 'P' (início do jogador)");
        if (d.Count('X') != 1) throw Error(d, 0, "o mapa precisa de exatamente um 'X' (portal)");

        int crystals = d.Count('C');
        if (crystals == 0) throw Error(d, 0, "o mapa não tem cristais 'C'");
        if (d.minCrystals < 1 || d.minCrystals > crystals)
            throw Error(d, 0, "cristais_minimos = " + d.minCrystals + ", mas o mapa tem " + crystals + " cristais");

        if (d.Count('R') > 1) throw Error(d, 0, "o mapa tem " + d.Count('R') + " cristais raros 'R' (no máximo 1 por fase)");
        PairLasers(d);

        if (d.Count('D') != d.Count('K'))
            throw Error(d, 0, "o mapa tem " + d.Count('D') + " portas 'D' e " + d.Count('K') + " alavancas 'K' (precisam ser iguais: a n-ésima K abre a n-ésima D)");

        int hintSigns = d.Count('?');
        if (hintSigns != d.hints.Count)
            throw Error(d, 0, "o mapa tem " + hintSigns + " placas '?', mas a seção [dicas] tem " + d.hints.Count + " textos");

        foreach (char[] route in d.guardRoutes)
        {
            foreach (char p in route)
            {
                int n = d.Count(p);
                if (n != 1) throw Error(d, 0, "o ponto de rota '" + p + "' aparece " + n + " vezes no mapa (precisa ser 1)");
            }
        }
    }

    /// <summary>
    /// Junta os postes 'L' em pares: cada 'L' (em ordem de leitura) procura o próximo 'L' livre
    /// à direita na mesma linha; se não houver, abaixo na mesma coluna. Parede, porta ou vazio no meio impedem.
    /// </summary>
    static void PairLasers(LevelData d)
    {
        bool[,] used = new bool[d.Width, d.Height];
        for (int r = 0; r < d.Height; r++)
        {
            for (int c = 0; c < d.Width; c++)
            {
                if (d.At(c, r) != 'L' || used[c, r]) continue;
                Vector2Int? mate = ScanForPost(d, c, r, 1, 0, used);
                if (!mate.HasValue) mate = ScanForPost(d, c, r, 0, 1, used);
                if (!mate.HasValue)
                    throw Error(d, 0, "poste de laser 'L' sem par (linha " + (r + 1) + ", coluna " + (c + 1) +
                        "): o outro 'L' precisa estar à direita na mesma linha ou abaixo na mesma coluna, sem parede no meio");
                used[c, r] = true;
                used[mate.Value.x, mate.Value.y] = true;
                d.laserPairs.Add(new[] { new Vector2Int(c, r), mate.Value });
            }
        }
    }

    static Vector2Int? ScanForPost(LevelData d, int col, int row, int dc, int dr, bool[,] used)
    {
        for (int c = col + dc, r = row + dr; c < d.Width && r < d.Height; c += dc, r += dr)
        {
            char ch = d.At(c, r);
            if (ch == '#' || ch == 'D' || ch == ' ') return null;
            if (ch == 'L') return used[c, r] ? (Vector2Int?)null : new Vector2Int(c, r);
        }
        return null;
    }

    static int ParseInt(LevelData d, string value, int lineNo)
    {
        int v;
        if (!int.TryParse(value, out v)) throw Error(d, lineNo, "número inválido '" + value + "'");
        return v;
    }

    static System.Exception Error(LevelData d, int lineNo, string message)
    {
        string where = lineNo > 0 ? d.fileName + ", linha " + lineNo : d.fileName;
        return new System.Exception("Erro na fase " + where + ": " + message);
    }
}
