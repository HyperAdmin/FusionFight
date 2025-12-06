using UnityEngine;
using UnityEngine.UI;

public class RewardCardUI : MonoBehaviour
{
    public AudioSource clickSound;

    [Header("UI")]
    public Image cardImage;
    public Transform cardDisplaySlot;

    private string cardId;
    private System.Action<string> onSelected;
    private GameObject visualCardInstance;
    private Button button;

    public void Setup(GameObject prefab, System.Action<string> callback)
    {
        if (prefab == null)
        {
            Debug.LogError("❌ RewardCardUI.Setup received NULL prefab!");
            return;
        }

        var db = GameSession.Instance.cardDb;
        if (db == null)
        {
            Debug.LogError("❌ No CardDatabase in GameSession!");
            return;
        }

        string resolvedId = db.IdByPrefab(prefab);
        if (string.IsNullOrEmpty(resolvedId))
        {
            Debug.LogError($"❌ Card prefab '{prefab.name}' not found in CardDatabase!");
            return;
        }

        cardId = resolvedId;
        onSelected = callback;

        var def = db.GetCardDefinitionById(cardId);
        if (def != null && cardImage != null)
            cardImage.sprite = def.icon;

        if (button == null)
            button = GetComponent<Button>();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);

        if (visualCardInstance != null)
            Destroy(visualCardInstance);

        if (cardDisplaySlot != null)
        {
            visualCardInstance = Instantiate(prefab, cardDisplaySlot);
            visualCardInstance.transform.localPosition = Vector3.zero;
            visualCardInstance.transform.localScale = Vector3.one * 1.5f;

            var interact = visualCardInstance.GetComponent<CardInteraction>();
            if (interact != null)
                interact.enabled = false;
        }
    }

    private void OnClick()
    {
        clickSound?.Play();

        if (string.IsNullOrEmpty(cardId))
        {
            Debug.LogError("❌ RewardCardUI.OnClick(): cardId was EMPTY!");
            return;
        }

        onSelected?.Invoke(cardId);

        button.interactable = false;

        if (visualCardInstance != null)
            Destroy(visualCardInstance);
    }
}
