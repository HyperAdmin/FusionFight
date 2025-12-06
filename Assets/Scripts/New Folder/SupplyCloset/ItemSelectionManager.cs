using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class ItemSelectionManager : MonoBehaviour
{
    [Header("Spawning")]
    public List<GameObject> itemPrefabs;
    public bool allowDuplicateItems = true;

    [Header("Selection Rules")]
    [Tooltip("Randomly chosen inclusive range for allowed selections.")]
    public Vector2Int randomMaxRange = new Vector2Int(1, 3);

    private int maxSelectable;
    private int pickedCount = 0;

    [Header("Feedback")]
    public CameraShaker shaker;
    public AnimationCurve shakeByFill = AnimationCurve.Linear(0, 0, 1, 1);
    public float baseShakeDuration = 0.25f;
    public float baseShakeIntensity = 1.0f;

    [Header("Over-cap Consequences")]
    public float overcapShakeIntensity = 3.0f;
    public float overcapShakeDuration = 0.5f;
    [Range(0f, 1f)] public float attackChance = 0.5f;
    public UnityEvent OnPlayerAttacked;
    public UnityEvent OnLose;
    public string loseSceneName = "ItemSceneDeath";

    private List<GameObject> _spawnPool = new();

    public Player playerStats;

    void Awake()
    {
        maxSelectable = Random.Range(randomMaxRange.x, randomMaxRange.y + 1);
        BuildSpawnPool();

        var spots = FindObjectsOfType<ItemSpawnLocation>(includeInactive: false);

        foreach (var spot in spots)
        {
            var prefab = spot.overrideItemPrefab != null
                ? spot.overrideItemPrefab
                : PickNextPrefab();

            if (prefab == null) continue;

            var go = Instantiate(prefab, spot.transform.position, spot.transform.rotation);
            var sel = go.GetComponent<ItemSelectable>();
            if (sel == null) sel = go.AddComponent<ItemSelectable>();
            sel.manager = this;
        }
    }

    void BuildSpawnPool()
    {
        _spawnPool.Clear();
        if (itemPrefabs == null || itemPrefabs.Count == 0) return;

        if (allowDuplicateItems)
        {
            _spawnPool.AddRange(itemPrefabs);
        }
        else
        {
            _spawnPool.AddRange(itemPrefabs);
            for (int i = 0; i < _spawnPool.Count; i++)
            {
                int j = Random.Range(i, _spawnPool.Count);
                (_spawnPool[i], _spawnPool[j]) = (_spawnPool[j], _spawnPool[i]);
            }
        }
    }

    GameObject PickNextPrefab()
    {
        if (_spawnPool.Count == 0) return null;
        var idx = Random.Range(0, _spawnPool.Count);
        var chosen = _spawnPool[idx];
        if (!allowDuplicateItems) _spawnPool.RemoveAt(idx);
        return chosen;
    }

    public void Pickup(ItemSelectable item)
    {
        if (item == null) return;

        pickedCount++;

        if (!string.IsNullOrEmpty(item.consumableId) && GameSession.Instance != null)
        {
            GameSession.Instance.GainConsumable(item.consumableId, item.amount);

            var inv = FindObjectOfType<PlayerInventory>(includeInactive: true);
            if (inv != null)
                inv.AddItem(item.consumableId, item.amount);

            Debug.Log($"Picked up {item.amount}x {item.consumableId}");
            Destroy(item.gameObject);
        }

        var fill = Mathf.Clamp01((float)pickedCount / Mathf.Max(1, maxSelectable));
        var intensity = shakeByFill.Evaluate(fill) * baseShakeIntensity;
        shaker?.Shake(intensity, baseShakeDuration);

        if (pickedCount > maxSelectable)
        {
            shaker?.Shake(overcapShakeIntensity, overcapShakeDuration);

            if (Random.value < attackChance)
            {
                Debug.Log("⚡ OnPlayerAttacked event triggered!");
                playerStats.TakeDamage(15);
            }
            if (playerStats.getHp() <= 0)
            {
                Lose();
            }
        }
    }

    void Lose()
    {
        OnLose?.Invoke();

        if (!string.IsNullOrEmpty(loseSceneName))
        {
            SceneManager.LoadScene(loseSceneName);
        }
        else
        {
            var s = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(s);
        }
    }
    public int GetPickedCount() => pickedCount;
    public int GetMaxSelectable() => maxSelectable;
}
