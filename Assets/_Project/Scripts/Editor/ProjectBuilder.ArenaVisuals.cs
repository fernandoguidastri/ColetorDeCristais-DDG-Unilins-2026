using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Parte do construtor com o visual da arena do Modo Sobrevivência: a "caverna de cristal viva".
/// (Pedido do aluno em 29/11: a arena estava escura demais e "simples", só blocos.)
///
/// - As pedras internas do mapa ('#' que não encostam na borda) deixam de ser blocos e viram FORMAÇÕES
///   DE CRISTAL: um monte de rochas com cristais gigantes por cima, luz colorida própria e uma "poça de luz"
///   no chão. A colisão continua sendo uma caixa invisível do tamanho do bloco (a jogabilidade não muda).
/// - As paredes da borda ganham o dobro de rochas e cristais.
/// - O chão recebe veios de cristal brilhando, pedrinhas, lascas de cristal e poças de luz.
/// - Esporos luminosos flutuam em volta do jogador.
///
/// Cores: violeta, azul e verde. Ficam de fora o ciano (cristais de experiência), o dourado (ataques do
/// jogador) e o vermelho/rosa (inimigos), para a decoração nunca ser confundida com a jogabilidade.
/// Tudo é decorativo e estático, sem colisor (menos as formações), e as posições vêm de CellHash: o mesmo
/// mapa sempre gera a mesma decoração.
/// </summary>
public static partial class ProjectBuilder
{
    static readonly Color[] ArenaCrystalColors =
    {
        new Color(0.55f, 0.12f, 1f),    // violeta
        new Color(0.12f, 0.35f, 1f),    // azul
        new Color(0.1f, 1f, 0.35f),     // verde
    };

    static Material[] arenaCrystalMats;
    static Material[] arenaVeinMats;
    static Material[] arenaGlowMats;

    static void BuildArenaVisualAssets()
    {
        // Mancha redonda que vai sumindo nas bordas (poças de luz no chão).
        MakeTexture("Tex_Glow", 128, (x, y) =>
        {
            float dx = (x - 63.5f) / 63.5f, dy = (y - 63.5f) / 63.5f;
            float a = 1f - Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
            a = a * a * (3f - 2f * a);
            return new Color(1f, 1f, 1f, a);
        });

        int n = ArenaCrystalColors.Length;
        arenaCrystalMats = new Material[n];
        arenaVeinMats = new Material[n];
        arenaGlowMats = new Material[n];
        for (int i = 0; i < n; i++)
        {
            Color c = ArenaCrystalColors[i];
            // Cores puras e emissão moderada: brilham com o bloom sem estourar para branco nem ficar "pastel".
            // (Na 1ª versão, cor clareada + emissão 1,3 deixava os cristais grandes quase brancos.)
            // Pouco liso (0,35): com a luz da formação tão perto, um material liso fazia um reflexo branco forte.
            arenaCrystalMats[i] = MakeMat("Mat_ArenaCrystal_" + i, c * 0.35f, null, null, c * 0.7f, 0.35f);
            arenaVeinMats[i] = MakeMat("Mat_ArenaVein_" + i, c * 0.2f, null, null, c * 0.6f, 0.6f);
            Material glow = MakeTransparentMat("Mat_ArenaGlow_" + i, new Color(c.r, c.g, c.b, 0.32f));
            glow.SetTexture("_BaseMap", tex["Tex_Glow"]);
            EditorUtility.SetDirty(glow);
            arenaGlowMats[i] = glow;
        }
        MakeMat("Mat_Spore", new Color(0.75f, 1f, 0.75f), null, null, new Color(0.55f, 1f, 0.6f) * 1.1f, 0.5f);
    }

    /// <summary>Paredes que não encostam na borda do mapa (pelas próprias paredes): as "pedras" do meio da arena.</summary>
    static bool[,] InteriorWalls(LevelData d)
    {
        bool[,] border = new bool[d.Width, d.Height];
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        for (int r = 0; r < d.Height; r++)
            for (int c = 0; c < d.Width; c++)
                if (d.At(c, r) == '#' && (r == 0 || c == 0 || r == d.Height - 1 || c == d.Width - 1))
                {
                    border[c, r] = true;
                    queue.Enqueue(new Vector2Int(c, r));
                }
        while (queue.Count > 0)
        {
            Vector2Int p = queue.Dequeue();
            foreach (Vector2Int dir in new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down })
            {
                Vector2Int q = p + dir;
                if (d.At(q.x, q.y) != '#' || border[q.x, q.y]) continue;
                border[q.x, q.y] = true;
                queue.Enqueue(q);
            }
        }

