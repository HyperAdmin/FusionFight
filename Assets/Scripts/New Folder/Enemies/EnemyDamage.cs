using UnityEngine;

public enum DamageType
{
    Physical,
    Fire,
    Poison,
    Electric
}


public class EnemyDamage : MonoBehaviour
{
    [Header("Base Stats")]
    public int damage = 15;
    public DamageType damageType = DamageType.Physical;
    public EnemyHealth EH;

    [Header("Status Effect Chance")]
    [Range(0f, 1f)] public float statusChance = 0.25f;

    public void TakeTurnAttack(Player player)
    {
        if (player == null || !EH.IsAlive())
            return;

        if (player.evasionChance > 0f && Random.value < player.evasionChance)
        {
            Debug.Log($"{gameObject.name}'s attack missed due to evasion!");
            return;
        }

        player.TakeDamage(damage, damageType);
        Debug.Log($"{gameObject.name} dealt {damage} {damageType} damage to the player.");

        TryApplyStatusEffect(player);
    }

    private void TryApplyStatusEffect(Player player)
    {
        if (Random.value > statusChance)
            return;

        switch (damageType)
        {
            case DamageType.Fire:
                player.ApplyBurn(5, 3);
                Debug.Log($"{gameObject.name} inflicted Burn!");
                break;

            case DamageType.Poison:
                player.ApplyPoison(3, 4);
                Debug.Log($"{gameObject.name} inflicted Poison!");
                break;

            case DamageType.Electric:
                player.ApplyStun(1f); // ⚡ 1 turn stun
                Debug.Log($"{gameObject.name} inflicted Stun!");
                break;

            default:
                break;
        }
    }
}
