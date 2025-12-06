using UnityEngine;

public enum CardType { Damage, Heal, Splash, Block, Turret, Corrupted, Evasion }
public enum ElementType { None, Fire, Lightning }

[System.Serializable]
public class Cards
{
    [Header("Identity")]
    public string cardId;
    public string cardName;
    public CardType type;

    [Header("Elemental Damage")]
    public ElementType element = ElementType.None;
    public int value;

    [Header("Card Mechanics")]
    public int cost = 1;
    [Range(0f, 1f)] public float corruptionChance;

    [Header("Projectile Data")]
    public GameObject bullet;
    public Transform bulletSpawn;

    [Header("Special Behavior Flags")]
    public bool multiHitLightning = false;


    public void Play(Player player, EnemyHealth[] enemies)
    {
        bool backfires = Random.value < corruptionChance;

        if (backfires)
        {
            Debug.Log($"Card '{cardName}' backfired!");
            player.TakeDamage(value);
            return;
        }

        BattleManager bm = Object.FindObjectOfType<BattleManager>();

        switch (type)
        {
            case CardType.Damage:
                HandleDamageCard(player, enemies, bm);
                break;

            case CardType.Heal:
                player.Heal(value);
                break;

            case CardType.Splash:
                HandleSplashCard(enemies, bm);
                break;

            case CardType.Block:
                player.AddBlock(value);
                break;

            case CardType.Turret:
                player.SpawnTurret(value);
                break;

            case CardType.Corrupted:
                HandleCorruptedCard(player, enemies);
                break;

            case CardType.Evasion:
                float chance = value / 100f;
                player.AddEvasion(chance, 2);
                break;
        }
    }

    private void HandleDamageCard(Player player, EnemyHealth[] enemies, BattleManager bm)
    {
        bulletSpawn = player.transform.Find("BulletSpawnLoc");

        switch (element)
        {
            case ElementType.Fire:
                foreach (var e in enemies)
                {
                    if (e != null && e.IsAlive())
                    {
                        e.TakeDamage(value, DamageType.Fire);
                        bm?.ApplyTypeSpecificStatus(e, DamageType.Fire);
                    }
                }
                break;

            case ElementType.Lightning:
                if (!multiHitLightning)
                {
                    EnemyHealth target = enemies.Length > 0 ? enemies[0] : null;
                    if (target != null && target.IsAlive())
                    {
                        target.TakeDamage(value, DamageType.Electric);
                        bm?.ApplyTypeSpecificStatus(target, DamageType.Electric);
                    }
                }
                else
                {
                    int hits = Mathf.Min(3, enemies.Length);
                    var alive = new System.Collections.Generic.List<EnemyHealth>(enemies);

                    for (int i = 0; i < hits; i++)
                    {
                        if (alive.Count == 0) break;
                        int idx = Random.Range(0, alive.Count);
                        var target = alive[idx];
                        alive.RemoveAt(idx);

                        if (target != null && target.IsAlive())
                        {
                            target.TakeDamage(value, DamageType.Electric);
                            bm?.ApplyTypeSpecificStatus(target, DamageType.Electric);
                        }
                    }
                }
                break;

            default:
                foreach (var e in enemies)
                {
                    if (e != null && e.IsAlive())
                        e.TakeDamage(value, DamageType.Physical);
                }
                break;
        }
    }

    private void HandleSplashCard(EnemyHealth[] enemies, BattleManager bm)
    {
        if (bm == null)
        {
            Debug.LogError("Splash card Error — no BattleManager found!");
            return;
        }

        foreach (var e in bm.enemies)
        {
            if (e != null && e.IsAlive())
            {
                DamageType dtype =
                    element == ElementType.Fire ? DamageType.Fire :
                    element == ElementType.Lightning ? DamageType.Electric :
                    DamageType.Physical;

                e.TakeDamage(value, dtype);
                bm.ApplyTypeSpecificStatus(e, dtype);
            }
        }
    }

    private void HandleCorruptedCard(Player player, EnemyHealth[] enemies)
    {
        if (Random.value < corruptionChance)
        {
            player.TakeDamage(value / 2);
            return;
        }

        foreach (var e in enemies)
            if (e != null && e.IsAlive())
                e.TakeDamage(value * 2);
    }
}
