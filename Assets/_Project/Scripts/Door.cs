using UnityEngine;

/// <summary>
/// Porta de metal que bloqueia um corredor. Abre quando a alavanca ligada a ela é puxada:
/// o colisor some na hora e o painel desce para dentro do chão.
/// Fechada, ela bloqueia o jogador, os inimigos e a visão dos inimigos (é um colisor comum).
/// </summary>
public class Door : MonoBehaviour
{
    public Transform panel;      // parte visual que desce
    public Collider blocker;

    public bool IsOpen { get; private set; }

    float t;

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        if (blocker != null) blocker.enabled = false;
        AudioManager.Play(Sfx.Door);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.4f, 0.06f);
    }

    void Update()
    {
        if (!IsOpen || t >= 1f || panel == null) return;
        t = Mathf.Min(1f, t + Time.deltaTime / Balance.DoorOpenTime);
        float k = t * t * (3f - 2f * t);   // suave no começo e no fim
        panel.localPosition = new Vector3(0f, -k * (Balance.WallHeight + 0.1f), 0f);
        if (t >= 1f) panel.gameObject.SetActive(false);
    }
}
