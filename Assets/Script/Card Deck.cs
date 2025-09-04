using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CardDeck : MonoBehaviour
{
    [Header("Card Distribution Settings")]
    [Range(0, 20)]
    public int swordCount = 5;
    
    [Range(0, 20)]
    public int shieldCount = 5;
    
    [Range(0, 20)]
    public int poisonCount = 5;
    
    [Range(0, 20)]
    public int fateCount = 5;
    
    [Header("Card Prefabs")]
    public GameObject swordCardPrefab;
    public GameObject shieldCardPrefab;
    public GameObject poisonCardPrefab;
    public GameObject fateCardPrefab;
    
    [Header("Deck Display")]
    public bool showDeckInScene = true;
    public Transform deckDisplayParent;
    public Vector3 deckStartPosition = new Vector3(-2f, 0f, 0f);
    public Vector3 cardSpacing = new Vector3(0.1f, 0f, 0f);
    public int maxVisibleCards = 10;
    public float deckCardTransparency = 0.7f;
    
    
    [Header("Deck State")]
    [SerializeField] private List<CardType> currentDeck = new List<CardType>();
    [SerializeField] private int currentCardIndex = 0;
    private List<GameObject> displayedCards = new List<GameObject>();
    
    // Events
    public System.Action<CardType> OnCardDrawn;
    public System.Action OnDeckEmpty;
    public System.Action OnDeckGenerated;
    
    // Properties
    public int RemainingCards => currentDeck.Count - currentCardIndex;
    public bool IsEmpty => currentCardIndex >= currentDeck.Count;
    public int TotalCards => swordCount + shieldCount + poisonCount + fateCount;
    
    void Start()
    {
        GenerateDeck();
    }
    
    /// <summary>
    /// Generates a new deck based on the card distribution settings
    /// </summary>
    public void GenerateDeck()
    {
        if (TotalCards > 20)
        {
            Debug.LogError("Card distribution is invalid! Total cards exceed 20.");
            return;
        }
        
        currentDeck.Clear();
        currentCardIndex = 0;
        
        // Add cards based on distribution
        AddCardsToDeck(CardType.Sword, swordCount);
        AddCardsToDeck(CardType.Shield, shieldCount);
        AddCardsToDeck(CardType.Poison, poisonCount);
        AddCardsToDeck(CardType.Fate, fateCount);
        
        // Shuffle the deck
        ShuffleDeck();
        
        Debug.Log($"Generated deck with {currentDeck.Count} cards. Distribution: Sword({swordCount}), Shield({shieldCount}), Poison({poisonCount}), Fate({fateCount})");
        
        // Update visual display
        if (showDeckInScene)
        {
            UpdateDeckDisplay();
        }
        
        OnDeckGenerated?.Invoke();
    }
    
    /// <summary>
    /// Adds a specific number of cards of a given type to the deck
    /// </summary>
    private void AddCardsToDeck(CardType cardType, int count)
    {
        for (int i = 0; i < count; i++)
        {
            currentDeck.Add(cardType);
        }
    }
    
    /// <summary>
    /// Shuffles the deck using Fisher-Yates algorithm
    /// </summary>
    public void ShuffleDeck()
    {
        for (int i = currentDeck.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CardType temp = currentDeck[i];
            currentDeck[i] = currentDeck[randomIndex];
            currentDeck[randomIndex] = temp;
        }
        
        Debug.Log("Deck shuffled!");
    }
    
    /// <summary>
    /// Draws the next card from the deck
    /// </summary>
    public CardType? DrawCard()
    {
        if (IsEmpty)
        {
            Debug.LogWarning("Cannot draw card - deck is empty!");
            OnDeckEmpty?.Invoke();
            return null;
        }
        
        CardType drawnCard = currentDeck[currentCardIndex];
        currentCardIndex++;
        
        Debug.Log($"Drew card: {drawnCard}. Remaining cards: {RemainingCards}");
        
        OnCardDrawn?.Invoke(drawnCard);
        
        // Update visual display
        if (showDeckInScene)
        {
            UpdateDeckDisplay();
        }
        
        if (IsEmpty)
        {
            OnDeckEmpty?.Invoke();
        }
        
        return drawnCard;
    }
    
    /// <summary>
    /// Draws multiple cards at once
    /// </summary>
    public List<CardType> DrawCards(int count)
    {
        List<CardType> drawnCards = new List<CardType>();
        
        for (int i = 0; i < count && !IsEmpty; i++)
        {
            CardType? card = DrawCard();
            if (card.HasValue)
            {
                drawnCards.Add(card.Value);
            }
        }
        
        return drawnCards;
    }
    
    /// <summary>
    /// Peeks at the next card without drawing it
    /// </summary>
    public CardType? PeekNextCard()
    {
        if (IsEmpty)
        {
            return null;
        }
        
        return currentDeck[currentCardIndex];
    }
    
    /// <summary>
    /// Peeks at multiple cards without drawing them
    /// </summary>
    public List<CardType> PeekNextCards(int count)
    {
        List<CardType> peekedCards = new List<CardType>();
        
        for (int i = 0; i < count && (currentCardIndex + i) < currentDeck.Count; i++)
        {
            peekedCards.Add(currentDeck[currentCardIndex + i]);
        }
        
        return peekedCards;
    }
    
    /// <summary>
    /// Resets the deck to the beginning without regenerating
    /// </summary>
    public void ResetDeck()
    {
        currentCardIndex = 0;
        Debug.Log("Deck reset to beginning");
    }
    
    /// <summary>
    /// Gets the current deck composition (for debugging)
    /// </summary>
    public Dictionary<CardType, int> GetDeckComposition()
    {
        Dictionary<CardType, int> composition = new Dictionary<CardType, int>();
        
        foreach (CardType cardType in currentDeck)
        {
            if (composition.ContainsKey(cardType))
            {
                composition[cardType]++;
            }
            else
            {
                composition[cardType] = 1;
            }
        }
        
        return composition;
    }
    
    /// <summary>
    /// Gets the remaining deck composition (for debugging)
    /// </summary>
    public Dictionary<CardType, int> GetRemainingDeckComposition()
    {
        Dictionary<CardType, int> composition = new Dictionary<CardType, int>();
        
        for (int i = currentCardIndex; i < currentDeck.Count; i++)
        {
            CardType cardType = currentDeck[i];
            if (composition.ContainsKey(cardType))
            {
                composition[cardType]++;
            }
            else
            {
                composition[cardType] = 1;
            }
        }
        
        return composition;
    }
    
    /// <summary>
    /// Creates a card GameObject based on the card type
    /// </summary>
    public GameObject CreateCardGameObject(CardType cardType)
    {
        GameObject prefab = GetCardPrefab(cardType);
        if (prefab != null)
        {
            return Instantiate(prefab);
        }
        
        Debug.LogError($"No prefab found for card type: {cardType}");
        return null;
    }
    
    /// <summary>
    /// Gets the appropriate prefab for a card type
    /// </summary>
    public GameObject GetCardPrefab(CardType cardType)
    {
        switch (cardType)
        {
            case CardType.Sword:
                return swordCardPrefab;
            case CardType.Shield:
                return shieldCardPrefab;
            case CardType.Poison:
                return poisonCardPrefab;
            case CardType.Fate:
                return fateCardPrefab;
            default:
                return null;
        }
    }
    
    /// <summary>
    /// Updates the visual display of the deck in the scene
    /// </summary>
    public void UpdateDeckDisplay()
    {
        if (!showDeckInScene) return;
        
        // Clear existing displayed cards
        ClearDeckDisplay();
        
        // Calculate how many cards to show
        int cardsToShow = Mathf.Min(RemainingCards, maxVisibleCards);
        
        // Create visual representations of remaining cards
        for (int i = 0; i < cardsToShow; i++)
        {
            int deckIndex = currentCardIndex + i;
            if (deckIndex < currentDeck.Count)
            {
                CardType cardType = currentDeck[deckIndex];
                GameObject cardPrefab = GetCardPrefab(cardType);
                
                if (cardPrefab != null)
                {
                    // Calculate position for this card
                    Vector3 cardPosition = deckStartPosition + (cardSpacing * i);
                    
                    // Create the card instance
                    GameObject cardInstance = Instantiate(cardPrefab, cardPosition, Quaternion.identity);
                    
                    // Set parent if specified
                    if (deckDisplayParent != null)
                    {
                        cardInstance.transform.SetParent(deckDisplayParent);
                    }
                    
                    // Add to displayed cards list
                    displayedCards.Add(cardInstance);
                    
                    // Make it slightly transparent to show it's in the deck
                    SetCardTransparency(cardInstance, deckCardTransparency);
                }
            }
        }
        
        Debug.Log($"Updated deck display: showing {cardsToShow} cards");
    }
    
    /// <summary>
    /// Clears all displayed cards from the scene
    /// </summary>
    public void ClearDeckDisplay()
    {
        foreach (GameObject card in displayedCards)
        {
            if (card != null)
            {
                DestroyImmediate(card);
            }
        }
        displayedCards.Clear();
    }
    
    /// <summary>
    /// Sets the transparency of a card
    /// </summary>
    private void SetCardTransparency(GameObject card, float alpha)
    {
        SpriteRenderer[] renderers = card.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers)
        {
            Color color = renderer.color;
            color.a = alpha;
            renderer.color = color;
        }
    }
    
    /// <summary>
    /// Shows the deck in the scene
    /// </summary>
    public void ShowDeck()
    {
        showDeckInScene = true;
        UpdateDeckDisplay();
    }
    
    /// <summary>
    /// Hides the deck from the scene
    /// </summary>
    public void HideDeck()
    {
        showDeckInScene = false;
        ClearDeckDisplay();
    }
    
    // Debug methods
    [ContextMenu("Generate New Deck")]
    private void DebugGenerateDeck()
    {
        GenerateDeck();
    }
    
    [ContextMenu("Draw Next Card")]
    private void DebugDrawCard()
    {
        DrawCard();
    }
    
    [ContextMenu("Shuffle Deck")]
    private void DebugShuffleDeck()
    {
        ShuffleDeck();
    }
    
    [ContextMenu("Print Deck Composition")]
    private void DebugPrintDeckComposition()
    {
        var composition = GetDeckComposition();
        Debug.Log("Full Deck Composition:");
        foreach (var kvp in composition)
        {
            Debug.Log($"{kvp.Key}: {kvp.Value}");
        }
    }
    
    [ContextMenu("Print Remaining Composition")]
    private void DebugPrintRemainingComposition()
    {
        var composition = GetRemainingDeckComposition();
        Debug.Log("Remaining Deck Composition:");
        foreach (var kvp in composition)
        {
            Debug.Log($"{kvp.Key}: {kvp.Value}");
        }
    }
    
    [ContextMenu("Update Deck Display")]
    private void DebugUpdateDeckDisplay()
    {
        UpdateDeckDisplay();
    }
    
    [ContextMenu("Show Deck")]
    private void DebugShowDeck()
    {
        ShowDeck();
    }
    
    [ContextMenu("Hide Deck")]
    private void DebugHideDeck()
    {
        HideDeck();
    }
    
    [ContextMenu("Clear Deck Display")]
    private void DebugClearDeckDisplay()
    {
        ClearDeckDisplay();
    }
}
