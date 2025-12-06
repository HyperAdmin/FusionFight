using UnityEngine;

public class ItemSpawnLocation : MonoBehaviour
{
    [Tooltip("Optional: force a specific prefab at this spot (else manager picks randomly).")]
    public GameObject overrideItemPrefab;
}
