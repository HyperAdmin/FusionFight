using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private List<GameSession.ConsumableStack> items = new();

    public void AddItem(string id, int count = 1, Sprite icon = null)
    {
        var existing = items.Find(x => x.id == id);
        if (existing == null)
            items.Add(new GameSession.ConsumableStack { id = id, count = count, icon = icon });
        else
            existing.count += count;
    }


    public bool UseItem(string id)
    {
        var existing = items.Find(x => x.id == id);
        if (existing == null || existing.count <= 0)
            return false;

        if (GameSession.Instance != null && GameSession.Instance.UseConsumable(id))
        {
            existing.count--;
            return true;
        }
        return false;
    }

    public void ClearItems() => items.Clear();
    public List<GameSession.ConsumableStack> GetAllItems() => new(items);
}
