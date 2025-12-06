using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopCardSlot : MonoBehaviour
{
    [Header("UI References")]
    public Image iconImage;
    public TextMeshProUGUI costText;
    public Button buyButton;

    private CardDefinition cardDef;
    private int cardCost;
    private System.Action<CardDefinition, int> onBuy;

    public void Setup(CardDefinition def, int cost, System.Action<CardDefinition, int> onBuyCallback)
    {
        cardDef = def;
        cardCost = cost;
        onBuy = onBuyCallback;

        if (iconImage) iconImage.sprite = def.icon;
        if (costText) costText.text = $"{cost}g";

        if (buyButton)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(BuyCard);
        }
    }

    private void BuyCard()
    {
        onBuy?.Invoke(cardDef, cardCost);
    }
}
