using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentWatchdog : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Debug.Log($"[Watchdog] 👀 Watching persistent object: {name}");
    }

    private void OnDestroy()
    {
        Debug.LogError($"[Watchdog] ❌ {name} was destroyed in scene: {SceneManager.GetActiveScene().name}");
    }
}
