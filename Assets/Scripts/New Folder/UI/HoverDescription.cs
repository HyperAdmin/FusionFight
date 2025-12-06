using UnityEngine;
using UnityEngine.EventSystems;

public class HoverDescription : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [TextArea(2, 4)]
    public string description = "Default description text.";

    private bool isMouseOver = false;

    void Update()
    {
        if (isMouseOver && TooltipManager.Instance != null && !TooltipManager.Instance.gameObject.activeSelf)
        {
            TooltipManager.Instance.ShowTooltip(description, transform.position);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        TooltipManager.Instance?.ShowTooltip(description, transform.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        TooltipManager.Instance?.HideTooltip();
    }

    void OnMouseEnter()
    {
        isMouseOver = true;
        TooltipManager.Instance?.ShowTooltip(description, transform.position);
    }

    void OnMouseExit()
    {
        isMouseOver = false;
        TooltipManager.Instance?.HideTooltip();
    }
}
