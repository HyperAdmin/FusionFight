using System.Collections.Generic;
using UnityEngine;

public class MapGraph : MonoBehaviour
{
    public static MapGraph Instance { get; private set; }

    [Header("State")]
    public Node currentNode;

    [Header("FX")]
    public StageChanger fader;

    private HashSet<Node> visited = new();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (currentNode != null)
        {
            visited.Add(currentNode);
            currentNode.visited = true;
        }
    }

    public void TryMoveTo(Node clicked)
    {
        if (clicked == null || currentNode == null) return;

        bool isNeighbor = currentNode.neighbors != null && currentNode.neighbors.Contains(clicked);
        if (!isNeighbor) return;

        if (visited.Contains(clicked)) return;

        visited.Add(clicked);
        clicked.visited = true;
        currentNode = clicked;

        if (fader != null && !string.IsNullOrEmpty(clicked.sceneName))
            fader.FadeToScene(clicked.sceneName);
    }
}
