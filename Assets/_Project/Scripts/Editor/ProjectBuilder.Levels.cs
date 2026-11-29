using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Parte do construtor que transforma cada arquivo Levels/LevelNN.txt numa cena jogável.
/// - Piso e paredes viram duas malhas (uma de cada) com UV em coordenadas de mundo.
///   Células vizinhas são juntadas em retângulos maiores, o que reduz objetos e colisores.
/// - Cada letra do mapa vira um objeto (jogador, cristal, espinho, portal, placa de dica...).
/// - HUD, pausa, opções e GameManager vêm de ProjectBuilder.Screens.cs.
/// - As arenas do Modo Sobrevivência (Arena*.txt) usam a mesma montagem; o que é só delas
///   (horda, armas, tela de nível) vem de ProjectBuilder.Survival.cs.
/// </summary>
public static partial class ProjectBuilder
{
    static List<LevelData> levels = new List<LevelData>();

    static float Cell { get { return Balance.CellSize; } }

    static void BuildLevelScenes()
    {
        for (int i = 0; i < levels.Count; i++)
        {
            string next = i + 1 < levels.Count ? levels[i + 1].sceneName : "";
            BuildLevelScene(levels[i], i + 1, next);
        }
    }

    /// <summary>Centro de uma célula do mapa no mundo. O mapa fica centrado na origem; a linha 0 é o norte (+Z).</summary>
    static Vector3 CellToWorld(LevelData d, int col, int row)
    {
        return new Vector3((col + 0.5f - d.Width * 0.5f) * Cell, 0f, (d.Height * 0.5f - row - 0.5f) * Cell);
    }

    static void BuildLevelScene(LevelData d, int number, string nextScene)
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Palette palette = GetPalette(d.palette);
        Camera cam = SetupEnvironment(palette.ambient, palette.fog, true);
        ApplyAtmosphere(cam, palette);   // a arena usa a paleta "cristal", bem mais clara (ver ProjectBuilder.Visuals.cs)

        // ---------- Piso, paredes e decoração ----------
        Transform geometry = new GameObject("Level").transform;
        if (d.survival)
        {
            // Arena: as pedras do meio viram formações de cristal (ProjectBuilder.ArenaVisuals.cs).
            bool[,] interior = InteriorWalls(d);
            BuildLevelGeometry(d, geometry, palette, interior);
            DecorateArena(d, palette, geometry, interior);
        }
        else
        {
            BuildLevelGeometry(d, geometry, palette);
            DecorateLevel(d, palette, geometry);
        }

        // ---------- Objetos do mapa ----------
        Transform items = new GameObject("Collectibles").transform;
        Transform traps = new GameObject("Traps").transform;
        Transform hints = new GameObject("Hints").transform;
        Dictionary<char, Vector3> waypoints = new Dictionary<char, Vector3>();
        List<Door> doors = new List<Door>();
        List<Vector3> leverCells = new List<Vector3>();
        List<Vector3> hunterCells = new List<Vector3>();
        Transform mechanisms = new GameObject("Mechanisms").transform;
        GameObject player = null;
        int crystalCount = 0, packCount = 0, trapCount = 0, hintCount = 0;
        float spikeCycle = Balance.SpikeHiddenTime + Balance.SpikeWarningTime + Balance.SpikeActiveTime;

