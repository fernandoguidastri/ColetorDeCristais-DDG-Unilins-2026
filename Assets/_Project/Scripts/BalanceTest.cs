using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Teste de balanceamento do Modo Sobrevivência. Só roda com o parâmetro -balancetest (tools/unity.ps1 balance).
/// Um "robô" joga partidas inteiras na arena, com o jogo acelerado, e anota no log como cada uma foi:
/// minuto a minuto (nível, abates, vida, inimigos vivos) e no fim (morreu em mm:ss ou escapou pelo portal).
///
/// O robô joga como um iniciante cuidadoso: foge dos inimigos mais próximos, contorna as pedras, corre e usa
/// o dash quando é cercado, solta o pulso no meio da multidão, pega cristais quando está seguro e escolhe
/// melhorias (prefere armas novas). Não é um jogador bom: se ELE sobrevive com folga, o jogo está fácil demais;
/// se morre no começo, está difícil demais. As partidas simuladas não gravam recordes.
/// </summary>
public class BalanceTest : MonoBehaviour
{
    const int Runs = 3;
    const float Speed = 5f;   // o jogo roda 5x mais rápido

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-balancetest") < 0) return;
        GameObject go = new GameObject("BalanceTest");
        DontDestroyOnLoad(go);
        go.AddComponent<BalanceTest>();
    }

    IEnumerator Start()
    {
        Application.targetFrameRate = -1;
        QualitySettings.vSyncCount = 0;
        Time.maximumDeltaTime = 0.1f;
        GameManager.SpeedFactor = Speed;
        GameManager.DontSave = true;
        Log("início: " + Runs + " partidas, jogo " + Speed + "x mais rápido");

        for (int run = 1; run <= Runs; run++)
        {
            Random.InitState(run * 7919);
            SceneManager.LoadScene("Arena01");
            while (SceneManager.GetActiveScene().name != "Arena01") yield return null;
            yield return null;
            yield return PlayRun(run);
            while (SceneManager.GetActiveScene().name == "Arena01") yield return null;
        }

        GameManager.SpeedFactor = 1f;
        Log("FIM");
        Application.Quit(0);
    }

    IEnumerator PlayRun(int run)
    {
        GameManager gm = GameManager.Instance;
        SurvivalDirector dir = SurvivalDirector.Instance;
        Horde horde = Horde.Instance;
        PlayerController pc = gm.player;
        Health health = pc.GetComponent<Health>();
        PlayerWeapons weapons = pc.GetComponent<PlayerWeapons>();
        CrystalPulse pulse = pc.GetComponent<CrystalPulse>();
        Portal portal = FindAnyObjectByType<Portal>();
        pc.BotControlled = true;

        int nextReport = 1;
        float lastDamageTime = -99f;
        float damageTaken = 0f;
        health.Damaged += amount => { damageTaken += amount; lastDamageTime = Time.time; };

        while (!gm.Ended)
        {
            // Escolha de melhoria: prefere armas que ainda não tem; senão, sorteia.
            if (dir.levelUpPanel.IsOpen)
            {
                int pick = Random.Range(0, dir.levelUpPanel.Options.Count);
                for (int i = 0; i < dir.levelUpPanel.Options.Count; i++)
                {
                    UpgradeId id = dir.levelUpPanel.Options[i];
                    if (Upgrades.IsWeapon(id) && weapons.GetLevel(id) == 0) { pick = i; break; }
                }
                dir.levelUpPanel.Choose(pick);
                yield return null;
                continue;
            }

            Steer(pc, horde, dir, portal, gm, pulse);

            if (gm.Elapsed >= nextReport * 60f)
            {
                Log("partida " + run + " | " + GameSession.FormatTime(gm.Elapsed) + " | nível " + dir.PlayerLevel + " | abates " + dir.Kills +
                    " | vida " + Mathf.RoundToInt(health.Current) + "/" + Mathf.RoundToInt(health.MaxHealth) +
                    " | vivos " + horde.Active.Count + " | dano recebido " + Mathf.RoundToInt(damageTaken));
                nextReport++;
            }
            yield return null;
        }

        string result = GameSession.Won ? "ESCAPOU pelo portal" : "MORREU";
        Log("partida " + run + " -> " + result + " em " + GameSession.FormatTime(gm.Elapsed) + " | nível " + dir.PlayerLevel +
            " | abates " + dir.Kills + " | estrelas " + GameSession.Stars + " | " + weapons.Summary());
    }

    /// <summary>Decide para onde o robô anda neste quadro.</summary>
    static void Steer(PlayerController pc, Horde horde, SurvivalDirector dir, Portal portal, GameManager gm, CrystalPulse pulse)
    {
        Vector3 p = pc.transform.position;
        p.y = 0f;

        // Fuga: cada inimigo perto "empurra" o robô para longe (mais forte quanto mais perto).
        Vector3 flee = Vector3.zero;
        float nearest = 99f;
        int crowd = 0;
        foreach (HordeEnemy e in horde.Active)
        {
            Vector3 d = p - e.transform.position;
            d.y = 0f;
            float dist = d.magnitude - e.radius;
            if (dist < nearest) nearest = dist;
            if (dist < 5f) crowd++;
            if (dist > 9f) continue;
            flee += d.normalized / Mathf.Max(0.4f, dist * dist);
        }

        Vector3 move = flee.normalized;
        // Andar em volta (não só para trás) ajuda a não ficar preso nos cantos.
        move += new Vector3(-move.z, 0f, move.x) * 0.5f;
        // Leve atração para o centro da arena (fugir para o canto é morte certa).
        move += -p * 0.012f;

        if (dir.PortalOpen && portal != null)
        {
            // Portal aberto: vai para ele (desviando) e aperta E ao chegar.
            Vector3 to = portal.transform.position - p;
            to.y = 0f;
            move = to.normalized * 1.2f + flee.normalized * 0.8f;
            if (to.magnitude < 2.5f) gm.Win();
        }
        else if (nearest > 3.5f)
        {
            // Seguro: busca cristais de experiência por perto.
            Vector3 gem;
            if (horde.NearestGem(p, 7f, out gem)) move += (gem - p).normalized * 1.2f;
        }

        move.y = 0f;
        if (move.sqrMagnitude < 0.01f) move = Vector3.forward;
        move.Normalize();

        // Contorna paredes: se a frente está bloqueada, tenta girar a direção.
        for (int i = 0; i < 6 && !horde.IsFree(p + move * 1.6f, 0.5f); i++)
            move = Quaternion.Euler(0f, i % 2 == 0 ? 50f * (i + 1) : -50f * (i + 1), 0f) * move;

        pc.BotMove = new Vector2(move.x, move.z);
        pc.BotSprint = nearest < 3f && pc.EnergyNormalized > 0.45f;
        if (nearest < 1.4f && pc.Energy >= Balance.DashCost + 5f) pc.TryDash(move);
        if (crowd >= 14 && pulse.Charges > 0) pulse.TryPulse();
    }

    static void Log(string message) { Debug.Log("[Balance] " + message); }
}
