using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HandManager : MonoBehaviour
{
    public Transform leftPoint;
    public Transform rightPoint;
    public float arcHeight = 1.5f;
    public List<Transform> cards;

    private bool skipLayout = false;

    void Start()
    {
        // Disable hand layout in Shop scenes
        string scene = SceneManager.GetActiveScene().name.ToLower();
        if (scene.Contains("shop"))
        {
            skipLayout = true;
            Debug.Log("[HandManager] Shop scene detected — skipping hand layout.");
        }
    }

    void UpdateHandLayout()
    {
        if (skipLayout) return; // ✅ don’t do anything if in shop

        int count = cards.Count;
        Vector3 center = (leftPoint.position + rightPoint.position) / 2f;
        float width = Vector3.Distance(leftPoint.position, rightPoint.position);
        Vector3 dir = (rightPoint.position - leftPoint.position).normalized;
        Vector3 up = Vector3.up;

        for (int i = 0; i < count; i++)
        {
            float t = count == 1 ? 0.5f : (float)i / (count - 1);
            Vector3 flatPos = Vector3.Lerp(leftPoint.position, rightPoint.position, t);

            // Arc offset
            float curveAmount = Mathf.Sin(t * Mathf.PI) * arcHeight;
            Vector3 arcOffset = Vector3.up * curveAmount;

            Vector3 finalPos = flatPos + arcOffset;

            // Just tilt slightly left/right
            float angle = Mathf.Lerp(15f, -15f, t);

            cards[i].GetComponent<CardInteraction>().SetBasePosition(finalPos, angle);
        }
    }

    void LateUpdate()
    {
        if (!skipLayout)
            UpdateHandLayout();
    }
}
