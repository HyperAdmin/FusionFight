using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class CardSelectionUI : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip select;

    [Header("UI References")]
    public GameObject cardFuseSlotPrefab;
    public RectTransform spawnParent;

    private CardFusionSlot activeSlot;
    private readonly List<GameObject> spawnedSlots = new();

    void Start()
    {
        gameObject.SetActive(false);
    }

    public void Open(CardFusionSlot slot)
    {
        activeSlot = slot;
        gameObject.SetActive(true);

        if (audioSource && select)
            audioSource.PlayOneShot(select);

        RefreshList();
    }

    private void RefreshList()
    {
        foreach (var obj in spawnedSlots)
            Destroy(obj);
        spawnedSlots.Clear();

        var db = GameSession.Instance.cardDb;

        var deckMgr = FindObjectOfType<PlayerDeckManager>();
        if (deckMgr == null)
        {
            Debug.LogError("❌ No PlayerDeckManager found in scene!");
            return;
        }

        var deckIds = deckMgr.deckIds;

        if (db == null || deckIds == null || deckIds.Count == 0)
        {
            Debug.Log("⚠️ CardSelectionUI: No CardDatabase or deck IDs.");
            return;
        }

        Dictionary<string, int> cardCounts = new Dictionary<string, int>();
        foreach (string id in deckIds)
        {
            if (cardCounts.ContainsKey(id))
                cardCounts[id]++;
            else
                cardCounts[id] = 1;
        }

        float slotWidth = 220f;
        float spacing = 40f;
        int perRow = Mathf.Max(1, Mathf.FloorToInt(Screen.width / (slotWidth + spacing)));

        int index = 0;

        foreach (var kvp in cardCounts)
        {
            string id = kvp.Key;
            int copies = kvp.Value;

            CardDefinition def = db.GetCardDefinitionById(id);
            if (def == null)
            {
                Debug.LogWarning($"⚠️ No CardDefinition found for '{id}'");
                continue;
            }

            GameObject slotObj = Instantiate(cardFuseSlotPrefab, spawnParent);
            slotObj.transform.localScale = Vector3.one;
            spawnedSlots.Add(slotObj);

            RectTransform rt = slotObj.GetComponent<RectTransform>();
            int row = index / perRow;
            int col = index % perRow;

            float totalWidth = (perRow - 1) * (slotWidth + spacing);
            float startX = -totalWidth / 2f;

            float x = startX + col * (slotWidth + spacing);
            float y = -row * 280f;
            rt.anchoredPosition = new Vector2(x, y);

            var ui = slotObj.GetComponent<CardFusionChoice>();
            if (ui != null)
            {
                ui.Setup(
                    def.icon,
                    def.displayName,
                    copies,
                    () => OnCardChosen(id)
                );
            }

            index++;
        }
    }


    private void OnCardChosen(string id)
    {
        if (activeSlot != null)
            activeSlot.SetCard(id);

        if (audioSource && select)
            audioSource.PlayOneShot(select);

        gameObject.SetActive(false);
    }

    public Sprite GetCardSprite(string cardId)
    {
        var db = GameSession.Instance?.cardDb;
        if (db == null) return null;

        CardDefinition def = db.GetCardDefinitionById(cardId);
        return def != null ? def.icon : null;
    }
}
