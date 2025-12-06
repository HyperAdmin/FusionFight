using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardCombiner : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip Fuse;
    public AudioClip FuseFail;

    [Header("References")]
    public CardCombinationDatabase combinationDb;
    public GameSession gameSession;
    public PlayerDeckManager deckManager;
    public CardFusionSlot slotA;
    public CardFusionSlot slotB;
    public Button combineButton;
    public CardSelectionUI selectionUI;

    private string selectedCardA;
    private string selectedCardB;
    public CardFusionSlot resultSlot;
    public float resultDisplayTime = 2.5f;


    void Awake()
    {
        if (gameSession == null)
            gameSession = FindObjectOfType<GameSession>();
    }

    void Start()
    {
        slotA.Init(this, selectionUI, 0);
        slotB.Init(this, selectionUI, 1);

        if (combineButton != null)
            combineButton.onClick.AddListener(TryCombine);

        UpdateCombineButton();
    }

    public void AssignSlotCard(int slotIndex, string cardId)
    {
        if (slotIndex == 0) selectedCardA = cardId;
        else selectedCardB = cardId;
        UpdateCombineButton();
    }

    private void UpdateCombineButton()
    {
        combineButton.interactable =
            !string.IsNullOrEmpty(slotA.GetCardId()) &&
            !string.IsNullOrEmpty(slotB.GetCardId());
    }

    public void TryCombine()
    {
        selectedCardA = slotA.GetCardId();
        selectedCardB = slotB.GetCardId();

        if (string.IsNullOrEmpty(selectedCardA) || string.IsNullOrEmpty(selectedCardB))
        {
            Debug.Log("Need two cards selected to combine!");
            audioSource.PlayOneShot(FuseFail);
            return;
        }

        var rule = combinationDb.GetCombination(selectedCardA, selectedCardB);
        if (rule == null)
        {
            Debug.Log("❌ Invalid combination.");
            audioSource.PlayOneShot(FuseFail);
            return;
        }

        if (!gameSession.HasEnoughGold(rule.cost))
        {
            Debug.Log("❌ Not enough gold!");
            audioSource.PlayOneShot(FuseFail);
            return;
        }

        gameSession.SpendGold(rule.cost);

        deckManager.RemoveCardById(selectedCardA);
        deckManager.RemoveCardById(selectedCardB);
        deckManager.AddCardById(rule.result);

        gameSession.Data.deck.deckIds = new List<string>(deckManager.battleDeckSnapshot);
        gameSession.Save();

        GameSession.Instance.DiscoverCard(rule.result);



        Debug.Log($"✅ Combined {selectedCardA} + {selectedCardB} -> {rule.result} (-{rule.cost}g)");

        audioSource.PlayOneShot(Fuse);
        ShowResultCard(rule.result);

        slotA.ClearSlot();
        slotB.ClearSlot();
        UpdateCombineButton();
    }

    private void ShowResultCard(string cardId)
    {
        if (resultSlot == null)
        {
            Debug.LogWarning("Result slot not assigned!");
            return;
        }

        resultSlot.SetCard(cardId);

        StartCoroutine(ClearResultAfterDelay());
    }

    private System.Collections.IEnumerator ClearResultAfterDelay()
    {
        yield return new WaitForSeconds(resultDisplayTime);
        resultSlot.ClearSlot();
    }

}
