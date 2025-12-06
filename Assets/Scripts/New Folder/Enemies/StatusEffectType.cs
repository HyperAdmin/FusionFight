using UnityEngine;

public enum StatusEffectType
{
    Burn,
    Poison,
    Slow,
    Stun,
    Weak
}

[System.Serializable]
public class StatusEffect
{
    public StatusEffectType type;
    public int damagePerTurn;
    public float magnitude;
    public int remainingTurns;

    public StatusEffect(StatusEffectType type, int damagePerTurn, float magnitude, int turns)
    {
        this.type = type;
        this.damagePerTurn = damagePerTurn;
        this.magnitude = magnitude;
        this.remainingTurns = turns;
    }
}
