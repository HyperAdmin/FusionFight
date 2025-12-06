using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    private static string lastSceneName = "";
    [SerializeField] private bool nodeCompletedThisTransition = false;
    public bool NodeCompletedThisTransition => nodeCompletedThisTransition;

    public static GameSession Instance { get; private set; }
    private BattleManager cachedBattleManager;
    private Player cachedPlayer;


    [Header("Databases")]
    public CardDatabase cardDb;
    public ConsumableDatabase consumableDb;

    [Header("Auto-Start Encounter")]
    public bool autoStartEncounterWhenSceneHasDeckManager = false;

    [Header("Starting Deck")]
    public List<CardDefinition> startingDeckDefs = new();

    [Serializable]
    public class PlayerState
    {
        public int health = 100;
        public int blockBuildUp = 0;
        public int block = 0;
        public int gold = 100;
    }

    [Serializable]
    public class DeckState
    {
        public List<string> deckIds = new();
        public List<string> discardIds = new();
        public List<string> startingHandIds = new();
        public int maxHandSize = 8;
    }

    [Serializable]
    public class ConsumableStack
    {
        public string id;
        public int count;
        public Sprite icon;
    }

    [Serializable]
    public class MapState
    {
        public List<NodeSave> nodes = new();
        public List<string> visitedNodeIds = new();
        public string currentNodeId;

        public List<string> backgroundPrefabNames = new();
        public List<Vector3> backgroundPositions = new();
    }


    [Serializable]
    public class NodeSave
    {
        public string nodeId;
        public string prefabName;
        public float x, y;
        public List<string> connections = new();
        public string sceneName;
    }

    [Serializable]
    public class SessionData
    {
        public PlayerState player = new();
        public DeckState deck = new();
        public List<ConsumableStack> consumables = new();
        public MapState map = new();
        public List<string> discoveredCardIds = new();
        public int mapsCompleted = 0;
        public bool gameWon = false;
        public int PlayerLevel => Mathf.Max(1, mapsCompleted + 1);
    }

    [NonSerialized] public Node currentNodeData;

    public void SetCurrentNode(Node node)
    {
        currentNodeData = node;
        if (node != null)
            Debug.Log($"[GameSession] Current node set: {node.nodeId} ({node.sceneName})");
        else
            Debug.Log("[GameSession] Current node cleared.");
    }

    public void MarkNodeCompleted()
    {
        nodeCompletedThisTransition = true;
        Debug.Log("[GameSession] ✅ Node marked completed for next transition.");
    }

    public void CancelNodeCompletion()
    {
        nodeCompletedThisTransition = false;
        Debug.Log("[GameSession] ❌ Node completion cancelled (mid-fight quit).");
    }



    public SessionData Data { get; private set; } = new SessionData();
    private const string SaveKey = "SESSION_V1";


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
        EnsureStartingDeck();

        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
        }
    }

    public void EnsureStartingDeck()
    {
        bool needsRebuild = Data.deck.deckIds == null || Data.deck.deckIds.Count == 0;

        if (needsRebuild)
        {
            Debug.Log("[GameSession] Building NEW starting deck from definitions...");

            Data.deck.deckIds = new List<string>();

            foreach (var def in startingDeckDefs)
            {
                if (def != null && !string.IsNullOrEmpty(def.id))
                {
                    Data.deck.deckIds.Add(def.id);
                    DiscoverCard(def.id);
                }
            }

            Data.deck.discardIds.Clear();
            Data.deck.startingHandIds.Clear();

            Save();
            return;
        }

        foreach (string id in Data.deck.deckIds)
            DiscoverCard(id);
    }




    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[GameSession] Scene loaded: {scene.name}");

        if (scene.name.Contains("Map"))
        {
            string lastNodeId = Data.map.currentNodeId;

            bool cameFromGameplay =
                !string.IsNullOrEmpty(lastSceneName) &&
                !lastSceneName.ToLower().Contains("menu") &&
                !lastSceneName.ToLower().Contains("title");

            if (cameFromGameplay && nodeCompletedThisTransition && !string.IsNullOrEmpty(lastNodeId))
            {
                if (!Data.map.visitedNodeIds.Contains(lastNodeId))
                {
                    Data.map.visitedNodeIds.Add(lastNodeId);
                    Debug.Log($"[GameSession] ✅ Node completed and marked visited: {lastNodeId}");
                }

                if (MapProgression.Instance != null)
                {
                    foreach (string id in Data.map.visitedNodeIds)
                        MapProgression.Instance.SyncVisited(id);

                    MapProgression.Instance.ReanchorAfterReturn();
                }

                Data.map.currentNodeId = null;
                Save();
            }

            else if (cameFromGameplay && !nodeCompletedThisTransition)
            {
                Debug.Log($"[GameSession] ⚠️ Player left mid-fight from {lastSceneName}. Node remains incomplete.");

                if (MapProgression.Instance != null)
                    MapProgression.Instance.ReanchorAfterReturn();
            }
            else
            {
                Debug.Log($"[GameSession] 🏠 Loaded from menu ({lastSceneName}), skipping map update.");
            }

            nodeCompletedThisTransition = false;
        }

        cachedBattleManager = FindObjectOfType<BattleManager>(includeInactive: true);
        cachedPlayer = FindObjectOfType<Player>(includeInactive: true);

        RestorePlayerState();
        RestoreConsumables(scene);
        StartCoroutine(DelayedRestoreDeck(scene));
    }

    private void OnSceneUnloaded(Scene scene)
    {
        lastSceneName = scene.name;
        PullFromSceneNow();
        Debug.Log($"[GameSession] Pulled data on scene unload ({scene.name}). " +
                  $"Stored {Data.consumables.Count} consumables, {Data.deck.deckIds.Count} deck cards.");
    }

    private void RestorePlayerState()
    {
        var player = FindObjectOfType<Player>(includeInactive: true);
        if (player)
        {
            player.health = Data.player.health;
            player.blockBuildUp = Data.player.blockBuildUp;
            player.block = Data.player.block;
            Debug.Log($"[GameSession] Restored Player: HP={player.health}, Block={player.block}");
        }
    }

    private void RestoreConsumables(Scene scene)
    {
        var inv = FindObjectOfType<PlayerInventory>(includeInactive: true);
        if (inv)
        {
            Debug.Log($"[GameSession] Found PlayerInventory in {scene.name}. Restoring {Data.consumables.Count} consumables...");
            inv.ClearItems();

            foreach (var stack in Data.consumables)
                inv.AddItem(stack.id, stack.count);
        }
        else
        {
            Debug.LogWarning($"[GameSession] No PlayerInventory found in {scene.name}");
        }
    }

    private void RestoreDeck(Scene scene)
    {
        Debug.Log("[GameSession] RestoreDeck temporarily disabled to prevent overwriting deck.");
    }


    public void PullFromSceneNow()
    {
        var player = FindObjectOfType<Player>(includeInactive: true);
        if (player)
        {
            Data.player.health = player.health;
            Data.player.blockBuildUp = player.blockBuildUp;
            Data.player.block = player.block;
        }

        var deckMgr = FindObjectOfType<PlayerDeckManager>(includeInactive: true);
        if (deckMgr)
        {
            if (!lastSceneName.ToLower().Contains("fight"))
            {
                Data.deck.deckIds = new List<string>(deckMgr.deckIds);
            }

            Data.deck.discardIds = new List<string>(deckMgr.discardIds);
            Data.deck.maxHandSize = deckMgr.maxHandSize;
        }

        var inv = FindObjectOfType<PlayerInventory>(includeInactive: true);
        if (inv)
        {
            Data.consumables.Clear();
            foreach (var s in inv.GetAllItems())
                Data.consumables.Add(new ConsumableStack { id = s.id, count = s.count });
        }
    }


    public void Save()
    {
        PullFromSceneNow();
        var json = JsonUtility.ToJson(Data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;

        var json = PlayerPrefs.GetString(SaveKey);
        if (!string.IsNullOrEmpty(json))
        {
            try { Data = JsonUtility.FromJson<SessionData>(json) ?? new SessionData(); }
            catch { Data = new SessionData(); }
        }
    }

    public void ResetAll()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        Data = new SessionData();

        Data.deck.deckIds = new List<string>();
        Debug.Log("New game session data initialized.");
        foreach (var def in startingDeckDefs)
        {
            if (def != null && !string.IsNullOrEmpty(def.id))
            {
                Data.deck.deckIds.Add(def.id);
                DiscoverCard(def.id);
            }
        }

        Data.deck.discardIds.Clear();
        Data.deck.startingHandIds.Clear();

        Data.player.health = 100;
        Data.player.block = 0;
        Data.player.blockBuildUp = 0;

        Data.consumables.Clear();

        Save();

        Debug.Log($"[GameSession] New game initialized with {Data.deck.deckIds.Count} starting cards.");
    }


    public void CheckForVictory()
    {
        if (Data.mapsCompleted >= 7 && !Data.gameWon)
        {
            Data.gameWon = true;
            Save();

            Debug.Log("[GameSession] 🏆 Player has escaped the lab!");
            UnityEngine.SceneManagement.SceneManager.LoadScene("VictoryScene");
        }
    }

    public void GenerateNewMap(string mapSceneName = "MapScene")
    {
        Debug.Log("[GameSession] 🔄 Generating a brand new map...");

        Data.mapsCompleted++;

        GenerateNewMapDataOnly();
        Data.map.visitedNodeIds.Clear();
        Data.map.currentNodeId = null;

        Data.player.health = 100;
        Data.player.block = 0;
        Data.player.blockBuildUp = 0;
        Data.consumables.Clear();

        Save();

        if (MapProgression.Instance != null)
        {
            Debug.Log("[GameSession] 🧭 Clearing MapProgression runtime memory before new map...");
            MapProgression.Instance.ForceFullReset();
        }

        Debug.Log("[GameSession] 🗺️ Loading new map scene: " + mapSceneName);
        SceneManager.sceneLoaded += OnNewMapSceneLoaded;
        SceneManager.LoadScene(mapSceneName);
    }

    private void OnNewMapSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnNewMapSceneLoaded;

        var mapManager = FindObjectOfType<MapManager>();
        if (mapManager == null)
        {
            Debug.LogWarning("[GameSession] ⚠️ MapManager not found in new map scene!");
            return;
        }

        mapManager.StartCoroutine(InitializeStartNodeNextFrame(mapManager));
    }

    private IEnumerator InitializeStartNodeNextFrame(MapManager mapManager)
    {
        yield return null;

        var mapState = Data.map;
        if (mapState == null || mapState.nodes.Count == 0)
        {
            Debug.LogWarning("[GameSession] ⚠️ No nodes found to initialize!");
            yield break;
        }
        var startSave = mapState.nodes[0];
        mapState.currentNodeId = startSave.nodeId;

        if (MapProgression.Instance != null)
            MapProgression.Instance.InitializeAt(mapManager.GetLowest()?.GetComponent<Node>());

        Debug.Log($"[GameSession] ✅ New map initialized with starting node: {mapState.currentNodeId}");
    }

    public void GenerateNewMapDataOnly()
    {
        Debug.Log("[GameSession] 🧩 Generating new map data (no scene load).");

        Data.map = new MapState
        {
            nodes = new List<NodeSave>(),
            visitedNodeIds = new List<string>(),
            currentNodeId = null
        };
    }

    public void RecordCurrentBackgrounds()
    {
        GameObject[] activeBackgrounds = GameObject.FindGameObjectsWithTag("Background");

        GameSession.Instance.Data.map.backgroundPrefabNames.Clear();
        GameSession.Instance.Data.map.backgroundPositions.Clear();

        foreach (var bg in activeBackgrounds)
        {
            GameSession.Instance.Data.map.backgroundPrefabNames.Add(bg.name.Replace("(Clone)", ""));
            GameSession.Instance.Data.map.backgroundPositions.Add(bg.transform.position);
        }

        Debug.Log($"[MapManager] 💾 Recorded {activeBackgrounds.Length} backgrounds with positions.");
    }

    public void ResetNodeProgress()
    {
        if (!string.IsNullOrEmpty(Data.map.currentNodeId))
        {
            string nodeId = Data.map.currentNodeId;

            Data.map.visitedNodeIds.Remove(nodeId);
            Data.map.currentNodeId = null;

            nodeCompletedThisTransition = false;

            Debug.Log($"[GameSession] ⚠️ Reset node progress and cancelled completion for mid-fight quit ({nodeId}).");
            Save();
        }
    }


    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        Data.player.gold += amount;
        Debug.Log($"[GameSession] Added {amount} gold. Total = {Data.player.gold}");
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0) return false;
        if (Data.player.gold < amount)
        {
            Debug.Log($"[GameSession] Not enough gold! Needed {amount}, have {Data.player.gold}");
            return false;
        }

        Data.player.gold -= amount;
        Debug.Log($"[GameSession] Spent {amount} gold. Remaining = {Data.player.gold}");
        return true;
    }

    public int GetGold() => Data.player.gold;
    public bool HasEnoughGold(int amount) => Data.player.gold >= amount;

    public void GainConsumable(string id, int count = 1)
    {
        if (string.IsNullOrEmpty(id)) return;

        var stack = Data.consumables.Find(x => x.id == id);
        if (stack == null)
        {
            stack = new ConsumableStack { id = id, count = 0 };
            Data.consumables.Add(stack);
        }

        stack.count += Mathf.Max(1, count);
        Debug.Log($"[GameSession] 💡 Gained consumable '{id}' x{count} (total {stack.count})");
    }
    public bool UseConsumable(string id)
    {
        var c = Data.consumables.Find(x => x.id == id);
        if (c == null || c.count <= 0)
        {
            Debug.LogWarning($"⚠️ Tried to use missing or empty consumable '{id}'");
            return false;
        }

        c.count--;
        var player = cachedPlayer;
        var bm = cachedBattleManager;

        if (player == null)
        {
            Debug.LogWarning($"⚠️ No Player found in scene for consumable '{id}'");
            return false;
        }

        switch (id)
        {
            case "HealthKit":
                player.Heal(30);
                break;

            case "HealthPacket":
                player.Heal(20);
                break;

            case "HealthShot":
                player.Heal(10);
                break;

            case "PoisonBottle":
                bm?.ApplyPoisonToAllEnemies(3, 2);
                break;

            case "StandArrow":
                bm?.SplashDamage(15f);
                break;

            case "TranqDart":
                player.AddEvasion(0.25f, 2);
                break;

            case "Adrenaline":
                player.Heal(5);
                bm?.RestoreActionPoints(3);
                break;

            default:
                Debug.LogWarning($"⚠️ No effect defined for '{id}'");
                break;
        }

        Debug.Log($"🎒 Used consumable '{id}' successfully.");
        return true;
    }

    public int GetConsumableCount(string id)
    {
        var c = Data.consumables.Find(x => x.id == id);
        return c?.count ?? 0;
    }


    public void DiscoverCard(string cardId)
    {
        if (string.IsNullOrEmpty(cardId)) return;
        if (!Data.discoveredCardIds.Contains(cardId))
        {
            Data.discoveredCardIds.Add(cardId);
            Debug.Log($"[GameSession] Discovered new card: {cardId}");
            Save();
        }
    }

    public bool IsCardDiscovered(string cardId)
    {
        return !string.IsNullOrEmpty(cardId) && Data.discoveredCardIds.Contains(cardId);
    }

    public List<CardDefinition> GetDiscoveredCards()
    {
        if (cardDb == null) return new List<CardDefinition>();

        List<CardDefinition> result = new();
        foreach (string id in Data.discoveredCardIds)
        {
            var def = cardDb.GetCardDefinitionById(id);
            if (def != null) result.Add(def);
        }
        return result;
    }

    private IEnumerator DelayedRestoreDeck(Scene scene)
    {
        yield return null;
        yield return null;

        RestoreDeck(scene);

        Debug.Log($"[GameSession] Deck restored after delay in scene {scene.name}");
    }




#if UNITY_EDITOR
    [ContextMenu("Clear Save Data")]
    private void EditorClearSave()
    {
        ResetAll();
        Debug.Log("✅ Save data cleared (SESSION_V1 removed).");
    }
#endif
}
