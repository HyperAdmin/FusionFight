using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ShopSceneSlider : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip slide;

    [Header("UI References")]
    public RectTransform viewContainer;
    public List<RectTransform> shopPanels;
    public Button leftButton;
    public Button rightButton;

    [Header("Slide Settings")]
    public float slideDuration = 0.45f;
    public float slideDistance = 1920f;

    private bool isSliding = false;
    private int currentIndex = 0;

    void Start()
    {
        if (shopPanels.Count != 2)
        {
            Debug.LogError("ShopSceneSlider requires EXACTLY 2 panels!");
            return;
        }

        PositionPanels();
        leftButton.onClick.AddListener(() => Slide(-1));
        rightButton.onClick.AddListener(() => Slide(1));
    }

    void Slide(int dir)
    {
        if (isSliding) return;
        isSliding = true;

        audioSource.PlayOneShot(slide);
        StartCoroutine(SlideCoroutine(dir));
    }

    IEnumerator SlideCoroutine(int dir)
    {
        int nextIndex = 1 - currentIndex;
        RectTransform current = shopPanels[currentIndex];
        RectTransform next = shopPanels[nextIndex];

        next.anchoredPosition = new Vector2(dir > 0 ? slideDistance : -slideDistance, 0);

        Vector2 startA = current.anchoredPosition;
        Vector2 endA = new Vector2(dir > 0 ? -slideDistance : slideDistance, 0);

        Vector2 startB = next.anchoredPosition;
        Vector2 endB = Vector2.zero;

        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / slideDuration);
            float smooth = t * t * (3f - 2f * t);

            current.anchoredPosition = Vector2.Lerp(startA, endA, smooth);
            next.anchoredPosition = Vector2.Lerp(startB, endB, smooth);

            yield return null;
        }

        current.anchoredPosition = endA;
        next.anchoredPosition = Vector2.zero;

        currentIndex = nextIndex;
        PositionPanels();

        isSliding = false;
    }

    void PositionPanels()
    {
        shopPanels[currentIndex].anchoredPosition = Vector2.zero;
        shopPanels[1 - currentIndex].anchoredPosition = new Vector2(slideDistance, 0);
    }
}
