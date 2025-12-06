using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class StageChanger : MonoBehaviour
{
    public Image fadeImage; 
    public float fadeDuration = 1f;

    private string nextScene;

    private readonly Dictionary<string, int> sceneGoldRewards = new Dictionary<string, int>()
{
    { "Items", 10 },
    { "Fight", 35 },
    { "Healing", 15 },
    { "Boss", 150 }
};


    void Awake()
    {
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
        }
    }

    public void FadeToScene(string sceneName)
    {
        nextScene = sceneName;
        StartCoroutine(FadeOut());
    }

    private void GiveGoldOnEnter(string sceneName)
    {
        if (GameSession.Instance == null)
        {
            Debug.LogWarning("⚠️ No GameSession found, cannot grant gold.");
            return;
        }

        int goldAmount;
        if (!sceneGoldRewards.TryGetValue(sceneName, out goldAmount))
        {
            goldAmount = 25;
        }

        GameSession.Instance.AddGold(goldAmount);
        Debug.Log($"💰 Granted {goldAmount} gold for entering {sceneName}");
    }

    private void OnSceneLoadedGrantGold(Scene scene, LoadSceneMode mode)
    {
        GiveGoldOnEnter(scene.name);
        SceneManager.sceneLoaded -= OnSceneLoadedGrantGold;
    }

    private IEnumerator FadeOut()
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            Color c = fadeImage.color;
            c.a = Mathf.Lerp(0, 1, t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        SceneManager.LoadScene(nextScene);
        SceneManager.sceneLoaded += OnSceneLoadedGrantGold;
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            Color c = fadeImage.color;
            c.a = Mathf.Lerp(1, 0, t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }
    }
}
