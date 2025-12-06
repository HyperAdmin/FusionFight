using UnityEngine;

[CreateAssetMenu(menuName = "Game/Consumable")]
public class ConsumableDefinition : ScriptableObject
{
    [Header("Identity")]
    public string id;
    public string displayName;
    public Sprite icon;
    public GameObject prefab;

    [Header("Gameplay")]
    public string description;
    public int healAmount;
    public int blockAmount;
    public int turretCount;
}