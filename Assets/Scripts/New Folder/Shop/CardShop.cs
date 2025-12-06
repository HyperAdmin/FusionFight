using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ShopCardController : MonoBehaviour
{
    [System.Serializable]
    public class ShopCardSlotRefs
    {
        public Image iconImage;
        public TextMeshProUGUI costText;
        public Button buyButton;

        [HideInInspector] public CardDefinition assignedCard;
        [HideInInspector] public int cost;
    }

    [Header("UI References")]
    public List<ShopCardSlotRefs> cardSlots = new();
    public TextMeshProUGUI goldText;

    [Header("Shop Settings")]
    public int baseCost = 20;
    public float costMultiplier = 1.0f;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f);
        RefreshShop();
    }


    public void RefreshShop()
    {
        var session = GameSession.Instance;
        if (session == null)
        {
            Debug.LogError("[ShopCardController] No GameSession found!");
            return;
        }

        if (goldText)
            goldText.text = $"{session.GetGold()}g";

        var discovered = session.GetDiscoveredCards();

        foreach (var c in discovered)
            Debug.Log($"[ShopCardController] Discovered card: {c.displayName} ({c.id})");

        if (discovered.Count == 0)
        {
            Debug.Log("[ShopCardController] No discovered cards available.");
            foreach (var slot in cardSlots)
            {
                if (slot.costText) slot.costText.text = "";
                if (slot.iconImage) slot.iconImage.enabled = false;
                if (slot.buyButton) slot.buyButton.interactable = false;
            }
            return;
        }

        for (int i = 0; i < cardSlots.Count; i++)
        {
            var slot = cardSlots[i];
            if (i < discovered.Count)
            {
                var card = discovered[i];
                int cost = Mathf.RoundToInt(baseCost * costMultiplier);

                slot.assignedCard = card;
                slot.cost = cost;

                if (slot.iconImage) { slot.iconImage.sprite = card.icon; slot.iconImage.enabled = true; }
                if (slot.costText) slot.costText.text = $"{cost}g";

                if (slot.buyButton)
                {
                    slot.buyButton.onClick.RemoveAllListeners();
                    slot.buyButton.onClick.AddListener(() => OnBuyCard(slot));
                    slot.buyButton.interactable = session.HasEnoughGold(cost);
                }
            }
            else
            {
                if (slot.iconImage) slot.iconImage.enabled = false;
                if (slot.costText) slot.costText.text = "";
                if (slot.buyButton) slot.buyButton.interactable = false;
            }
        }
    }

    private void OnBuyCard(ShopCardSlotRefs slot)
    {
        if (slot.assignedCard == null) return;

        var session = GameSession.Instance;
        var deck = FindObjectOfType<PlayerDeckManager>();
        if (!session.HasEnoughGold(slot.cost))
        {
            Debug.Log("❌ Not enough gold to buy card!");
            return;
        }

        session.SpendGold(slot.cost);
        Debug.Log($"✅ Bought '{slot.assignedCard.displayName}' for {slot.cost} gold.");

        RefreshShop();
    }
}
