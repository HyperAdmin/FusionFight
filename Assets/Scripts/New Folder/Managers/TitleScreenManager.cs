using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenManager : MonoBehaviour
{
    public AudioSource clickSound;
    private void PlayClickSound()
    {
        if (clickSound != null)
            clickSound.Play();
    }

    public void OnNewGamePressed()
    {
        PlayClickSound();

        Time.timeScale = 1f;
        if (GameSession.Instance != null)
            GameSession.Instance.ResetAll();

        SceneManager.LoadScene("Map");
    }

    public void OnContinuePressed()
    {
        PlayClickSound();

        Time.timeScale = 1f;

        if (SaveManager.Instance != null && SaveManager.Instance.HasSaveFile())
        {
            Debug.Log("[TitleScreenManager] Continuing from SaveManager data...");
            SaveManager.Instance.LoadFromFile();
        }
        else if (PlayerPrefs.HasKey("SESSION_V1"))
        {
            Debug.Log("[TitleScreenManager] Found GameSession save, but no scene data. Loading MapScene.");
            if (GameSession.Instance != null)
                GameSession.Instance.Load();

            SceneManager.LoadScene("Map");
        }
        else
        {
            Debug.Log("⚠️ No save file found, starting new game.");
            SceneManager.LoadScene("Map");
        }
    }

    public void OnQuitPressed()
    {
        PlayClickSound();

        Debug.Log("[TitleScreenManager] Quitting game...");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
