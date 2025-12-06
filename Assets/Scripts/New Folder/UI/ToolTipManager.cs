using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;
    public RectTransform backgroundRect;
    public Vector2 screenOffset = new Vector2(0f, 50f);

    private Canvas canvas;

    void Awake()
    {
        Instance = this;
        canvas = GetComponentInParent<Canvas>();
        HideTooltip();
    }
    public void ShowTooltip(string description, Vector3 worldPosition)
    {
        tooltipPanel.SetActive(true);
        tooltipText.text = description;

        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
        tooltipPanel.transform.position = screenPos + screenOffset;

        LayoutRebuilder.ForceRebuildLayoutImmediate(backgroundRect);
    }

    public void HideTooltip()
    {
        if (tooltipPanel == null)
        {
            Debug.LogWarning("[Tooltip] Tried to hide tooltip, but tooltipPanel is missing (scene reload?)");
            return;
        }

        if (tooltipPanel.activeSelf)
            tooltipPanel.SetActive(false);
    }

}
