using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class NodeClick : MonoBehaviour
{
    private Node node;

    void Awake()
    {
        node = GetComponent<Node>();
    }

    void OnMouseDown()
    {
        if (!enabled || node == null) return;

        if (MapProgression.Instance != null && MapProgression.Instance.IsReachable(node))
            MapProgression.Instance.MoveTo(node);
    }

    void OnMouseEnter()
    {
        if (MapProgression.Instance && MapProgression.Instance.IsReachable(node))
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
