using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMapButton : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip returnToMap;
    public string mapSceneName = "MapScene";
    public StageChanger fader;

    public void ReturnToMap()
    {
        audioSource.PlayOneShot(returnToMap);
        if (GameSession.Instance != null)
        {
            Debug.Log("[ReturnToMapButton] Saving before scene switch...");
            GameSession.Instance.PullFromSceneNow();
            GameSession.Instance.Save();
        }

        if (fader != null)
            fader.FadeToScene(mapSceneName);
        else
            SceneManager.LoadScene(mapSceneName);
    }
}
