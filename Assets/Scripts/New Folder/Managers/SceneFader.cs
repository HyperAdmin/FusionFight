using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    [Header("UI")]
    public Image fadeImage;
    [Header("Timing")]
    public float fadeOutDuration = 0.75f;
    public float fadeInDuration  = 0.75f;

    void Awake()
    {
        if (fadeImage != null)
        {
            var c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
        }
        DontDestroyOnLoad(gameObject);
    }

    public void FadeToScene(string sceneName)
    {
        if (!gameObject.activeInHierarchy) return;
        StartCoroutine(FadeAndLoad(sceneName));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        yield return StartCoroutine(Fade(0f, 1f, fadeOutDuration));

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        while (!op.isDone) yield return null;

        yield return null;
        yield return StartCoroutine(Fade(1f, 0f, fadeInDuration));
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        if (fadeImage == null || duration <= 0f)
        {
            if (fadeImage != null)
            {
                var c = fadeImage.color;
                c.a = to;
                fadeImage.color = c;
            }
            yield break;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / duration);
            var c = fadeImage.color;
            c.a = a;
            fadeImage.color = c;
            yield return null;
        }
        var c2 = fadeImage.color;
        c2.a = to;
        fadeImage.color = c2;
    }
}
