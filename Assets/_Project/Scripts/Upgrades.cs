using System.Collections.Generic;
using UnityEngine;

/// <summary>Armas e melhorias que podem ser escolhidas ao subir de nível (Modo Sobrevivência).</summary>
public enum UpgradeId
{
    // Armas (atacam sozinhas)
    Shard,      // Estilhaço de Cristal
    Orbit,      // Órbita de Cristais
    Nova,       // Onda de Choque
    Beam,       // Raio de Cristal
    // Melhorias passivas
    Vigor,      // + vida máxima
    Boots,      // + velocidade
    Magnet,     // + alcance para puxar cristais
    Power,      // + dano
    Haste,      // armas mais rápidas
    // Opção de reserva quando tudo já está no nível máximo
    Heal
}

/// <summary>
/// Catálogo das melhorias: nome, descrição de cada nível e sorteio das 3 opções da tela de nível.
/// Os números de cada efeito ficam em Balance; a aplicação fica em PlayerWeapons.
/// </summary>
public static class Upgrades
{
    /// <summary>Quantidade de melhorias com nível (sem contar a Cura).</summary>
    public const int Count = 9;

    public static bool IsWeapon(UpgradeId id) { return id <= UpgradeId.Beam; }

    public static string Name(UpgradeId id)
    {
        switch (id)
        {
            case UpgradeId.Shard: return "Estilhaço de Cristal";
            case UpgradeId.Orbit: return "Órbita de Cristais";
            case UpgradeId.Nova: return "Onda de Choque";
            case UpgradeId.Beam: return "Raio de Cristal";
            case UpgradeId.Vigor: return "Vigor";
            case UpgradeId.Boots: return "Botas Leves";
            case UpgradeId.Magnet: return "Ímã";
            case UpgradeId.Power: return "Força";
            case UpgradeId.Haste: return "Ritmo";
            default: return "Cura";
        }
    }

    /// <summary>Nome curto para a lista de armas e melhorias no HUD.</summary>
    public static string ShortName(UpgradeId id)
    {
        switch (id)
        {
            case UpgradeId.Shard: return "Estilhaço";
            case UpgradeId.Orbit: return "Órbita";
            case UpgradeId.Nova: return "Onda";
            case UpgradeId.Beam: return "Raio";
            case UpgradeId.Boots: return "Botas";
            default: return Name(id);
        }
    }

    /// <summary>O que a melhoria faz no nível indicado (1 = recém-adquirida).</summary>
    public static string Describe(UpgradeId id, int level)
    {
        switch (id)
        {
            case UpgradeId.Shard:
                switch (level)
                {
                    case 1: return "Atira um estilhaço no inimigo mais próximo.";
                    case 2: return "+1 estilhaço por disparo.";
                    case 3: return "+50% de dano.";
                    case 4: return "+1 estilhaço e dispara 20% mais rápido.";
                    default: return "Atravessa até 3 inimigos e +50% de dano.";
                }
            case UpgradeId.Orbit:
                switch (level)
                {
                    case 1: return "2 cristais giram em volta de você e ferem quem encostar.";
                    case 2: return "+1 cristal girando.";
                    case 3: return "+50% de dano.";
                    case 4: return "+1 cristal e giro mais rápido.";
                    default: return "+1 cristal e órbita maior.";
                }
            case UpgradeId.Nova:
                switch (level)
                {
                    case 1: return "A cada 3 s, uma onda fere e empurra os inimigos por perto.";
                    case 2: return "Onda 25% maior.";
                    case 3: return "+60% de dano.";
                    case 4: return "Dispara 25% mais rápido.";
                    default: return "Onda 25% maior e +60% de dano.";
                }
            case UpgradeId.Beam:
                switch (level)
                {
                    case 1: return "Um raio à sua frente atravessa todos os inimigos.";
                    case 2: return "+50% de dano.";
                    case 3: return "Também dispara para trás.";
                    case 4: return "Dispara 25% mais rápido.";
                    default: return "Dispara nas 4 direções e +50% de dano.";
                }
            case UpgradeId.Vigor: return "+" + Mathf.RoundToInt(Balance.VigorHealth) + " de vida máxima (e recupera " + Mathf.RoundToInt(Balance.VigorHealth) + ").";
            case UpgradeId.Boots: return "+" + Mathf.RoundToInt(Balance.BootsSpeed * 100f) + "% de velocidade.";
            case UpgradeId.Magnet: return "Puxa cristais de " + Mathf.RoundToInt(Balance.MagnetBonus * 100f) + "% mais longe.";
            case UpgradeId.Power: return "+" + Mathf.RoundToInt(Balance.PowerBonus * 100f) + "% de dano em todas as armas.";
            case UpgradeId.Haste: return "Todas as armas disparam " + Mathf.RoundToInt(Balance.HasteBonus * 100f) + "% mais rápido.";
            default: return "Recupera " + Mathf.RoundToInt(Balance.HealOptionAmount) + " de vida.";
        }
    }

    /// <summary>
    /// Sorteia até "count" opções diferentes entre as que ainda não estão no nível máximo.
    /// Se faltar opção (tudo no máximo), completa com a Cura.
    /// </summary>
    public static List<UpgradeId> Roll(PlayerWeapons weapons, int count)
    {
        List<UpgradeId> candidates = new List<UpgradeId>();
        for (int i = 0; i < Count; i++)
        {
            UpgradeId id = (UpgradeId)i;
            if (weapons.GetLevel(id) < Balance.UpgradeMaxLevel) candidates.Add(id);
        }

        List<UpgradeId> result = new List<UpgradeId>();
        while (result.Count < count && candidates.Count > 0)
        {
            int k = Random.Range(0, candidates.Count);
            result.Add(candidates[k]);
            candidates.RemoveAt(k);
        }
        if (result.Count < count) result.Add(UpgradeId.Heal);
        return result;
    }
}