        for (int row = 0; row < d.Height; row++)
        {
            for (int col = 0; col < d.Width; col++)
            {
                char ch = d.At(col, row);
                Vector3 pos = CellToWorld(d, col, row);

                if (ch >= 'a' && ch <= 'z') { waypoints[ch] = pos; continue; }

                switch (ch)
                {
                    case 'P':
                        player = (GameObject)PrefabUtility.InstantiatePrefab(prefabs["Player"]);
                        player.transform.position = pos;
                        break;

                    case 'C':
                        Spawn("Crystal", "Crystal_" + (++crystalCount), items, pos);
                        break;

                    case 'H':
                        Spawn("HealthPack", "HealthPack_" + (++packCount), items, pos);
                        break;

                    case 'S':
                    {
                        GameObject g = Spawn("SpikeTrap", "SpikeTrap_" + (++trapCount), traps, pos);
                        SpikeTrap st = g.GetComponent<SpikeTrap>();
                        // Espinhos vizinhos sobem em sequência (efeito "onda"), não todos juntos.
                        st.startDelay = ((col + row) * Balance.SpikeNeighborDelay) % spikeCycle;
                        PrefabUtility.RecordPrefabInstancePropertyModifications(st);
                        break;
                    }

                    case 'X':
                    {
                        GameObject portal = (GameObject)PrefabUtility.InstantiatePrefab(prefabs["Portal"]);
                        portal.transform.position = pos;
                        // O portal tem ~4 m de largura: fica de frente para o lado mais aberto.
                        bool blockedX = d.At(col - 1, row) == '#' || d.At(col + 1, row) == '#';
                        bool blockedZ = d.At(col, row - 1) == '#' || d.At(col, row + 1) == '#';
                        if (blockedX && !blockedZ) portal.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                        break;
                    }

                    case '?':
                        MakeHintSign(hints, pos, d.hints[hintCount], ++hintCount);
                        break;

                    case 'D':
                    {
                        // A porta atravessa o corredor: paredes à esquerda/direita → porta no eixo X.
                        bool wallsSideways = d.At(col - 1, row) == '#' || d.At(col + 1, row) == '#';
                        doors.Add(MakeDoor(mechanisms, pos, wallsSideways, doors.Count, doors.Count + 1));
                        break;
                    }

                    case 'K':
                        leverCells.Add(pos);
                        break;

                    case 'R':
                        Spawn("RareCrystal", "RareCrystal", items, pos);
                        break;

                    case 'G':
                        hunterCells.Add(pos);
                        break;
                }
            }
        }

        // Lasers: os pares de 'L' já vêm do leitor. Lasers diferentes ficam fora de sincronia.
        float laserCycle = Balance.LaserOnTime + Balance.LaserOffTime;
        for (int i = 0; i < d.laserPairs.Count; i++)
        {
            Vector2Int a = d.laserPairs[i][0], b = d.laserPairs[i][1];
            MakeLaser(mechanisms, CellToWorld(d, a.x, a.y), CellToWorld(d, b.x, b.y), (i * Balance.LaserPhaseStep) % laserCycle, i + 1);
        }

        // A n-ésima alavanca (ordem de leitura do mapa) abre a n-ésima porta.
        for (int i = 0; i < leverCells.Count; i++) MakeLever(mechanisms, leverCells[i], i, doors[i], i + 1);

        // ---------- Inimigos ----------
        Transform enemies = new GameObject("Enemies").transform;
        for (int i = 0; i < d.guardRoutes.Count; i++)
        {
            char[] route = d.guardRoutes[i];
            Vector3[] points = new Vector3[route.Length];
            for (int p = 0; p < route.Length; p++) points[p] = waypoints[route[p]];

            GameObject g = Spawn("Enemy", "Guard_" + (i + 1), enemies, points[0]);
            EnemyPatrol ep = g.GetComponent<EnemyPatrol>();
            ep.waypoints = points;
            PrefabUtility.RecordPrefabInstancePropertyModifications(ep);
        }
        for (int i = 0; i < hunterCells.Count; i++)
        {
            GameObject g = Spawn("Hunter", "Hunter_" + (i + 1), enemies, hunterCells[i]);
            // Dorme virado para o centro do mapa (de onde o jogador costuma vir).
            Vector3 toCenter = -hunterCells[i];
            toCenter.y = 0f;
            if (toCenter.sqrMagnitude > 0.01f) g.transform.rotation = Quaternion.LookRotation(toCenter.normalized, Vector3.up);
        }

        // ---------- Câmera ----------
        CameraFollow follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        // Na arena, a câmera fica mais alta para mostrar a horda chegando de todos os lados.
        if (d.survival)
        {
            follow.offset = new Vector3(0f, Balance.ArenaCameraHeight, -Balance.ArenaCameraBack);
            AddArenaSpores(player.transform);
        }
        cam.transform.position = player.transform.position + follow.offset;
        cam.transform.rotation = Quaternion.LookRotation(-follow.offset, Vector3.up);

        // ---------- Dados da fase + GameManager + interface ----------
        GameObject gmGo = new GameObject("GameManager");
        LevelInfo info = gmGo.AddComponent<LevelInfo>();
        info.levelNumber = number;
        info.levelName = d.name;
        info.minCrystals = d.minCrystals;
        info.totalCrystals = crystalCount;
        info.targetTime = d.targetTime;
        info.palette = d.palette;
        info.sceneName = d.sceneName;
        info.nextScene = nextScene;
        info.hasRare = d.Count('R') > 0;
        info.survival = d.survival;
        info.surviveTime = d.duration;
        info.killGoal = d.killGoal;
        info.levelGoal = d.levelGoal;

