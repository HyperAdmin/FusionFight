using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hurtClip;
    public AudioClip healClip;
    public AudioClip blockClip;

    [Header("Stats")]
    public int maxHealth = 100;
    public int health = 100;
    public int blockBuildUp = 0;
    public int block = 0;

    [Header("Evasion (Turn-Based)")]
    public float evasionChance = 0f;
    public int evasionTurnsRemaining = 0;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }


    public void TakeDamage(int amount, DamageType type = DamageType.Physical)
    {
        if (evasionChance > 0f && Random.value < evasionChance)
        {
            Debug.Log($"🌀 Player evaded the attack ({evasionChance * 100f}% chance)!");
            return;
        }

        if (audioSource != null && hurtClip != null)
            audioSource.PlayOneShot(hurtClip);

        int effectiveDamage = Mathf.Max(amount - block, 0);
        health = Mathf.Max(health - effectiveDamage, 0);

        Debug.Log($"Player takes {effectiveDamage} damage. HP: {health}, Block: {block}");

        var sceneName = SceneManager.GetActiveScene().name;
        if (sceneName.Contains("Fight") || sceneName.Contains("Boss"))
            DamagePopup.Create(transform.position, effectiveDamage, type);
    }



    public void Heal(int amount)
    {
        if (audioSource != null && healClip != null)
            audioSource.PlayOneShot(healClip);

        health += amount;
        health = Mathf.Min(health, maxHealth);

        Debug.Log($"Player heals {amount}. HP: {health}/{maxHealth}");
    }


    public void BuildBlock(int amount)
    {
        blockBuildUp += amount;
        Debug.Log($"Player builds {amount} block buildup. Current buildup: {blockBuildUp}");

        if (blockBuildUp >= 3)
        {
            AddBlock(1);
            blockBuildUp = 0;
        }
    }

    public void AddBlock(int amount)
    {
        if (audioSource != null && blockClip != null)
            audioSource.PlayOneShot(blockClip);

        block += amount;
        Debug.Log($"Player gains {amount} block. Total block: {block}");
    }


    public void SpawnTurret(int turretStrength)
    {
        Debug.Log($"Turret spawned with strength {turretStrength}");
    }

    public void AddEvasion(float chance, int turns)
    {
        evasionChance = Mathf.Clamp01(chance);
        evasionTurnsRemaining = turns;
        Debug.Log($"Player gained {evasionChance * 100f}% evasion for {turns} turn(s).");
    }

    public void ApplyPoison(int damagePerTurn, int turns)
    {
        Debug.Log($"☠️ Player poisoned for {damagePerTurn}/turn for {turns} turns!");
    }

    public void ApplyBurn(int damagePerTurn, int turns)
    {
        Debug.Log($"🔥 Player burning for {damagePerTurn}/turn for {turns} turns!");
    }

    public void ApplySlow(float speedMultiplier, float duration)
    {
        Debug.Log($"❄️ Player slowed to {speedMultiplier * 100}% speed for {duration} turns!");
    }

    public void ApplyStun(float turns)
    {
        Debug.Log($"⚡ Player stunned for {turns} turns!");
    }

    public void ApplyWeak(float multiplier, int turns)
    {
        Debug.Log($"🕳️ Player weakened ({multiplier * 100}% damage) for {turns} turns!");
    }


    public void OnTurnEnd()
    {
        if (evasionTurnsRemaining > 0)
        {
            evasionTurnsRemaining--;
            if (evasionTurnsRemaining <= 0)
            {
                evasionChance = 0f;
                Debug.Log("Evasion expired!");
            }
        }
    }

    public int getHp()
    {
        return health;
    }
}
