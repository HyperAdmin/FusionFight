using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    [Header("Prefabs & Types")]
    public List<NodeTypeChance> nodeTypes;
    public GameObject bossPrefab;
    public GameObject fightNodePrefab;

    public List<GameObject> backgroundPrefabs;

    [Header("Map Settings")]
    public float nodeStartY = -2f;
    public int totalLevels = 6;
    public int nodesPerLevel = 3;
    public float yStep = 3f;
    public Vector2 xRange = new Vector2(-5f, 5.5f);
    public float xJitter = 0.5f;
    public GameObject linePrefab;
    public float mapPeak;

    public Transform backgroundContainer;


    private NodeWrapper _entryNode;
    private List<MapLevel> _levels = new List<MapLevel>();
    private readonly Dictionary<string, NodeWrapper> _nodeLookup = new();

    public void RecordCurrentBackgrounds()
    {
        if (GameSession.Instance == null || GameSession.Instance.Data?.map == null) return;

        var bgState = GameSession.Instance.Data.map.backgroundPrefabNames;
        if (bgState == null) bgState = new List<string>();
        bgState.Clear();

        var activeBackgrounds = GameObject.FindGameObjectsWithTag("Background");
        foreach (var bg in activeBackgrounds)
        {
            string cleanName = bg.name.Replace("(Clone)", "").Trim();
            bgState.Add(cleanName);
        }

        GameSession.Instance.Data.map.backgroundPrefabNames = bgState;
        Debug.Log($"[MapManager] 🧩 Recorded {bgState.Count} background(s).");
    }


    void Awake()
    {
        if (GameSession.Instance == null)
        {
            Debug.LogError("No GameSession found! Add GameSession prefab to your bootstrap scene.");
            return;
        }

        if (GameSession.Instance.Data.map != null &&
            GameSession.Instance.Data.map.nodes != null &&
            GameSession.Instance.Data.map.nodes.Count > 0)
        {
            Debug.Log("Rebuilding map from save...");
            RebuildMapFromSave(GameSession.Instance.Data.map);
        }
        else
        {
            Debug.Log("Generating NEW map...");
            GenerateMap();
            SaveMapLayout();
        }
    }


    void GenerateMap()
    {
        _levels.Clear();
        _nodeLookup.Clear();

        for (int level = 0; level < totalLevels; level++)
        {
            MapLevel mapLevel = new MapLevel();
            int count = (level == totalLevels - 1) ? 1 : nodesPerLevel;

            for (int i = 0; i < count; i++)
            {
                float xPos = (count == 1) ? 0f : GetEvenX(i, count, xRange);
                xPos += UnityEngine.Random.Range(-xJitter, xJitter);

                Vector3 pos = new Vector3(xPos, nodeStartY + (level * yStep), 0f);

                GameObject prefab;

                if (level == 0)
                {
                    prefab = fightNodePrefab;
                }
                else if (level == totalLevels - 1)
                {
                    prefab = bossPrefab;
                }
                else
                {
                    prefab = GetRandomNodePrefab();
                }

                GameObject nodeGO = Instantiate(prefab, pos, Quaternion.identity, transform);

                Node node = nodeGO.GetComponent<Node>();
                node.nodeId = $"L{level}N{i}";

                NodeWrapper nodeWrap = new NodeWrapper { nodeObject = nodeGO };
                mapLevel.nodes.Add(nodeWrap);
                _nodeLookup[node.nodeId] = nodeWrap;

                var meta = nodeGO.GetComponent<NodeMetaData>();
                if (meta != null)
                {
                    if (meta is RandomNode randomMeta)
                    {
                        string chosen = randomMeta.PickRandomScene();
                        node.sceneName = chosen;
                        randomMeta.sceneName = chosen;
                        Debug.Log($"[MapManager] RandomNode {node.nodeId} assigned scene: {chosen}");
                    }
                    else
                    {
                        node.sceneName = meta.sceneName;
                    }
                }
                else
                {
                    node.sceneName = string.Empty;
                }
            }

            _levels.Add(mapLevel);

            if (level == 0)
            {
                List<Node> firstRow = new List<Node>();
                foreach (var wrap in mapLevel.nodes)
                    firstRow.Add(wrap.nodeObject.GetComponent<Node>());

                StartCoroutine(InitializeStartNodesNextFrame(firstRow));
            }

            if (level > 0)
                ConnectLevels(_levels[level - 1], mapLevel);
        }

        float mapHeight = totalLevels * yStep;
        mapPeak = mapHeight;
        SpawnBackgrounds(mapHeight, 10f);

        RecordCurrentBackgrounds();
    }

    float GetEvenX(int index, int count, Vector2 range)
    {
        if (count <= 1) return (range.x + range.y) * 0.5f;
        float width = range.y - range.x;
        float step = width / (count - 1);
        return range.x + step * index;
    }

    GameObject GetRandomNodePrefab()
    {
        float totalWeight = 0f;
        foreach (var nt in nodeTypes) totalWeight += nt.weight;

        float roll = UnityEngine.Random.Range(0, totalWeight);
        float cumulative = 0f;

        foreach (var nt in nodeTypes)
        {
            cumulative += nt.weight;
            if (roll <= cumulative) return nt.prefab;
        }
        return nodeTypes[0].prefab;
    }

    void ConnectLevels(MapLevel prev, MapLevel current)
    {
        for (int i = 0; i < prev.nodes.Count; i++)
        {
            int targetIndex = Mathf.Clamp(i, 0, current.nodes.Count - 1);
            ConnectNodes(prev.nodes[i], current.nodes[targetIndex]);

            if (targetIndex > 0 && UnityEngine.Random.value < 0.3f)
                ConnectNodes(prev.nodes[i], current.nodes[targetIndex - 1]);

            if (targetIndex < current.nodes.Count - 1 && UnityEngine.Random.value < 0.3f)
                ConnectNodes(prev.nodes[i], current.nodes[targetIndex + 1]);
        }
    }

    void ConnectNodes(NodeWrapper from, NodeWrapper to)
    {
        if (!from.connections.Contains(to))
        {
            from.connections.Add(to);

            var fromNodeComp = from.nodeObject.GetComponent<Node>();
            var toNodeComp = to.nodeObject.GetComponent<Node>();
            if (fromNodeComp && toNodeComp && !fromNodeComp.neighbors.Contains(toNodeComp))
                fromNodeComp.neighbors.Add(toNodeComp);

            if (from.nodeObject != null && to.nodeObject != null && linePrefab != null)
            {
                GameObject lineObj = Instantiate(linePrefab, transform);
                LineRenderer lr = lineObj.GetComponent<LineRenderer>();
                lr.sortingLayerName = "Background";
                lr.sortingOrder = -1;

                Vector3 start = from.nodeObject.transform.position;
                Vector3 end = to.nodeObject.transform.position;

                lr.positionCount = 2;
                lr.SetPosition(0, start);
                lr.SetPosition(1, end);

                float dist = Vector3.Distance(start, end);
                float dotSpacing = 0.5f;
                lr.textureMode = LineTextureMode.Tile;
                if (lr.material != null)
                    lr.material.mainTextureScale = new Vector2(dist / dotSpacing, 1f);
            }
        }
    }

    void SpawnBackgrounds(float mapHeight, float spacingY)
    {
        if (backgroundPrefabs == null || backgroundPrefabs.Count == 0) return;

        for (float y = -spacingY; y <= mapHeight + spacingY; y += spacingY)
        {
            GameObject prefab = backgroundPrefabs[UnityEngine.Random.Range(0, backgroundPrefabs.Count)];
            Vector3 pos = new Vector3(0f, y, 5f);

            GameObject bg = Instantiate(prefab, pos, Quaternion.identity, backgroundContainer);
            bg.tag = "Background";

            SpriteRenderer sr = bg.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sortingLayerName = "Background";
                sr.sortingOrder = -10;
            }
        }
    }

    public void SaveMapLayout()
    {
        if (GameSession.Instance == null) return;
        if (_levels == null || _levels.Count == 0)
        {
            Debug.LogWarning("Tried to save map layout but no levels exist!");
            return;
        }

        var mapState = new GameSession.MapState();
        foreach (var level in _levels)
        {
            foreach (var nodeWrap in level.nodes)
            {
                Node n = nodeWrap.nodeObject.GetComponent<Node>();
                if (n == null) continue;

                var save = new GameSession.NodeSave
                {
                    nodeId = n.nodeId,
                    prefabName = nodeWrap.nodeObject.name.Replace("(Clone)", "").Trim(),
                    x = nodeWrap.nodeObject.transform.position.x,
                    y = nodeWrap.nodeObject.transform.position.y,
                    connections = new List<string>(),
                    sceneName = n.sceneName
                };

                foreach (var conn in nodeWrap.connections)
                {
                    Node connNode = conn.nodeObject.GetComponent<Node>();
                    if (connNode != null)
                        save.connections.Add(connNode.nodeId);
                }

                mapState.nodes.Add(save);
            }
        }

        mapState.visitedNodeIds = new List<string>(GameSession.Instance.Data.map.visitedNodeIds);

        RecordCurrentBackgrounds();
        mapState.backgroundPrefabNames = new List<string>(GameSession.Instance.Data.map.backgroundPrefabNames);

        GameSession.Instance.Data.map = mapState;
        GameSession.Instance.Save();
    }
    public void RebuildMapFromSave(GameSession.MapState mapState)
    {
        _levels.Clear();
        _nodeLookup.Clear();

        if (backgroundContainer != null)
        {
            for (int i = backgroundContainer.childCount - 1; i >= 0; i--)
                DestroyImmediate(backgroundContainer.GetChild(i).gameObject);
        }

        if (mapState.backgroundPrefabNames != null &&
            mapState.backgroundPrefabNames.Count > 0 &&
            mapState.backgroundPositions != null &&
            mapState.backgroundPrefabNames.Count == mapState.backgroundPositions.Count)
        {
            for (int i = 0; i < mapState.backgroundPrefabNames.Count; i++)
            {
                string bgName = mapState.backgroundPrefabNames[i];
                Vector3 pos = mapState.backgroundPositions[i];

                var prefab = backgroundPrefabs.Find(p => p.name == bgName);
                if (prefab != null)
                {
                    var bg = Instantiate(prefab, pos, Quaternion.identity, backgroundContainer);
                    bg.tag = "Background";

                    var sr = bg.GetComponent<SpriteRenderer>();
                    if (sr)
                    {
                        sr.sortingLayerName = "Background";
                        sr.sortingOrder = -10;
                    }

                    Debug.Log($"[MapManager] ✅ Restored background: {bgName} at {pos}");
                }
                else
                {
                    Debug.LogWarning($"[MapManager] ⚠️ Missing background prefab '{bgName}'");
                }
            }
        }
        else
        {
            Debug.Log("[MapManager] ℹ️ No background data — generating random ones.");
            float mapHeight = totalLevels * yStep;
            SpawnBackgrounds(mapHeight, 10f);
            RecordCurrentBackgrounds();
        }

        Dictionary<string, NodeWrapper> builtNodes = new();
        foreach (var save in mapState.nodes)
        {
            GameObject prefab = nodeTypes.Find(nt => nt.prefab.name == save.prefabName)?.prefab;
            if (prefab == null && bossPrefab.name == save.prefabName)
                prefab = bossPrefab;

            Vector3 pos = new Vector3(save.x, save.y, 0f);
            GameObject nodeGO = Instantiate(prefab, pos, Quaternion.identity, transform);

            Node node = nodeGO.GetComponent<Node>();
            node.nodeId = save.nodeId;
            node.sceneName = save.sceneName;

            NodeWrapper nodeWrap = new NodeWrapper { nodeObject = nodeGO };
            builtNodes[node.nodeId] = nodeWrap;
            _nodeLookup[node.nodeId] = nodeWrap;

            if (mapState.visitedNodeIds.Contains(node.nodeId))
            {
                node.visited = true;
                var sr = nodeGO.GetComponent<SpriteRenderer>();
                if (sr) sr.color = Color.gray;
            }
        }

        foreach (var save in mapState.nodes)
        {
            if (!builtNodes.TryGetValue(save.nodeId, out var fromNode)) continue;
            foreach (string targetId in save.connections)
            {
                if (builtNodes.TryGetValue(targetId, out var toNode))
                    ConnectNodes(fromNode, toNode);
            }
        }

        foreach (var save in mapState.nodes)
        {
            int levelIndex = int.Parse(save.nodeId.Substring(1, 1));
            while (_levels.Count <= levelIndex) _levels.Add(new MapLevel());

            if (builtNodes.TryGetValue(save.nodeId, out var node))
                _levels[levelIndex].nodes.Add(node);
        }

        if (_levels.Count > 0)
        {
            _entryNode = new NodeWrapper { nodeObject = null, connections = new List<NodeWrapper>() };
            foreach (var n in _levels[0].nodes)
                _entryNode.connections.Add(n);
        }

        if (MapProgression.Instance != null)
        {
            if (!string.IsNullOrEmpty(mapState.currentNodeId) &&
                _nodeLookup.TryGetValue(mapState.currentNodeId, out var curNode))
            {
                MapProgression.Instance.RestoreFromId(mapState.currentNodeId, _nodeLookup);
            }
            else if (_entryNode != null)
            {
                MapProgression.Instance.InitializeAt(_entryNode.nodeObject?.GetComponent<Node>());
            }
        }
    }
    private System.Collections.IEnumerator InitializeStartNodesNextFrame(List<Node> firstRow)
    {
        if (MapProgression.Instance == null)
        {
            Debug.LogError("[MapManager] ❌ MapProgression never initialized!");
            yield break;
        }

        MapProgression.Instance.InitializeStartNodes(firstRow);
        Debug.Log("[MapManager] ✅ Start nodes initialized after ensuring MapProgression was ready.");
    }

    public Transform GetPeak()
    {
        if (_levels.Count > 0)
        {
            MapLevel lastLevel = _levels[_levels.Count - 1];
            if (lastLevel.nodes.Count > 0)
                return lastLevel.nodes[0].nodeObject.transform;
        }
        return null;
    }

    public Transform GetLowest()
    {
        if (_levels.Count > 0)
        {
            MapLevel firstLevel = _levels[0];
            if (firstLevel.nodes.Count > 0)
                return firstLevel.nodes[0].nodeObject.transform;
        }
        return null;
    }
}

[System.Serializable]
public class NodeWrapper
{
    public GameObject nodeObject;
    public List<NodeWrapper> connections = new List<NodeWrapper>();
}

[System.Serializable]
public class MapLevel
{
    public List<NodeWrapper> nodes = new List<NodeWrapper>();
}

[System.Serializable]
public class NodeTypeChance
{
    public GameObject prefab;
    [Range(0f, 100f)] public float weight = 1f;
}