        GameManager gm = gmGo.AddComponent<GameManager>();
        gm.player = player.GetComponent<PlayerController>();
        gm.level = info;
        if (d.survival) gm.survival = SetupSurvival(d, gmGo, player);
        gm.hud = MakeGameUI(gm, d.minCrystals, crystalCount, gm.survival);

        MakeAudioManager("Music_Game", 0.28f);
        MakeFader();
        CreateEventSystem();
        EditorSceneManager.SaveScene(scene, ScenePath(d.sceneName));
    }

    static GameObject Spawn(string prefab, string name, Transform parent, Vector3 pos)
    {
        GameObject g = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[prefab]);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        return g;
    }

    /// <summary>Placa de dica: poste com painel brilhante e uma área invisível que mostra o texto no HUD.</summary>
    static void MakeHintSign(Transform parent, Vector3 pos, string text, int index)
    {
        GameObject root = new GameObject("Hint_" + index);
        root.transform.SetParent(parent, false);
        root.transform.position = pos;

        Prim(PrimitiveType.Cube, "Post", root.transform, new Vector3(0f, 0.6f, 0f), new Vector3(0.12f, 1.2f, 0.12f), M("Mat_Limb"));
        Prim(PrimitiveType.Cube, "Panel", root.transform, new Vector3(0f, 1.25f, -0.08f), new Vector3(0.8f, 0.5f, 0.06f), M("Mat_HintSign"));
        Prim(PrimitiveType.Cube, "Mark", root.transform, new Vector3(0f, 1.25f, -0.12f), new Vector3(0.1f, 0.3f, 0.02f), M("Mat_Limb"));

        BoxCollider area = root.AddComponent<BoxCollider>();
        area.isTrigger = true;
        area.size = new Vector3(Cell * 2f, 3f, Cell * 2f);
        area.center = new Vector3(0f, 1.5f, 0f);

        HintZone zone = root.AddComponent<HintZone>();
        zone.message = text;
    }

    // =====================================================================
    //  GEOMETRIA: piso e paredes em malhas únicas
    // =====================================================================
    /// <summary>Piso e paredes. excludeWalls = paredes que não entram na malha (na arena, viram formações de cristal).</summary>
    static void BuildLevelGeometry(LevelData d, Transform parent, Palette palette, bool[,] excludeWalls = null)
    {
        bool[,] floorCells = new bool[d.Width, d.Height];
        bool[,] wallCells = new bool[d.Width, d.Height];
        for (int r = 0; r < d.Height; r++)
        {
            for (int c = 0; c < d.Width; c++)
            {
                char ch = d.At(c, r);
                floorCells[c, r] = ch != ' ';   // espaço = vazio (sem piso)
                wallCells[c, r] = ch == '#' && (excludeWalls == null || !excludeWalls[c, r]);
            }
        }

        List<RectInt> floorRects = MergeCells(floorCells, d.Width, d.Height);
        List<RectInt> wallRects = MergeCells(wallCells, d.Width, d.Height);

        MakeBlockObject(d, parent, "Floor", floorRects, -1f, 0f, 3f, 3f, M("Mat_Floor_" + palette.name));
        MakeBlockObject(d, parent, "Walls", wallRects, 0f, Balance.WallHeight, 3f, 3f, M("Mat_Wall_" + palette.name));
    }

    /// <summary>
    /// Junta células marcadas em retângulos (algoritmo guloso): estende cada retângulo para a direita
    /// e depois para baixo enquanto todas as células estiverem livres.
    /// </summary>
    static List<RectInt> MergeCells(bool[,] cells, int width, int height)
    {
        bool[,] used = new bool[width, height];
        List<RectInt> rects = new List<RectInt>();

        for (int r = 0; r < height; r++)
        {
            for (int c = 0; c < width; c++)
            {
                if (!cells[c, r] || used[c, r]) continue;

                int w = 1;
                while (c + w < width && cells[c + w, r] && !used[c + w, r]) w++;

                int h = 1;
                bool canGrow = true;
                while (canGrow && r + h < height)
                {
                    for (int x = c; x < c + w; x++)
                    {
                        if (!cells[x, r + h] || used[x, r + h]) { canGrow = false; break; }
                    }
                    if (canGrow) h++;
                }

                for (int y = r; y < r + h; y++)
                    for (int x = c; x < c + w; x++)
                        used[x, y] = true;

                rects.Add(new RectInt(c, r, w, h));
            }
        }
        return rects;
    }

    /// <summary>Cria um objeto com uma malha de caixas (uma por retângulo) e um BoxCollider por caixa.</summary>
    static void MakeBlockObject(LevelData d, Transform parent, string name, List<RectInt> rects,
        float yMin, float yMax, float uvTileH, float uvTileV, Material mat)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.isStatic = true;

        List<Vector3> verts = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> tris = new List<int>();

        foreach (RectInt rc in rects)
        {
            float x0 = (rc.x - d.Width * 0.5f) * Cell;
            float x1 = (rc.x + rc.width - d.Width * 0.5f) * Cell;
            float z1 = (d.Height * 0.5f - rc.y) * Cell;                 // borda norte
            float z0 = (d.Height * 0.5f - (rc.y + rc.height)) * Cell;   // borda sul
            Vector3 min = new Vector3(x0, yMin, z0);
            Vector3 max = new Vector3(x1, yMax, z1);

            AddBox(verts, normals, uvs, tris, min, max, uvTileH, uvTileV);

            BoxCollider col = go.AddComponent<BoxCollider>();
            col.center = (min + max) * 0.5f;
            col.size = max - min;
        }

        Mesh mesh = new Mesh();
        mesh.name = d.sceneName + "_" + name;
        if (verts.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
        mesh.SetVertices(verts);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();

        string path = MeshDir + "/" + mesh.name + ".asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);

        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
    }

    /// <summary>Caixa sem a face de baixo. UV em metros (dividido pelo tamanho do "azulejo" da textura).</summary>
    static void AddBox(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> t,
        Vector3 min, Vector3 max, float tileH, float tileV)
    {
        // Topo
        AddQuad(v, n, uv, t, Vector3.up,
            new Vector3(min.x, max.y, min.z), new Vector3(min.x, max.y, max.z), new Vector3(max.x, max.y, max.z), new Vector3(max.x, max.y, min.z),
            p => new Vector2(p.x / tileH, p.z / tileH));
        // Sul (-Z) e Norte (+Z)
        AddQuad(v, n, uv, t, Vector3.back,
            new Vector3(min.x, min.y, min.z), new Vector3(min.x, max.y, min.z), new Vector3(max.x, max.y, min.z), new Vector3(max.x, min.y, min.z),
            p => new Vector2(p.x / tileH, p.y / tileV));
        AddQuad(v, n, uv, t, Vector3.forward,
            new Vector3(max.x, min.y, max.z), new Vector3(max.x, max.y, max.z), new Vector3(min.x, max.y, max.z), new Vector3(min.x, min.y, max.z),
            p => new Vector2(-p.x / tileH, p.y / tileV));
        // Oeste (-X) e Leste (+X)
        AddQuad(v, n, uv, t, Vector3.left,
            new Vector3(min.x, min.y, max.z), new Vector3(min.x, max.y, max.z), new Vector3(min.x, max.y, min.z), new Vector3(min.x, min.y, min.z),
            p => new Vector2(-p.z / tileH, p.y / tileV));
        AddQuad(v, n, uv, t, Vector3.right,
            new Vector3(max.x, min.y, min.z), new Vector3(max.x, max.y, min.z), new Vector3(max.x, max.y, max.z), new Vector3(max.x, min.y, max.z),
            p => new Vector2(p.z / tileH, p.y / tileV));
    }

    static void AddQuad(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> t, Vector3 normal,
        Vector3 a, Vector3 b, Vector3 c, Vector3 e, System.Func<Vector3, Vector2> uvOf)
    {
        int i = v.Count;
        v.Add(a); v.Add(b); v.Add(c); v.Add(e);
        for (int k = 0; k < 4; k++) n.Add(normal);
        uv.Add(uvOf(a)); uv.Add(uvOf(b)); uv.Add(uvOf(c)); uv.Add(uvOf(e));

        // No Unity, a face da frente é a que tem os vértices em sentido horário;
        // confere com a normal e inverte a ordem se precisar.
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), normal) >= 0f)
        {
            t.Add(i); t.Add(i + 1); t.Add(i + 2);
            t.Add(i); t.Add(i + 2); t.Add(i + 3);
        }
        else
        {
            t.Add(i); t.Add(i + 2); t.Add(i + 1);
            t.Add(i); t.Add(i + 3); t.Add(i + 2);
        }
    }
}
