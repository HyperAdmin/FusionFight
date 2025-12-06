using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI References")]
    public CanvasGroup canvasGroup;
    public GameObject pausePanel;

    private bool isPaused = false;
    private Physics2DRaycaster raycaster2D;
    private PhysicsRaycaster raycaster3D;
    private EventSystem eventSystem;

    private Collider2D[] colliders2D;
    private Collider[] colliders3D;

    void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && IsGameplayScene())
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    private bool IsGameplayScene()
    {
        string scene = SceneManager.GetActiveScene().name;
        return !(scene == "TitleScene" || scene == "MainMenu");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResumeGame();
        CacheSceneReferences();
    }

    private void CacheSceneReferences()
    {
        raycaster2D = Camera.main?.GetComponent<Physics2DRaycaster>();
        raycaster3D = Camera.main?.GetComponent<PhysicsRaycaster>();
        eventSystem = FindObjectOfType<EventSystem>();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if (raycaster2D != null) raycaster2D.enabled = false;
        if (raycaster3D != null) raycaster3D.enabled = false;

        colliders2D = FindObjectsOfType<Collider2D>(true);
        colliders3D = FindObjectsOfType<Collider>(true);

        foreach (var col in colliders2D)
        {
            if (col == null) continue;
            if (col.transform.IsChildOf(transform)) continue;
            col.enabled = false;
        }

        foreach (var col in colliders3D)
        {
            if (col == null) continue;
            if (col.transform.IsChildOf(transform)) continue;
            col.enabled = false;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        if (pausePanel != null)
            pausePanel.SetActive(true);

        Debug.Log("[PauseMenu] ⏸ Game paused, UI active, world input disabled.");
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (raycaster2D != null) raycaster2D.enabled = true;
        if (raycaster3D != null) raycaster3D.enabled = true;

        colliders2D = FindObjectsOfType<Collider2D>(true);
        colliders3D = FindObjectsOfType<Collider>(true);

        foreach (var col in colliders2D)
        {
            if (col == null) continue;
            col.enabled = true;
        }

        foreach (var col in colliders3D)
        {
            if (col == null) continue;
            col.enabled = true;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Debug.Log("[PauseMenu] ▶ Game resumed, world input restored.");
    }

    public void ReturnToMainMenu()
    {
        Debug.Log("[PauseMenu] Returning to Main Menu...");

        Time.timeScale = 1f;
        isPaused = false;

        if (raycaster2D != null) raycaster2D.enabled = true;
        if (raycaster3D != null) raycaster3D.enabled = true;

        foreach (var col in FindObjectsOfType<Collider2D>(true))
            if (col != null) col.enabled = true;
        foreach (var col in FindObjectsOfType<Collider>(true))
            if (col != null) col.enabled = true;

        if (eventSystem != null)
            eventSystem.enabled = true;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (GameSession.Instance != null)
        {
            GameSession.Instance.CancelNodeCompletion();
        }
        SceneManager.LoadScene("TitleScene");
    }

}
