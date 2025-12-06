using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NodeRef
{
    public int levelIndex;
    public int nodeIndex;

    public NodeRef() { }
    public NodeRef(int levelIndex, int nodeIndex)
    {
        this.levelIndex = levelIndex;
        this.nodeIndex = nodeIndex;
    }

    public override bool Equals(object obj)
    {
        if (obj is NodeRef other)
            return other.levelIndex == levelIndex && other.nodeIndex == nodeIndex;
        return false;
    }

    public override int GetHashCode() => (levelIndex * 397) ^ nodeIndex;
}

[Serializable]
public class ProgressState
{
    public NodeRef current;
    public List<NodeRef> visited = new();
    public List<string> completedScenes = new();
    public int mapSeed;
}

public class ProgressService : MonoBehaviour
{
    public static ProgressService Instance { get; private set; }

    private const string SaveKey = "GAME_PROGRESS_V1";
    public ProgressState State { get; private set; } = new ProgressState();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }


    public void NewRun(NodeRef start, int seed = 0)
    {
        State = new ProgressState();
        State.mapSeed = (seed != 0) ? seed : UnityEngine.Random.Range(int.MinValue, int.MaxValue);
        SetCurrent(start);
        Save();
    }

    public void SetCurrent(NodeRef node)
    {
        State.current = node;
        AddVisited(node);
        Save();
    }

    public void AddVisited(NodeRef node)
    {
        if (node == null) return;
        if (!State.visited.Exists(n => n.levelIndex == node.levelIndex && n.nodeIndex == node.nodeIndex))
            State.visited.Add(new NodeRef(node.levelIndex, node.nodeIndex));
    }

    public bool IsVisited(NodeRef node)
    {
        if (node == null) return false;
        return State.visited.Exists(n => n.levelIndex == node.levelIndex && n.nodeIndex == node.nodeIndex);
    }

    public void MarkSceneCompleted(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        if (!State.completedScenes.Contains(sceneName))
            State.completedScenes.Add(sceneName);
        Save();
    }


    public void Save()
    {
        string json = JsonUtility.ToJson(State);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;
        string json = PlayerPrefs.GetString(SaveKey);
        if (!string.IsNullOrEmpty(json))
        {
            try { State = JsonUtility.FromJson<ProgressState>(json) ?? new ProgressState(); }
            catch { State = new ProgressState(); }
        }
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        State = new ProgressState();
    }
}
