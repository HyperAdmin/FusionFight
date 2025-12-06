using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Card Definition")]
public class CardDefinition : ScriptableObject
{
    [Header("Identity")]
    public string id;
    public string displayName;

    [Header("Visual")]
    public Sprite icon;
    public GameObject prefab;

    [Header("Gameplay Data")]
    public CardType type;
    public int value;
    public int cost;
    public float corruptionChance;
}
