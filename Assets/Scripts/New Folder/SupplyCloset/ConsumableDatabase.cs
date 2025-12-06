using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Consumable Database")]
public class ConsumableDatabase : ScriptableObject
{
    public List<ConsumableDefinition> consumables = new();

    private Dictionary<string, ConsumableDefinition> _byId;

    void OnEnable()
    {
        _byId = new Dictionary<string, ConsumableDefinition>();
        foreach (var def in consumables)
        {
            if (def != null && !string.IsNullOrEmpty(def.id))
                _byId[def.id] = def;
        }
    }

    public ConsumableDefinition GetById(string id)
    {
        if (_byId == null) OnEnable();
        return _byId.TryGetValue(id, out var def) ? def : null;
    }
}
