using UnityEngine;

/// <summary>
/// Dados de uma fase, preenchidos pelo construtor a partir do arquivo Levels/LevelNN.txt.
/// O GameManager lê daqui o nome, o mínimo de cristais e o tempo-meta.
/// </summary>
public class LevelInfo : MonoBehaviour
{
    public int levelNumber = 1;          // 1, 2, 3... (ordem dos arquivos)
    public string levelName = "Fase";
    public int minCrystals = 1;          // mínimo para liberar o portal
    public int totalCrystals = 1;        // cristais comuns existentes na fase
    public float targetTime = 120f;      // tempo-meta (segundos) para a 3ª estrela
    public string palette = "azul";      // paleta de cores da fase
    public string sceneName = "Level01";
    public string nextScene = "";        // vazio na última fase
    public bool hasRare;                 // a fase tem um cristal raro escondido

    [Header("Modo Sobrevivência (só na arena)")]
    public bool survival;
    public float surviveTime = 600f;     // segundos até o portal abrir
    public int killGoal = 1000;          // estrela: abates
    public int levelGoal = 20;           // estrela: nível do jogador
}
