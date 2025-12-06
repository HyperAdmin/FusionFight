using UnityEngine;
using UnityEngine.SceneManagement;

public class SystemsBootstrapper : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject systemsPrefab;
    public GameObject pauseMenuPrefab;

    private static SystemsBootstrapper instance;
    private static GameObject systemsInstance;
    private static GameObject pauseMenuInstance;
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        MoveToPersistentScene(gameObject);

        Debug.Log("[Bootstrapper] ✅ Awake - Primary instance established.");
        SceneManager.sceneLoaded += OnSceneLoaded;

        InitializeSystems();
        InitializePauseMenu();
    }

    private void OnDestroy()
    {
        if (instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void MoveToPersistentScene(GameObject obj)
    {
        if (obj == null) return;
        DontDestroyOnLoad(obj);
        if (obj.transform.parent != null)
            obj.transform.SetParent(null);
        Debug.Log($"[Bootstrapper] {obj.name} moved to DontDestroyOnLoad scene ({obj.scene.name})");
    }

    private void InitializeSystems()
    {
        if (systemsPrefab == null)
        {
            Debug.LogError("[Bootstrapper] ❌ No _Systems prefab assigned!");
            return;
        }

        var existing = GameObject.FindObjectOfType<GameSession>(includeInactive: true)?.gameObject;
        if (existing != null)
        {
            systemsInstance = existing.transform.root.gameObject;
            DontDestroyOnLoad(systemsInstance);
            systemsInstance.transform.SetParent(null);
            Debug.Log("[Bootstrapper] ⚙️ Found existing _Systems root, marked persistent.");
            return;
        }

        systemsInstance = Instantiate(systemsPrefab);
        systemsInstance.name = "_Systems";
        systemsInstance.transform.SetParent(null);
        DontDestroyOnLoad(systemsInstance);

        if (systemsInstance.GetComponent<PersistentWatchdog>() == null)
            systemsInstance.AddComponent<PersistentWatchdog>();

        Debug.Log("[Bootstrapper] ✅ Spawned persistent _Systems.");
    }


    private void InitializePauseMenu()
    {
        if (pauseMenuPrefab == null)
        {
            Debug.LogWarning("[Bootstrapper] ⚠️ No PauseMenu prefab assigned.");
            return;
        }

        var existing = GameObject.Find("PauseMenu");
        if (existing != null)
        {
            pauseMenuInstance = existing;
            MoveToPersistentScene(pauseMenuInstance);
            Debug.Log("[Bootstrapper] ⚙️ Found existing PauseMenu, marked persistent.");
            return;
        }

        pauseMenuInstance = Instantiate(pauseMenuPrefab);
        pauseMenuInstance.name = "PauseMenu";
        MoveToPersistentScene(pauseMenuInstance);

        var canvas = pauseMenuInstance.GetComponent<Canvas>();
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
        }

        Debug.Log("[Bootstrapper] ✅ Spawned persistent PauseMenu.");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (systemsInstance == null)
        {
            Debug.LogError($"[Bootstrapper] ❌ _Systems destroyed after scene load ({scene.name})!");
        }

        if (pauseMenuInstance == null)
        {
            Debug.LogWarning($"[Bootstrapper] ⚠️ PauseMenu missing after {scene.name}, respawning...");
            InitializePauseMenu();
        }
    }
}
