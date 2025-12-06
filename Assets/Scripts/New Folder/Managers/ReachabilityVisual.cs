using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ReachabilityVisual : MonoBehaviour
{
    public Node node;
    public float disabledAlpha = 0.35f;

    SpriteRenderer[] srs;
    Collider2D col;

    void Awake()
    {
        srs = GetComponentsInChildren<SpriteRenderer>(true);
        col = GetComponent<Collider2D>();
    }

    public void SetReachable(bool reachable)
    {
        if (col) col.enabled = reachable;
        if (srs != null)
        {
            foreach (var sr in srs)
            {
                var c = sr.color;
                c.a = reachable ? 1f : disabledAlpha;
                sr.color = c;
            }
        }
    }

    void OnEnable()
    {
        SetReachable(false);
    }
}
