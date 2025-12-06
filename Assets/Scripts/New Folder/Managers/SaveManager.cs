using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Serializable]
    public class SavedSceneData
    {
        public string sceneName;
        public Vector3 playerPosition;
        public List<SavedObject> objects = new();
        public List<SavedEnemy> enemies = new();
    }

    [Serializable]
    public class SavedObject
    {
        public string prefabName;
        public Vector3 position;
        public Quaternion rotation;
        public bool active;
    }

    [Serializable]
    public class SavedEnemy : SavedObject
    {
        public int health;
        public int maxHealth;
        public bool isDead;
    }

    private const string SaveFile = "scene_save.json";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public void SaveToFile()
    {
        if (GameSession.Instance == null)
        {
            Debug.LogError("[SaveManager] ❌ GameSession missing — cannot save.");
            return;
        }

        GameSession.Instance.PullFromSceneNow();
        GameSession.Instance.Save();

        SavedSceneData data = new();
        data.sceneName = SceneManager.GetActiveScene().name;

        var player = FindObjectOfType<Player>();
        if (player != null)
            data.playerPosition = player.transform.position;

        foreach (var obj in GameObject.FindGameObjectsWithTag("Saveable"))
        {
            data.objects.Add(new SavedObject
            {
                prefabName = obj.name.Replace("(Clone)", "").Trim(),
                position = obj.transform.position,
                rotation = obj.transform.rotation,
                active = obj.activeSelf
            });
        }

        foreach (var e in FindObjectsOfType<EnemyHealth>())
        {
            data.enemies.Add(new SavedEnemy
            {
                prefabName = e.gameObject.name.Replace("(Clone)", "").Trim(),
                position = e.transform.position,
                rotation = e.transform.rotation,
                health = e.currentHealth,
                maxHealth = e.maxHealth,
                isDead = !e.IsAlive()
            });
        }

        string path = Path.Combine(Application.persistentDataPath, SaveFile);
        File.WriteAllText(path, JsonUtility.ToJson(data, true));
        Debug.Log($"[SaveManager] 💾 Scene '{data.sceneName}' saved to {path}");
    }

    public bool HasSaveFile()
    {
        string path = Path.Combine(Application.persistentDataPath, SaveFile);
        return File.Exists(path);
    }

    public void LoadFromFile()
    {
        string path = Path.Combine(Application.persistentDataPath, SaveFile);
        if (!File.Exists(path))
        {
            Debug.LogWarning("[SaveManager] ⚠️ No save file found!");
            return;
        }

        string json = File.ReadAllText(path);
        var data = JsonUtility.FromJson<SavedSceneData>(json);

        Debug.Log($"[SaveManager] 📂 Loaded save for scene {data.sceneName}");

        if (GameSession.Instance != null)
            GameSession.Instance.Load();

        SceneManager.sceneLoaded += (Scene scene, LoadSceneMode mode) =>
        {
            RebuildScene(data);
        };
        SceneManager.LoadScene(data.sceneName);
    }

    private void RebuildScene(SavedSceneData data)
    {
        foreach (var e in FindObjectsOfType<EnemyHealth>()) Destroy(e.gameObject);
        foreach (var s in GameObject.FindGameObjectsWithTag("Saveable")) Destroy(s);

        foreach (var o in data.objects)
        {
            var prefab = Resources.Load<GameObject>(o.prefabName);
            if (prefab == null)
            {
                Debug.LogWarning($"[SaveManager] Missing prefab: {o.prefabName}");
                continue;
            }
            var obj = Instantiate(prefab, o.position, o.rotation);
            obj.SetActive(o.active);
        }

        foreach (var eData in data.enemies)
        {
            var prefab = Resources.Load<GameObject>(eData.prefabName);
            if (prefab == null)
            {
                Debug.LogWarning($"[SaveManager] Missing enemy prefab: {eData.prefabName}");
                continue;
            }
            var enemy = Instantiate(prefab, eData.position, eData.rotation);
            var health = enemy.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.maxHealth = eData.maxHealth;
                health.currentHealth = eData.health;
                if (eData.isDead) health.DieSilently();
            }
        }

        var player = FindObjectOfType<Player>();
        if (player != null)
        {
            player.transform.position = data.playerPosition;
            Debug.Log($"[SaveManager] Player repositioned to {data.playerPosition}");
        }

        Debug.Log("[SaveManager] ✅ Scene rebuilt from save file.");
    }
}
