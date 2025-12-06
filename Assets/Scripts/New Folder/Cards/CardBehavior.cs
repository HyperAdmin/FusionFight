using UnityEngine;

public class CardBehavior : MonoBehaviour
{
    [Header("Gameplay Logic")]
    public Cards cardData;

    [Header("Visual")]
    public Sprite cardArt; 

    [HideInInspector]
    public string cardId; 

    [HideInInspector]
    public GameObject OriginalPrefab;

    private BattleManager battle;
    private Player player;
    private EnemyHealth[] enemies;

    void Awake()
    {
        battle = FindObjectOfType<BattleManager>();
        player = FindObjectOfType<Player>();
        enemies = FindObjectsOfType<EnemyHealth>();
    }

    public void InitializeFromPrefab(GameObject prefab)
    {
        OriginalPrefab = prefab;

        var db = GameSession.Instance?.cardDb;
        if (db == null)
        {
            Debug.LogError("[CardBehavior] No CardDatabase found!");
            return;
        }

        cardId = db.IdByPrefab(prefab);

        if (string.IsNullOrEmpty(cardId) && cardData != null)
            cardId = cardData.cardId;

        if (string.IsNullOrEmpty(cardId))
            Debug.LogError($"[CardBehavior] Could not resolve ID for {prefab.name}");
    }

    public void OnCardPlayed()
    {
        if (battle != null && player != null)
            battle.TryPlayCard(cardData, player, enemies);
    }
}
