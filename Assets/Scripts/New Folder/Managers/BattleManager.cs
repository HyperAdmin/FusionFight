using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    public Player player;
    public List<EnemyHealth> enemies = new List<EnemyHealth>();
    public PlayerDeckManager deckManager;
    public GameObject victoryRewardPanel;
    public List<RewardCardUI> rewardCardSlots;

    private enum GamePhase { Battle, Loot, Fusion }
    private GamePhase currentPhase;

    private enum BattleState { PlayerTurn, EnemyTurn, Win, Lose }
    private BattleState currentState;

    private List<GameObject> lootChoices = new List<GameObject>();
    private int selectedCount = 0;
    private const int maxChoices = 2;
    private bool isResolvingCard = false;

    [Header("Energy System")]
    public int maxEnergy = 3;
    public int currentEnergy;

    [Header("Enemy Spawn Settings")]
    public Transform enemySpawnArea;
    public float padding = 0.5f;

    void Start()
    {
        var node = GameSession.Instance?.currentNodeData;
        int minEnemies = 1;
        int maxEnemies = 3;
        bool isBossNode = false;

        if (node != null)
        {
            minEnemies = node.minEnemies;
            maxEnemies = node.maxEnemies;
            isBossNode = node.isBossNode;
        }

        GameObject[] enemyPrefabs = Resources.LoadAll<GameObject>("Enemies");
        if (enemyPrefabs.Length == 0)
        {
            Debug.LogError("❌ No enemies found in Resources/Enemies!");
            return;
        }

        enemies.Clear();

        int playerLevel = GameSession.Instance?.Data?.PlayerLevel ?? 1;
        float globalScale = 1f + (playerLevel - 1) * 0.08f;

        if (isBossNode)
        {
            GameObject bossPrefab = System.Array.Find(enemyPrefabs, e =>
            {
                var eh = e.GetComponent<EnemyHealth>();
                return eh != null && eh.isBoss;
            });

            if (bossPrefab == null)
            {
                Debug.LogError("❌ No boss prefab found in Resources/Enemies!");
                return;
            }

            GameObject boss = Instantiate(bossPrefab, Vector3.zero, Quaternion.identity);
            EnemyHealth eh = boss.GetComponent<EnemyHealth>();

            if (eh != null)
            {
                float bossMultiplier = 1.6f + (playerLevel * 0.1f);
                eh.maxHealth = Mathf.RoundToInt(eh.maxHealth * bossMultiplier);
                eh.currentHealth = eh.maxHealth;

                EnemyDamage dmg = boss.GetComponent<EnemyDamage>();
                if (dmg != null)
                    dmg.damage = Mathf.RoundToInt(dmg.damage * (1f + playerLevel * 0.1f));

                enemies.Add(eh);
            }

            Debug.Log($"👑 Boss fight started: {boss.name}");
            StartCoroutine(GameLoop());
            return;
        }

        int scaledMax = Mathf.Clamp(maxEnemies + Mathf.FloorToInt(playerLevel / 4f), minEnemies, maxEnemies + 2);
        int enemyCount = Random.Range(minEnemies, scaledMax + 1);
        Debug.Log($"🧍‍♂️ Spawning {enemyCount} enemies");

        List<GameObject> normalEnemies = new List<GameObject>();
        foreach (var prefab in enemyPrefabs)
        {
            var eh = prefab.GetComponent<EnemyHealth>();
            if (eh != null && !eh.isBoss)
                normalEnemies.Add(prefab);
        }

        for (int i = 0; i < enemyCount; i++)
        {
            GameObject prefab = SelectEnemyByDifficulty(normalEnemies, playerLevel);
            Vector3 spawnPos = GetSpawnPosition(i, enemyCount);
            GameObject enemyObj = Instantiate(prefab, spawnPos, Quaternion.identity);

            EnemyHealth eh = enemyObj.GetComponent<EnemyHealth>();
            if (eh != null)
            {
                float scaleFactor = globalScale * (1f + (eh.difficultyRating * 0.02f));
                eh.maxHealth = Mathf.RoundToInt(eh.maxHealth * scaleFactor);
                eh.currentHealth = eh.maxHealth;

                EnemyDamage dmg = enemyObj.GetComponent<EnemyDamage>();
                if (dmg != null)
                    dmg.damage = Mathf.RoundToInt(dmg.damage * scaleFactor);

                enemies.Add(eh);
            }
        }

        StartCoroutine(GameLoop());
    }

    private Vector3 GetSpawnPosition(int index, int totalEnemies)
    {
        if (enemySpawnArea == null)
        {
            Debug.LogWarning("⚠️ No enemySpawnArea assigned!");
            return new Vector3(3 + index * 2, 0, 0);
        }

        var areaPos = enemySpawnArea.position;
        var areaSize = Vector2.one;

        var box = enemySpawnArea.GetComponent<BoxCollider2D>();
        if (box != null)
            areaSize = box.size;
        else if (enemySpawnArea.GetComponent<SpriteRenderer>() != null)
            areaSize = enemySpawnArea.GetComponent<SpriteRenderer>().bounds.size;

        float left = areaPos.x - (areaSize.x / 2f) + padding;
        float right = areaPos.x + (areaSize.x / 2f) - padding;
        float bottom = areaPos.y - (areaSize.y / 2f) + padding;
        float top = areaPos.y + (areaSize.y / 2f) - padding;

        float x = Mathf.Lerp(left, right, totalEnemies == 1 ? 0.5f : (float)index / (totalEnemies - 1));
        float y = Random.Range(bottom, top);

        return new Vector3(x, y, 0f);
    }

    private GameObject SelectEnemyByDifficulty(List<GameObject> enemies, int playerLevel)
    {
        float difficultyBias = Mathf.Clamp(playerLevel * 0.5f, 1f, 10f);
        float roll = Random.Range(0f, difficultyBias);

        enemies.Sort((a, b) =>
        {
            var ea = a.GetComponent<EnemyHealth>()?.difficultyRating ?? 1;
            var eb = b.GetComponent<EnemyHealth>()?.difficultyRating ?? 1;
            return ea.CompareTo(eb);
        });

        int index = Mathf.Clamp(Mathf.FloorToInt(roll), 0, enemies.Count - 1);
        return enemies[index];
    }

    public void StartBattle()
    {
        deckManager.StartNewEncounter();
        currentState = BattleState.PlayerTurn;
        ResetEnergy();
        Debug.Log("Player Turn Started");
    }

    public void ResetEnergy()
    {
        currentEnergy = maxEnergy;
        Debug.Log($"Energy refilled to {currentEnergy}");
    }

    public bool TryPlayCard(Cards card, Player player, EnemyHealth[] enemies)
    {
        Debug.Log($"Trying to play {card.cardName}");

        if (!CanPlayCard(card))
            return false;

        currentEnergy -= card.cost;
        StartCoroutine(ResolveCard(card, player, enemies));
        return true;
    }

    public void EndPlayerTurn()
    {
        player.OnTurnEnd();
        StartCoroutine(HandleEnemyTurn());
    }

    private IEnumerator HandleEnemyTurn()
    {
        enemies.RemoveAll(e => e == null || !e.IsAlive());
        currentState = BattleState.EnemyTurn;

        var enemiesSnapshot = new List<EnemyHealth>(enemies);

        foreach (EnemyHealth enemy in enemiesSnapshot)
        {
            if (enemy == null || !enemy.IsAlive())
                continue;

            enemy.ApplyTurnEffects();
            yield return new WaitForSeconds(0.5f);

            if (enemy == null || !enemy.IsAlive())
                continue;

            EnemyDamage attackScript = enemy.GetComponent<EnemyDamage>();
            if (attackScript != null)
                attackScript.TakeTurnAttack(player);

            yield return new WaitForSeconds(1f);
        }

        enemies.RemoveAll(e => e == null || !e.IsAlive());
        yield return new WaitForSeconds(1f);

        player.block = 0;
        player.blockBuildUp = 0;

        CheckBattleState(fromEnemyTurn: true);
    }

    public void OnEnemyKilled()
    {
        deckManager.DrawCards(1);
        enemies.RemoveAll(e => e == null || !e.IsAlive());
        CheckBattleState();
    }

    public void CheckBattleState(bool fromEnemyTurn = false)
    {
        if (player.health <= 0)
        {
            currentState = BattleState.Lose;
            Debug.Log("You Lose!");
            return;
        }

        bool allDead = true;
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.IsAlive())
            {
                allDead = false;
                break;
            }
        }

        if (allDead)
        {
            currentState = BattleState.Win;
            Debug.Log("Victory!");
        }
        else if (fromEnemyTurn)
        {
            currentState = BattleState.PlayerTurn;
            ResetEnergy();
            deckManager.DrawCards(deckManager.maxHandSize - deckManager.handManager.cards.Count);
            Debug.Log("Player Turn Started");
        }
    }

    public bool IsPlayerTurn() => currentState == BattleState.PlayerTurn;

    public bool CanPlayCard(Cards card = null)
    {
        if (currentState != BattleState.PlayerTurn || isResolvingCard)
            return false;
        if (card != null && currentEnergy < card.cost)
            return false;
        return true;
    }

    public void SplashDamage(float damage, DamageType type = DamageType.Physical)
    {
        if (enemies == null || enemies.Count == 0)
            return;

        var enemiesSnapshot = new List<EnemyHealth>(enemies);

        foreach (var enemy in enemiesSnapshot)
        {
            if (enemy != null && enemy.IsAlive())
            {
                int dmg = Mathf.RoundToInt(damage);
                enemy.TakeDamage(dmg, type);
                SpawnDamagePopup(enemy.transform.position, dmg, type);
                ApplyTypeSpecificStatus(enemy, type);
            }
        }
    }

    public void ApplyPoisonToAllEnemies(int poisonDamage, int turns)
    {
        if (enemies == null || enemies.Count == 0)
            return;

        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.IsAlive())
            {
                var poison = enemy.GetComponent<EnemyPoison>();
                if (poison == null)
                    poison = enemy.gameObject.AddComponent<EnemyPoison>();

                poison.ApplyPoison(poisonDamage, turns);
            }
        }
    }

    public void RestoreActionPoints(int amount)
    {
        int oldEnergy = currentEnergy;
        currentEnergy = Mathf.Min(currentEnergy + amount, maxEnergy);
        Debug.Log($"⚡ Restored {currentEnergy - oldEnergy} action points");
    }

    private void SpawnDamagePopup(Vector3 position, int amount, DamageType type)
    {
        DamagePopup.Create(position, amount, type);
    }

    public void ApplyTypeSpecificStatus(EnemyHealth enemy, DamageType type)
    {
        var status = enemy.GetComponent<EnemyStatusController>();
        if (status == null) return;

        switch (type)
        {
            case DamageType.Fire:
                status.AddEffect(new StatusEffect(StatusEffectType.Burn, 5, 0f, 3));
                break;
            case DamageType.Poison:
                status.AddEffect(new StatusEffect(StatusEffectType.Poison, 3, 0f, 4));
                break;
            case DamageType.Electric:
                status.AddEffect(new StatusEffect(StatusEffectType.Stun, 0, 0f, 1));
                break;
        }
    }

    public IEnumerator ResolveCard(Cards card, Player player, EnemyHealth[] enemies)
    {
        if (!CanPlayCard())
            yield break;

        if (currentEnergy <= 0)
            EndPlayerTurn();

        isResolvingCard = true;
        card.Play(player, enemies);
        yield return new WaitForSeconds(0.75f);
        isResolvingCard = false;
    }

    private IEnumerator GameLoop()
    {
        while (player.health > 0)
        {
            currentPhase = GamePhase.Battle;
            StartBattle();

            yield return new WaitUntil(() => currentState == BattleState.Win || currentState == BattleState.Lose);

            if (currentState == BattleState.Lose)
            {
                SceneManager.LoadScene("FightSceneDeath");
                yield break;
            }

            deckManager.ReshuffleAllCardsToDeck();
            currentPhase = GamePhase.Loot;

            yield return StartCoroutine(HandleLootPhase());

            deckManager.SaveSnapshotToGameSession();

            SceneManager.LoadScene("Map");
            yield break;
        }
    }

    private IEnumerator HandleLootPhase()
    {
        selectedCount = 0;
        lootChoices.Clear();
        victoryRewardPanel.SetActive(true);

        List<GameObject> candidates = new List<GameObject>(deckManager.baseElementCards);
        deckManager.Shuffle(candidates);

        for (int i = 0; i < rewardCardSlots.Count && i < candidates.Count; i++)
        {
            GameObject cardPrefab = candidates[i];

            rewardCardSlots[i].Setup(cardPrefab, OnRewardCardSelectedString);
        }

        yield return new WaitUntil(() => selectedCount >= maxChoices);

        victoryRewardPanel.SetActive(false);
        lootChoices.Clear();
    }
    private void OnRewardCardSelectedString(string cardId)
    {
        if (selectedCount >= maxChoices)
            return;

        deckManager.AddRewardCard(cardId);
        deckManager.SaveSnapshotToGameSession();

        deckManager.deckIds = new List<string>(deckManager.battleDeckSnapshot);


        selectedCount++;

        Debug.Log($"[Reward] Added card '{cardId}' to deck.");
    }
}
