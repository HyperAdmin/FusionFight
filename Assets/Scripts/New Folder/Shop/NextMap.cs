using UnityEngine;
using UnityEngine.SceneManagement;

public class NextMapButton : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip returnToMap;

    [Header("Settings")]
    public string mapSceneName = "MapScene";
    public string victorySceneName = "VictoryScene";
    public bool useFadeTransition = true;
    public PlayerDeckManager deckManager;

    void Start()
    {
        if (deckManager == null)
        {
            deckManager = FindObjectOfType<PlayerDeckManager>();
            if (deckManager == null)
            {
                Debug.LogError("[NextMapButton] ❌ No PlayerDeckManager found in scene!");
            }
        }
    }

    public void OnNextMapPressed()
    {
        Debug.Log("[NextMapButton] Exit button pressed.");
        audioSource.PlayOneShot(returnToMap);

        if (GameSession.Instance == null)
        {
            Debug.LogError("[NextMapButton] No GameSession found!");
            return;
        }

        deckManager.SaveSnapshotToGameSession();
        GameSession.Instance.PullFromSceneNow();
        GameSession.Instance.Save();

        GameSession.Instance.Data.mapsCompleted++;

        if (GameSession.Instance.Data.mapsCompleted >= 7)
        {
            GameSession.Instance.Data.gameWon = true;
            GameSession.Instance.Save();
            SceneManager.LoadScene(victorySceneName);
            return;
        }

        GameSession.Instance.GenerateNewMapDataOnly();
        GameSession.Instance.Save();

        if (useFadeTransition)
        {
            var fader = FindObjectOfType<SceneFader>();
            if (fader != null)
            {
                fader.FadeToScene(mapSceneName);
                return;
            }
        }

        SceneManager.LoadScene(mapSceneName);
    }

}
