using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapProgression : MonoBehaviour
{
    public static MapProgression Instance { get; private set; }

    private bool isTransitioning = false;


    [Header("Refs")]
    public StageChanger fader;

    [Header("Runtime State")]
    [System.NonSerialized] public Node current;
    private readonly HashSet<string> visitedIds = new();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[MapProgression] Duplicate destroyed.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;

        Debug.Log("[MapProgression] ✅ Awake complete (persistent).");
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Debug.Log("[MapProgression] ❎ Destroyed and unsubscribed from SceneManager.");
        }
    }

    // ------------------------------------------------------------
    // Scene Handling
    // ------------------------------------------------------------
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[MapProgression] 🗺️ SceneLoaded: {scene.name}");

        if (visitedIds.Count > 0 || current != null)
        {
            Debug.Log("[MapProgression] 🔄 Clearing previous map state (visitedIds + current).");
            visitedIds.Clear();
            current = null;
        }

        if (scene.name.ToLower().Contains("map"))
        {
            fader = FindObjectOfType<StageChanger>(includeInactive: true);
            if (fader != null)
                Debug.Log("[MapProgression] ✅ Re-linked StageChanger in map scene.");
            else
                Debug.LogWarning("[MapProgression] ⚠️ No StageChanger found in this map scene.");

            StopAllCoroutines();
            StartCoroutine(DelayedRefresh());
        }
        isTransitioning = false;
        Debug.Log("[MapProgression] 🔓 Transition unlocked after scene load.");
    }

    // ------------------------------------------------------------
    // Initialization
    // ------------------------------------------------------------
    public void InitializeAt(Node start)
    {
        Debug.Log("[MapProgression] 🧭 InitializeAt called.");

        current = start;

        if (current != null)
        {
            // ✅ The starting node should be *active*, not *visited yet*.
            current.SetInteractable(true);

            // Remove any premature visited flags just in case
            current.visited = false;
            visitedIds.Remove(current.nodeId);

            Debug.Log($"[MapProgression] 🟢 Starting node set to {current.nodeId} (interactable, not yet visited).");
        }

        RefreshReachable();
    }


    public void InitializeStartNodes(List<Node> startNodes)
    {
        Debug.Log($"[MapProgression] ✨ InitializeStartNodes called with {startNodes.Count} nodes.");

        current = null;
        foreach (var n in startNodes)
        {
            n.SetInteractable(true);
            Debug.Log($"   ↳ Enabled start node {n.nodeId}");
        }
    }

    // ------------------------------------------------------------
    // Movement
    // ------------------------------------------------------------
    public void MoveTo(Node node)
    {
        if (node == null) return;

        Debug.Log($"[MapProgression] Moving to node: {node.nodeId}");

        // ✅ Do NOT mark as visited yet.
        current = node;

        // ✅ Store current node in GameSession for save/restore.
        if (GameSession.Instance != null)
        {
            GameSession.Instance.Data.map.currentNodeId = node.nodeId;
            GameSession.Instance.Save();
            Debug.Log($"[MapProgression] 💾 Saved current node: {node.nodeId}");
        }

        // 🔄 Lock everything else while transitioning
        foreach (var n in FindObjectsOfType<Node>())
            n.SetInteractable(false);

        // 🎮 Load node’s scene
        if (!string.IsNullOrEmpty(node.sceneName))
        {
            Debug.Log($"[MapProgression] Loading scene: {node.sceneName}");
            UnityEngine.SceneManagement.SceneManager.LoadScene(node.sceneName);
        }
    }



    // ------------------------------------------------------------
    // Restore
    // ------------------------------------------------------------
    public void RestoreFromId(string nodeId, Dictionary<string, NodeWrapper> lookup)
    {
        Debug.Log($"[MapProgression] Restoring from ID: {nodeId}");

        if (lookup.TryGetValue(nodeId, out var wrap) && wrap.nodeObject != null)
        {
            current = wrap.nodeObject.GetComponent<Node>();
            if (current != null)
            {
                current.visited = true;
                visitedIds.Add(current.nodeId);

                Debug.Log($"[MapProgression] Restored current node to {current.nodeId}");

                // 🧠 Only refresh reachables if continuing from a completed node
                if (GameSession.Instance?.Data.map.visitedNodeIds.Contains(current.nodeId) == true &&
                    GameSession.Instance.Data.map.currentNodeId != current.nodeId)
                {
                    RefreshReachable();
                    Debug.Log("[MapProgression] 🌐 Restoring reachable nodes (post-node-complete).");
                }
                else
                {
                    Debug.Log("[MapProgression] ⛔ Skipping RefreshReachable() — restoring mid-node session.");
                }
            }
        }
        else
        {
            Debug.LogWarning($"[MapProgression] Could not restore nodeId: {nodeId}");
        }

        // 🧩 Lock all nodes except the current one when restoring mid-run
        if (GameSession.Instance != null && GameSession.Instance.Data.map != null)
        {
            string currentId = GameSession.Instance.Data.map.currentNodeId;

            if (!string.IsNullOrEmpty(currentId))
            {
                foreach (var node in FindObjectsOfType<Node>())
                {
                    bool shouldBeActive = node.nodeId == currentId;
                    node.SetInteractable(shouldBeActive);
                }

                Debug.Log($"[MapProgression] 🔒 Locked all nodes except current ({currentId}) after restore.");
            }
        }
    }

    // ------------------------------------------------------------
    // External Sync Helpers
    // ------------------------------------------------------------
    public void SyncVisited(string nodeId)
    {
        if (!visitedIds.Contains(nodeId))
        {
            visitedIds.Add(nodeId);
            Debug.Log($"[MapProgression] 🔗 Synced visited node: {nodeId}");
        }
    }


    // ------------------------------------------------------------
    // Reachability
    // ------------------------------------------------------------
    public bool IsReachable(Node node)
    {
        bool result = current != null && current.neighbors.Contains(node) && !visitedIds.Contains(node.nodeId);
        // log minimal here to avoid spam
        return result;
    }

    public void RefreshReachable()
    {
        var allNodes = FindObjectsOfType<Node>();
        Debug.Log($"[MapProgression] ♻️ RefreshReachable called. current={(current ? current.nodeId : "null")} visited={visitedIds.Count}");

        if (current == null && visitedIds.Count == 0)
        {
            foreach (var node in allNodes)
                node.SetInteractable(true);

            Debug.Log("[MapProgression] 🌍 Fresh map — all nodes interactable.");
            return;
        }

        foreach (var node in allNodes)
        {
            bool canReach = IsReachable(node);
            node.SetInteractable(canReach);
            Debug.Log($"   ↳ Node {node.nodeId} interactable={canReach}");
        }
    }

    // ------------------------------------------------------------
    // Coroutine Refresh
    // ------------------------------------------------------------
    private IEnumerator DelayedRefresh()
    {
        Debug.Log("[MapProgression] 🕒 DelayedRefresh started.");
        yield return null; // wait a frame for MapManager to spawn nodes

        var game = GameSession.Instance;
        var map = game?.Data?.map;
        if (map == null)
        {
            Debug.LogWarning("[MapProgression] ⚠️ No map data found in GameSession!");
            yield break;
        }

        var allNodes = FindObjectsOfType<Node>();
        if (allNodes.Length == 0)
        {
            Debug.LogWarning("[MapProgression] ⚠️ No nodes found after waiting a frame!");
            yield break;
        }

        // 🧠 Case 1: Resuming mid-run (has currentNodeId)
        if (!string.IsNullOrEmpty(map.currentNodeId))
        {
            Debug.Log($"[MapProgression] 🔁 Continue detected (currentNodeId={map.currentNodeId})");
            var lookup = new Dictionary<string, Node>();
            foreach (var n in allNodes)
                lookup[n.nodeId] = n;

            if (lookup.TryGetValue(map.currentNodeId, out var node))
            {
                current = node;
                node.visited = true;
                visitedIds.Add(node.nodeId);
                Debug.Log($"[MapProgression] ✅ Reanchored current node to {node.nodeId}");
            }
            else
            {
                Debug.LogWarning($"[MapProgression] ⚠️ Could not find saved node {map.currentNodeId}");
            }

            // Re-enable only nodes reachable from current
            RefreshReachable();
            yield break;
        }

        // 🧩 Case 2: Fresh map (no current, no visited)
        if (visitedIds.Count == 0)
        {
            Debug.Log("[MapProgression] 🌱 Fresh map detected — auto-enabling first row.");

            float minY = float.MaxValue;
            foreach (var n in allNodes)
                if (n.transform.position.y < minY)
                    minY = n.transform.position.y;

            List<Node> firstRow = new();
            foreach (var n in allNodes)
                if (Mathf.Abs(n.transform.position.y - minY) < 0.1f)
                    firstRow.Add(n);

            InitializeStartNodes(firstRow);
            Debug.Log($"[MapProgression] ✅ Auto-enabled {firstRow.Count} start nodes at Y={minY}");
            yield break;
        }

        // 🧩 Case 3: Returning after node completion
        Debug.Log("[MapProgression] 🔁 Returning after node completion — refreshing reachable nodes.");
        RefreshReachable();
    }

    // ------------------------------------------------------------
    // Reset
    // ------------------------------------------------------------
    public void ForceFullReset()
    {
        Debug.Log("[MapProgression] 🔁 ForceFullReset triggered.");

        visitedIds.Clear();
        current = null;

        foreach (var node in FindObjectsOfType<Node>())
        {
            node.visited = false;
            node.SetInteractable(false);
            Debug.Log($"   ↳ Cleared node {node.nodeId}");
        }

        Debug.Log("[MapProgression] ✅ All node data cleared. Ready for new map generation.");
    }

    public void ReanchorAfterReturn()
    {
        Debug.Log("[MapProgression] 🔄 Reanchoring after returning to map...");

        // Find the highest (most recently) visited node
        var allNodes = FindObjectsOfType<Node>();
        string lastVisitedId = null;

        if (GameSession.Instance?.Data?.map?.visitedNodeIds?.Count > 0)
        {
            lastVisitedId = GameSession.Instance.Data.map.visitedNodeIds[
                GameSession.Instance.Data.map.visitedNodeIds.Count - 1];
        }

        if (string.IsNullOrEmpty(lastVisitedId))
        {
            Debug.LogWarning("[MapProgression] ⚠️ No visited node to reanchor to!");
            return;
        }

        foreach (var node in allNodes)
        {
            if (node.nodeId == lastVisitedId)
            {
                current = node;
                Debug.Log($"[MapProgression] ✅ Reanchored current node to {node.nodeId}");
                RefreshReachable();
                return;
            }
        }

        Debug.LogWarning($"[MapProgression] ⚠️ Could not find node {lastVisitedId} to reanchor to!");
    }

}
