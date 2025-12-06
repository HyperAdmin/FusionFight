using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DVDLogoBouncer : MonoBehaviour
{
    [Header("References")]
    public RectTransform logo;
    public float speed = 300f;
    public bool changeColorOnBounce = true;

    private Vector2 direction;
    private Canvas canvas;
    private Vector2 canvasSize;

    void Start()
    {
        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("❌ DVDLogoBouncer: No Canvas found!");
            enabled = false;
            return;
        }

        direction = new Vector2(Random.value > 0.5f ? 1 : -1, Random.value > 0.5f ? 1 : -1).normalized;

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        canvasSize = canvasRect.rect.size;
    }

    void Update()
    {
        if (logo == null) return;

        logo.anchoredPosition += direction * speed * Time.deltaTime;

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        Vector2 pos = logo.anchoredPosition;
        Vector2 logoHalfSize = logo.rect.size / 2f;

        if (pos.x + logoHalfSize.x >= canvasRect.rect.width / 2f || pos.x - logoHalfSize.x <= -canvasRect.rect.width / 2f)
        {
            direction.x *= -1;
            if (changeColorOnBounce) RandomizeColor();
        }

        if (pos.y + logoHalfSize.y >= canvasRect.rect.height / 2f || pos.y - logoHalfSize.y <= -canvasRect.rect.height / 2f)
        {
            direction.y *= -1;
            if (changeColorOnBounce) RandomizeColor();
        }

        logo.anchoredPosition = pos;
    }

    private void RandomizeColor()
    {
        var img = logo.GetComponent<Image>();
        var text = logo.GetComponent<TextMeshProUGUI>();

        if (img != null)
            img.color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
        else if (text != null)
            text.color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
    }
}
