using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathUI : MonoBehaviour
{
    public void QuitGame()
    {
        Debug.Log("[DeathUI] QuitGame called — exiting application.");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void ReturnToTitle()
    {
        Debug.Log("[DeathUI] ReturnToTitle called — loading TitleScene.");
        SceneManager.LoadScene("TitleScene");
    }
}
