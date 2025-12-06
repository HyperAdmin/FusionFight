using System.Transactions;
using UnityEngine;

public class CardTargetingManager : MonoBehaviour
{
    public static CardTargetingManager Instance;

    private Cards pendingCard;
    private CardInteraction cardSource;
    private Player player;
    private EnemyHealth[] enemies;

    private EnemyHealth selectedEnemy;

    void Awake()
    {
        Instance = this;
    }

    [System.Obsolete]
    public void StartTargeting(CardInteraction source, Cards cardToPlay, Player currentPlayer)
    {
        cardSource = source;
        pendingCard = cardToPlay;
        player = currentPlayer;
        enemies = FindObjectsOfType<EnemyHealth>();

        foreach (var enemy in enemies)
        {
            if (enemy.IsAlive())
                enemy.Highlight(true);
        }

        Debug.Log("Select an enemy to target...");
    }

    [System.Obsolete]
    public void SelectEnemy(EnemyHealth selected)
    {
        if (pendingCard == null || selected == null)
            return;

        foreach (var enemy in enemies)
            enemy.Highlight(false);

        selectedEnemy = selected;

        BattleManager battle = FindObjectOfType<BattleManager>();
        if (battle != null)
        {
            bool played = battle.TryPlayCard(pendingCard, player, new EnemyHealth[] { selected });
            if (!played)
            {
                Debug.Log("Not enough energy to play this card.");
                CancelTargeting();
                return;
            }
        }

        if (cardSource != null)
        {
            GameObject cardGO = cardSource.gameObject;
            CardBehavior behavior = cardGO.GetComponent<CardBehavior>();

            if (behavior != null && behavior.OriginalPrefab != null)
            {
                PlayerDeckManager deckManager = FindObjectOfType<PlayerDeckManager>();
                if (deckManager != null)
                {
                    deckManager.DiscardCard(behavior.OriginalPrefab);
                }
            }

            HandManager hand = FindObjectOfType<HandManager>();
            if (hand != null && hand.cards.Contains(cardGO.transform))
                hand.cards.Remove(cardGO.transform);

            Destroy(cardGO);
        }

        cardSource = null;
        pendingCard = null;
        selectedEnemy = null;
    }

    public Transform getTargetTransform()
    {
        return selectedEnemy != null ? selectedEnemy.transform : null;
    }

    public bool IsTargeting() => pendingCard != null;

    public void CancelTargeting()
    {
        if (enemies != null)
        {
            foreach (var enemy in enemies)
            {
                enemy.Highlight(false);
            }
        }

        pendingCard = null;
        cardSource = null;
        selectedEnemy = null;
    }
}
