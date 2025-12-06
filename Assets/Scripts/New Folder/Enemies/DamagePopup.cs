using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    public TextMeshProUGUI textMesh;
    public float moveSpeed = 1f;
    public float fadeSpeed = 2f;
    public float lifetime = 1f;

    private Color textColor;
    private float timer;

    void Awake()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Canvas popupCanvas = gameObject.AddComponent<Canvas>();
            popupCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            popupCanvas.sortingOrder = 1000;
        }
    }
    public void Setup(int damageAmount, Color color)
    {
        textMesh.text = damageAmount.ToString();
        textMesh.color = color;
        textColor = color;
    }

    void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            textColor.a -= fadeSpeed * Time.deltaTime;
            textMesh.color = textColor;
            if (textColor.a <= 0f)
                Destroy(gameObject);
        }
    }
    public static void Create(Vector3 worldPosition, int amount, DamageType type)
    {
        Canvas[] canvases = GameObject.FindObjectsOfType<Canvas>();
        Canvas targetCanvas = null;

        foreach (Canvas c in canvases)
        {
            if (c.name.Contains("Pause")) continue;
            if (c.name.Contains("CanvasUI") || c.sortingOrder >= 1)
            {
                targetCanvas = c;
                break;
            }
        }

        if (targetCanvas == null)
        {
            targetCanvas = new GameObject("PopupCanvas").AddComponent<Canvas>();
            targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            targetCanvas.sortingOrder = 999;
            DontDestroyOnLoad(targetCanvas.gameObject);
        }

        GameObject prefab = Resources.Load<GameObject>("DamagePopup");
        if (prefab == null)
        {
            Debug.LogError("DamagePopup prefab not found in Resources!");
            return;
        }

        GameObject popup = GameObject.Instantiate(prefab, targetCanvas.transform);

        RectTransform popupRect = popup.GetComponent<RectTransform>();
        RectTransform canvasRect = targetCanvas.GetComponent<RectTransform>();

        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
        Vector2 anchoredPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPos,
            targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCanvas.worldCamera,
            out anchoredPos
        );

        popupRect.anchoredPosition = anchoredPos;

        DamagePopup dp = popup.GetComponent<DamagePopup>();
        dp.Setup(amount, DamageColorMap.GetColor(type));
    }
}