        bool[,] interior = new bool[d.Width, d.Height];
        for (int r = 0; r < d.Height; r++)
            for (int c = 0; c < d.Width; c++)
                interior[c, r] = d.At(c, r) == '#' && !border[c, r];
        return interior;
    }

    /// <summary>Visual completo da arena (chamado por BuildLevelScene quando a fase é de sobrevivência).</summary>
    static void DecorateArena(LevelData d, Palette p, Transform parent, bool[,] interior)
    {
        DecorateLevel(d, p, parent, interior, 2f, arenaCrystalMats);
        BuildCrystalFormations(d, p, parent, interior);
        ScatterArenaFloor(d, p, parent);
    }

    static GameObject Decor(GameObject g, bool shadow)
    {
        g.isStatic = true;
        MeshRenderer mr = g.GetComponent<MeshRenderer>();
        if (mr != null)
        {
            mr.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            if (!shadow) mr.receiveShadows = false;
        }
        return g;
    }

    // =====================================================================
    //  FORMAÇÕES DE CRISTAL (no lugar dos blocos internos)
    // =====================================================================
    static void BuildCrystalFormations(LevelData d, Palette p, Transform parent, bool[,] interior)
    {
        Transform root = new GameObject("CrystalFormations").transform;
        root.SetParent(parent, false);
        Material rockMat = M("Mat_Wall_" + p.name);
        List<RectInt> rects = MergeCells(interior, d.Width, d.Height);

        for (int i = 0; i < rects.Count; i++)
        {
            RectInt rc = rects[i];
            int ci = (int)(CellHash(rc.x, rc.y, 7) * ArenaCrystalColors.Length) % ArenaCrystalColors.Length;
            Color color = ArenaCrystalColors[ci];
            Material crystal = arenaCrystalMats[ci];

            Vector3 a = CellToWorld(d, rc.x, rc.y), b = CellToWorld(d, rc.x + rc.width - 1, rc.y + rc.height - 1);
            Vector3 center = (a + b) * 0.5f;
            GameObject f = new GameObject("Formation_" + (i + 1));
            f.transform.SetParent(root, false);
            f.transform.position = center;
            f.isStatic = true;

            // Colisão: a mesma caixa que o bloco tinha (o jogador não atravessa; a horda usa o mapa de células).
            BoxCollider col = f.AddComponent<BoxCollider>();
            col.size = new Vector3(rc.width * Cell, Balance.WallHeight, rc.height * Cell);
            col.center = new Vector3(0f, Balance.WallHeight * 0.5f, 0f);

            // Rochas: uma grande por célula, meio enterrada, cobrindo a caixa.
            int cells = 0;
            for (int y = rc.y; y < rc.y + rc.height; y++)
            {
                for (int x = rc.x; x < rc.x + rc.width; x++)
                {
                    Vector3 local = CellToWorld(d, x, y) - center;
                    float s = 2.2f + CellHash(x, y, 11) * 0.5f;
                    float h = 3.4f + CellHash(x, y, 12) * 1.4f;
                    Decor(MeshObject("Rock", f.transform, "Mesh_Rock_" + (int)(CellHash(x, y, 13) * 3f), rockMat,
                        local + Vector3.up * 0.35f, new Vector3(s, h, s), new Vector3(0f, CellHash(x, y, 14) * 360f, 0f)), true);

                    // Cristais: um aglomerado grande na primeira célula; nas outras, cristais gigantes inclinados.
                    if (cells == 0)
                    {
                        float cs = 2.3f + CellHash(x, y, 15) * 0.7f;
                        Decor(MeshObject("Crystals", f.transform, "Mesh_Cluster_" + (int)(CellHash(x, y, 16) * 3f), crystal,
                            local + Vector3.up * 0.9f, Vector3.one * cs, new Vector3(0f, CellHash(x, y, 17) * 360f, 0f)), true);
                    }
                    else if (cells <= 3)
                    {
                        float tilt = 12f + CellHash(x, y, 18) * 18f;
                        Decor(MeshObject("BigCrystal", f.transform, "Mesh_Crystal", crystal,
                            local + Vector3.up * 1.5f, new Vector3(2.2f, 3.6f + CellHash(x, y, 19) * 1.4f, 2.2f),
                            new Vector3(tilt, CellHash(x, y, 20) * 360f, 0f)), true);
                    }
                    cells++;
                }
            }

            // Luz colorida da formação. O pai se chama "Cluster_..." para a qualidade Baixa desligá-la.
            Transform holder = new GameObject("Cluster_Formation_" + (i + 1)).transform;
            holder.SetParent(f.transform, false);
            GameObject lg = new GameObject("Glow");
            lg.transform.SetParent(holder, false);
            lg.transform.localPosition = new Vector3(0f, 4.8f, 0f);   // acima dos cristais (dentro deles, eles ficavam brancos)
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.range = 8f + Mathf.Max(rc.width, rc.height) * 1.5f;
            l.intensity = 4.5f;
            l.shadows = LightShadows.None;

            // Poça de luz no chão (continua lá mesmo na qualidade Baixa, sem as luzes).
            float pool = Mathf.Max(rc.width, rc.height) * Cell + 5f;
            Decor(Prim(PrimitiveType.Quad, "GlowPool", f.transform, new Vector3(0f, 0.04f, 0f), new Vector3(pool, pool, 1f),
                arenaGlowMats[ci], false, new Vector3(90f, 0f, 0f)), false);
        }
    }

    // =====================================================================
    //  CHÃO: VEIOS, PEDRINHAS, LASCAS E POÇAS DE LUZ
    // =====================================================================
    static void ScatterArenaFloor(LevelData d, Palette p, Transform parent)
    {
        Transform root = new GameObject("FloorDecor").transform;
        root.SetParent(parent, false);
        Material rockMat = M("Mat_Wall_" + p.name);
        Vector2Int portal = new Vector2Int(-99, -99);
        for (int r = 0; r < d.Height; r++)
            for (int c = 0; c < d.Width; c++)
                if (d.At(c, r) == 'X') portal = new Vector2Int(c, r);

        int count = 0;
        for (int r = 0; r < d.Height; r++)
        {
            for (int c = 0; c < d.Width; c++)
            {
                if (d.At(c, r) != '.') continue;
                if (Mathf.Abs(c - portal.x) <= 2 && Mathf.Abs(r - portal.y) <= 2) continue;   // área do portal limpa

                float roll = CellHash(c, r, 200);
                int ci = (int)(CellHash(c, r, 201) * ArenaCrystalColors.Length) % ArenaCrystalColors.Length;
                Vector3 pos = CellToWorld(d, c, r) + new Vector3(CellHash(c, r, 202) - 0.5f, 0f, CellHash(c, r, 203) - 0.5f) * Cell * 0.7f;
                float yaw = CellHash(c, r, 204) * 360f;
                count++;

                if (roll < 0.025f)
                {
                    // Veio de cristal: duas faixas finas e brilhantes em zigue-zague, rentes ao chão.
                    float len1 = 1.4f + CellHash(c, r, 205) * 1.8f, len2 = 1f + CellHash(c, r, 206) * 1.4f;
                    Quaternion q1 = Quaternion.Euler(0f, yaw, 0f);
                    Quaternion q2 = Quaternion.Euler(0f, yaw + (CellHash(c, r, 207) < 0.5f ? 35f : -35f), 0f);
                    Vector3 end1 = pos + q1 * Vector3.forward * len1;
                    Decor(Prim(PrimitiveType.Cube, "Vein", root, pos + q1 * Vector3.forward * (len1 * 0.5f) + Vector3.up * 0.02f,
                        new Vector3(0.09f, 0.03f, len1), arenaVeinMats[ci], false, q1.eulerAngles), false);
                    Decor(Prim(PrimitiveType.Cube, "Vein", root, end1 + q2 * Vector3.forward * (len2 * 0.5f) + Vector3.up * 0.02f,
                        new Vector3(0.07f, 0.03f, len2), arenaVeinMats[ci], false, q2.eulerAngles), false);
                }
                else if (roll < 0.085f)
                {
                    // Pedrinhas soltas.
                    int n = 1 + (int)(CellHash(c, r, 208) * 3f);
                    for (int k = 0; k < n; k++)
                    {
                        Vector3 off = new Vector3(CellHash(c, r, 210 + k) - 0.5f, 0f, CellHash(c, r, 220 + k) - 0.5f) * 1.2f;
                        float s = 0.35f + CellHash(c, r, 230 + k) * 0.45f;
                        Decor(MeshObject("Pebble", root, "Mesh_Rock_" + k % 3, rockMat, pos + off + Vector3.up * 0.06f,
                            Vector3.one * s, new Vector3(0f, yaw + k * 70f, 0f)), false);
                    }
                }
                else if (roll < 0.125f)
                {
                    // Lascas de cristal saindo do chão.
                    float s = 0.55f + CellHash(c, r, 240) * 0.4f;
                    Decor(MeshObject("Shard", root, "Mesh_Cluster_" + (int)(CellHash(c, r, 241) * 3f), arenaCrystalMats[ci],
                        pos, Vector3.one * s, new Vector3(0f, yaw, 0f)), false);
                }
                else if (roll < 0.14f)
                {
                    // Poça de luz solta, com uma lasca no meio.
                    Decor(Prim(PrimitiveType.Quad, "GlowPool", root, pos + Vector3.up * 0.03f, new Vector3(3.2f, 3.2f, 1f),
                        arenaGlowMats[ci], false, new Vector3(90f, 0f, 0f)), false);
                    Decor(MeshObject("Shard", root, "Mesh_Crystal", arenaCrystalMats[ci], pos + Vector3.up * 0.25f,
                        new Vector3(0.7f, 1.1f, 0.7f), new Vector3(20f, yaw, 0f)), false);
                }
            }
        }
    }

    /// <summary>Esporos luminosos flutuando em volta do jogador (desligados na qualidade Baixa, como a poeira).</summary>
    static void AddArenaSpores(Transform player)
    {
        ParticleSystem ps = LoopParticles("Spores", player, new Vector3(0f, 1.8f, 0f), M("Mat_Spore"));
        ParticleSystem.MainModule main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 10f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.25f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
        main.maxParticles = 300;

        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = 28f;

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(34f, 4f, 26f);

        ParticleSystem.NoiseModule noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.4f;
        noise.frequency = 0.25f;
    }
}
