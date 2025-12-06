using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardFusionChoice : MonoBehaviour
{
    public Image cardImage;
    public TMP_Text cardCount;
    public Button selectButton;

    public void Setup(Sprite icon, string name, int count, System.Action onSelect)
    {
        cardImage.sprite = icon;
        cardCount.text = "x" + count;
        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() =>
        {
            onSelect?.Invoke();

            var selectionUI = GetComponentInParent<CardSelectionUI>();
            if (selectionUI != null)
                selectionUI.gameObject.SetActive(false);

            Debug.Log("✅ Card selected — selection UI closed.");
        });
    }
}
