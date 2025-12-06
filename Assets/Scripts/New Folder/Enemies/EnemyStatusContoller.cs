using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyStatusController : MonoBehaviour
{
    private EnemyHealth health;
    private readonly List<StatusEffect> activeEffects = new();

    void Awake()
    {
        health = GetComponent<EnemyHealth>();
    }

    public void AddEffect(StatusEffect effect)
    {
        var existing = activeEffects.Find(e => e.type == effect.type);
        if (existing != null)
        {
            existing.remainingTurns = Mathf.Max(existing.remainingTurns, effect.remainingTurns);
            existing.damagePerTurn = Mathf.Max(existing.damagePerTurn, effect.damagePerTurn);
            existing.magnitude = Mathf.Max(existing.magnitude, effect.magnitude);
        }
        else
        {
            activeEffects.Add(effect);
            Debug.Log($"[{name}] gained {effect.type} for {effect.remainingTurns} turns.");
        }
    }

    public void ProcessTurnEffects()
    {
        if (activeEffects == null || activeEffects.Count == 0)
            return;

        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            var e = activeEffects[i];

            switch (e.type)
            {
                case StatusEffectType.Poison:
                case StatusEffectType.Burn:
                    if (e.damagePerTurn > 0 && health != null && health.IsAlive())
                    {
                        var dtype = (e.type == StatusEffectType.Burn)
                            ? DamageType.Fire
                            : DamageType.Poison;

                        health.TakeDamage(e.damagePerTurn, dtype);
                        DamagePopup.Create(transform.position, e.damagePerTurn, dtype);

                        Debug.Log($"[{name}] takes {e.damagePerTurn} {e.type} damage ({dtype}). " +
                                  $"{e.remainingTurns - 1} turns left.");
                    }
                    break;

                case StatusEffectType.Stun:
                    break;
            }

            e.remainingTurns--;
            if (e.remainingTurns <= 0)
            {
                Debug.Log($"[{name}] {e.type} expired.");
                activeEffects.RemoveAt(i);
            }
        }
    }


    public bool HasEffect(StatusEffectType type) =>
        activeEffects.Exists(e => e.type == type);
}
