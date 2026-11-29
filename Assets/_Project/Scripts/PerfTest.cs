using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Teste de desempenho. Só roda com o parâmetro -perftest (tools/unity.ps1 perf), numa janela normal
/// (a placa de vídeo desenha de verdade, diferente do teste automático em modo batch).
/// Para cada fase e cada nível de qualidade: espera 2 s, mede 6 s com o V-Sync desligado e anota
/// a média de FPS e o "1% pior" (os quadros mais lentos, que causam as travadas).
/// O jogador fica invulnerável durante a medição, para a fase não terminar no meio.
/// </summary>
public class PerfTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-perftest") < 0) return;
        GameObject go = new GameObject("PerfTest");
        DontDestroyOnLoad(go);
        go.AddComponent<PerfTest>();
    }

    IEnumerator Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        Application.runInBackground = true;   // sem isso, a medição para se a janela perder o foco (alguém clicar em outro programa)
        Log("PC: " + SystemInfo.graphicsDeviceName + " | " + SystemInfo.processorType + " | " + Screen.width + "x" + Screen.height);

        int originalQuality = SaveSystem.Quality;
        string[] names = GraphicsQuality.Names;
        List<string> scenes = new List<string>();
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string n = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            if (n.StartsWith("Level") || n.StartsWith("Arena")) scenes.Add(n);
        }

        for (int q = 0; q < names.Length; q++)
        {
            SaveSystem.Quality = q;   // aplicado pelo GraphicsQuality quando a cena carrega
            foreach (string scene in scenes)
            {
                SceneManager.LoadScene(scene);
                yield return null;
                yield return null;
                GameManager gm = GameManager.Instance;
                if (gm != null && gm.player != null) gm.player.GetComponent<Health>().SetInvulnerable(9999f);
                yield return null;
                // Arena: o pior caso. Todas as armas no nível máximo e o limite de inimigos em volta do jogador.
                string label = scene;
                if (Horde.Instance != null && gm != null)
                {
                    PlayerWeapons w = gm.player.GetComponent<PlayerWeapons>();
                    for (int i = 0; i < Upgrades.Count; i++)
                        for (int k = 0; k < Balance.UpgradeMaxLevel; k++) w.Apply((UpgradeId)i);
                    Horde.Instance.FillForTest(Balance.MaxEnemies);
                    label += " (" + Horde.Instance.Active.Count + " inimigos, armas no máximo)";
                }
                yield return new WaitForSecondsRealtime(2f);

                List<float> times = new List<float>();
                float end = Time.realtimeSinceStartup + 6f;
                while (Time.realtimeSinceStartup < end)
                {
                    yield return null;
                    times.Add(Time.unscaledDeltaTime);
                }
                times.Sort();
                float sum = 0f;
                foreach (float t in times) sum += t;
                float avg = sum / times.Count;
                float p99 = times[Mathf.Clamp(Mathf.FloorToInt(times.Count * 0.99f), 0, times.Count - 1)];
                Log(label + " | qualidade " + names[q] + " | média " + Mathf.RoundToInt(1f / avg) + " FPS (" +
                    (avg * 1000f).ToString("0.0") + " ms) | 1% pior " + Mathf.RoundToInt(1f / p99) + " FPS");
            }
        }

        SaveSystem.Quality = originalQuality;
        Log("FIM");
        Application.Quit(0);
    }

    static void Log(string message) { Debug.Log("[PerfTest] " + message); }
}
