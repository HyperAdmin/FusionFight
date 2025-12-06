using UnityEngine;
using UnityEngine.UI;

public class CardFusionSlot : MonoBehaviour
{
    [Header("Visuals")]
    public Image iconImage;
    public Button selectButton;
    private string currentCardId;

    private CardCombiner combiner;
    private CardSelectionUI selectionUI;
    private int slotIndex;
    private bool initialized = false;

    public void Init(CardCombiner combiner, CardSelectionUI selectionUI, int slotIndex)
    {
        this.combiner = combiner;
        this.selectionUI = selectionUI;
        this.slotIndex = slotIndex;
        initialized = true;

        if (selectButton != null)
            selectButton.onClick.AddListener(OpenSelection);
    }

    public void SetCard(string cardId)
    {
        currentCardId = cardId;

        if (iconImage == null)
        {
            Debug.LogError($"{name}: Missing iconImage reference!");
            return;
        }

        Sprite sprite = null;
        if (selectionUI != null)
            sprite = selectionUI.GetCardSprite(cardId);
        else
        {
            var db = GameSession.Instance?.cardDb;
            if (db != null)
            {
                var def = db.GetCardDefinitionById(cardId);
                if (def != null) sprite = def.icon;
            }
        }

        iconImage.sprite = sprite;
        iconImage.enabled = true;
        if (sprite == null)
            iconImage.color = Color.gray;

        if (combiner != null)
            combiner.AssignSlotCard(slotIndex, cardId);
    }


    public string GetCardId() => currentCardId;

    public void ClearSlot()
    {
        currentCardId = null;
        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
        }
    }

    private void OpenSelection()
    {
        if (!initialized || selectionUI == null) return;
        selectionUI.Open(this);
    }
    public void SetInteractable(bool value)
    {
        if (selectButton != null)
            selectButton.interactable = value;
    }
}
