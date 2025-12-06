using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Cards/Card Database")]
public class CardDatabase : ScriptableObject
{
    public List<CardDefinition> cards = new();

    public GameObject PrefabById(string id)
    {
        var def = cards.Find(c => c.id == id);
        return def != null ? def.prefab : null;
    }

    public string IdByPrefab(GameObject prefab)
    {
        var def = cards.Find(c => c.prefab == prefab);
        return def != null ? def.id : null;
    }

    public CardDefinition GetCardDefinitionById(string id)
    {
        return cards.Find(c => c.id == id);
    }
}
