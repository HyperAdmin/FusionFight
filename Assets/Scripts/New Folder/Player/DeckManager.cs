using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeckManager : MonoBehaviour
{
    [Header("Runtime Lists (battle only)")]
    public List<string> deckIds = new();
    public List<string> discardIds = new();

    public List<GameObject> deck = new();
    public List<GameObject> discardPile = new();
    public int maxHandSize = 8;

    [Header("References")]
    public HandManager handManager;

    [Tooltip("These prefabs are the pool used for reward selection")]
    public List<GameObject> baseElementCards = new();

    public List<string> battleDeckSnapshot = new();

    void Awake()
    {
        var session = GameSession.Instance;
        if (session == null) return;

        battleDeckSnapshot = new List<string>(session.Data.deck.deckIds);

        deckIds = new List<string>(battleDeckSnapshot);
        deck.Clear();

        foreach (string id in deckIds)
        {
            var prefab = session.cardDb.PrefabById(id);
            if (prefab != null)
                deck.Add(prefab);
        }

        discardIds.Clear();
        discardPile.Clear();

        Debug.Log($"[DeckManager] Battle snapshot initialized with {deckIds.Count} cards.");
    }


    public void StartNewEncounter()
    {
        string scene = SceneManager.GetActiveScene().name.ToLower();
        if (scene.Contains("shop"))
        {
            Debug.Log("[PlayerDeckManager] Shop scene — no encounter started.");
            return;
        }

        Shuffle(deck);
        DrawCards(maxHandSize);
    }

    public void AddRewardCard(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            Debug.LogError("[DeckManager] Tried to add EMPTY card ID!");
            return;
        }

        battleDeckSnapshot.Add(id);
        Debug.Log($"[DeckManager] Reward added: {id}");
    }


    public void ReshuffleAllCardsToDeck()
    {
        deckIds = new List<string>(battleDeckSnapshot);

        deck.Clear();
        foreach (string id in deckIds)
        {
            var prefab = GameSession.Instance.cardDb.PrefabById(id);
            if (prefab != null)
                deck.Add(prefab);
        }

        discardIds.Clear();
        discardPile.Clear();

        foreach (Transform t in handManager.cards)
            Destroy(t.gameObject);
        handManager.cards.Clear();

        Shuffle(deck);

        Debug.Log($"[DeckManager] Reshuffled full deck. Total cards now: {deckIds.Count}");
    }

    public void SaveSnapshotToGameSession()
    {
        var session = GameSession.Instance;
        if (session == null)
        {
            Debug.LogError("❌ Cannot save deck — no GameSession found!");
            return;
        }

        session.Data.deck.deckIds = new List<string>(battleDeckSnapshot);
        session.Save();

        Debug.Log($"[DeckManager] Saved snapshot to GameSession ({battleDeckSnapshot.Count} cards).");
    }


    public void DrawCards(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (handManager.cards.Count >= maxHandSize)
                break;

            if (deck.Count == 0)
            {
                if (discardPile.Count > 0)
                {
                    deck.AddRange(discardPile);
                    discardPile.Clear();
                    Shuffle(deck);
                    discardIds.Clear();
                }
                else
                {
                    Debug.Log("[DeckManager] Deck empty — cannot draw.");
                    break;
                }
            }

            int rand = Random.Range(0, deck.Count);
            GameObject prefab = deck[rand];
            deck.RemoveAt(rand);

            GameObject cardGO = Instantiate(prefab, handManager.transform);
            var behavior = cardGO.GetComponent<CardBehavior>();
            if (behavior != null)
                behavior.InitializeFromPrefab(prefab);

            handManager.cards.Add(cardGO.transform);
        }
    }

    public void DiscardCard(GameObject prefab)
    {
        string id = GameSession.Instance.cardDb.IdByPrefab(prefab);

        if (!string.IsNullOrEmpty(id) && !discardIds.Contains(id))
            discardIds.Add(id);

        discardPile.Add(prefab);
    }

    public void Shuffle(List<GameObject> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }

    public void AddCardById(string id)
    {
        battleDeckSnapshot.Add(id);

        deckIds.Add(id);

        var session = GameSession.Instance;
        if (session != null)
            session.Data.deck.deckIds.Add(id);

        Debug.Log($"[DeckManager] Added card by ID: {id} (persisted)");
    }


    public void RemoveCardById(string id)
    {
        battleDeckSnapshot.Remove(id);
        deckIds.Remove(id);

        var prefab = GameSession.Instance.cardDb.PrefabById(id);
        if (prefab != null)
            deck.Remove(prefab);

        var session = GameSession.Instance;
        if (session != null)
            session.Data.deck.deckIds.Remove(id);

        Debug.Log($"[DeckManager] Removed card '{id}' (persisted).");
    }
}
