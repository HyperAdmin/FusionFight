using UnityEngine;

[ExecuteAlways]
public class MatchSiblingRect : MonoBehaviour
{
    public RectTransform target;

    void LateUpdate()
    {
        if (target == null) return;

        RectTransform rt = GetComponent<RectTransform>();

        rt.anchorMin = target.anchorMin;
        rt.anchorMax = target.anchorMax;
        rt.pivot = target.pivot;
        rt.anchoredPosition = target.anchoredPosition;
        rt.sizeDelta = target.sizeDelta;
        rt.offsetMin = target.offsetMin;
        rt.offsetMax = target.offsetMax;
    }
}
