using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class HandCard : MonoBehaviour
{
    [Header("Hand Settings")]
    public int maxHandSize = 7;
    public Vector3 handStartPosition = new Vector3(-3f, -2f, 0f);
    public Vector3 cardSpacing = new Vector3(0.8f, 0f, 0f);
    public float handCardTransparency = 1f;
    
    [Header("Hand Display")]
    public Transform handDisplayParent;
    public bool showHandInScene = true;
    
    [Header("Played Cards Display")]
    public Transform playedCardsParent;
    public Vector3 playedCardsOffset = new Vector3(0.1f, 0.1f, 0f);
    public bool showPlayedCardsInScene = true;
    public float playedCardsTransparency = 0.8f;
    public int maxDisplayedPlayedCards = 10;
    
    [Header("Hand State")]
    [SerializeField] private List<CardType> currentHand = new List<CardType>();
    [SerializeField] private List<GameObject> displayedHandCards = new List<GameObject>();
    
    [Header("Played Cards State")]
    [SerializeField] private List<CardType> playedCards = new List<CardType>();
    [SerializeField] private List<GameObject> displayedPlayedCards = new List<GameObject>();
    
    // Events
    public System.Action<CardType> OnCardAddedToHand;
    public System.Action<CardType> OnCardRemovedFromHand;
    public System.Action OnHandFull;
    public System.Action<CardType> OnCardPlayed;
    
    // Reference to GameSystem for turn management
    private GameSystem gameSystem;
    
    // Properties
    public int HandSize => currentHand.Count;
    public bool IsHandFull => currentHand.Count >= maxHandSize;
    public List<CardType> CurrentHand => new List<CardType>(currentHand);
    public int PlayedCardsCount => playedCards.Count;
    public List<CardType> PlayedCards => new List<CardType>(playedCards);
    
    void Start()
    {
        // Find GameSystem reference
        gameSystem = FindObjectOfType<GameSystem>();
        UpdateHandDisplay();
    }
    
    void Update()
    {
        
    }
    
    /// <summary>
    /// Adds a card to the player's hand
    /// </summary>
    public bool AddCardToHand(CardType cardType)
    {
        if (IsHandFull)
        {
            Debug.LogWarning("Cannot add card - hand is full!");
            OnHandFull?.Invoke();
            return false;
        }
        
        currentHand.Add(cardType);
        Debug.Log($"Added {cardType} to hand. Hand size: {HandSize}");
        
        // Update visual display
        if (showHandInScene)
        {
            UpdateHandDisplay();
        }
        
        OnCardAddedToHand?.Invoke(cardType);
        return true;
    }
    
    /// <summary>
    /// Removes a card from the player's hand at the specified index
    /// </summary>
    public CardType? RemoveCardFromHand(int index)
    {
        if (index < 0 || index >= currentHand.Count)
        {
            Debug.LogWarning($"Cannot remove card at index {index} - invalid index!");
            return null;
        }
        
        CardType removedCard = currentHand[index];
        currentHand.RemoveAt(index);
        Debug.Log($"Removed {removedCard} from hand. Hand size: {HandSize}");
        
        // Update visual display
        if (showHandInScene)
        {
            UpdateHandDisplay();
        }
        
        OnCardRemovedFromHand?.Invoke(removedCard);
        return removedCard;
    }
    
    /// <summary>
    /// Removes a specific card type from the hand (removes first occurrence)
    /// </summary>
    public bool RemoveCardFromHand(CardType cardType)
    {
        int index = currentHand.IndexOf(cardType);
        if (index >= 0)
        {
            RemoveCardFromHand(index);
            return true;
        }
        
        Debug.LogWarning($"Cannot remove {cardType} - not found in hand!");
        return false;
    }
    
    /// <summary>
    /// Clears all cards from the hand
    /// </summary>
    public void ClearHand()
    {
        currentHand.Clear();
        Debug.Log("Hand cleared");
        
        // Update visual display
        if (showHandInScene)
        {
            UpdateHandDisplay();
        }
    }
    
    /// <summary>
    /// Updates the visual display of the hand in the scene
    /// </summary>
    public void UpdateHandDisplay()
    {
        if (!showHandInScene) return;
        
        // Clear existing displayed cards
        ClearHandDisplay();
        
        // Create visual representations of hand cards
        for (int i = 0; i < currentHand.Count; i++)
        {
            CardType cardType = currentHand[i];
            GameObject cardPrefab = GetCardPrefab(cardType);
            
            if (cardPrefab != null)
            {
                // Calculate position for this card
                Vector3 cardPosition = handStartPosition + (cardSpacing * i);
                
                // Create the card instance
                GameObject cardInstance = Instantiate(cardPrefab, cardPosition, Quaternion.identity);
                
                // Set parent if specified
                if (handDisplayParent != null)
                {
                    cardInstance.transform.SetParent(handDisplayParent);
                }
                
                // Add to displayed cards list
                displayedHandCards.Add(cardInstance);
                
                // Set transparency
                SetCardTransparency(cardInstance, handCardTransparency);
                
                // Add click handler for card interaction
                AddCardClickHandler(cardInstance, i);
            }
        }
        
        Debug.Log($"Updated hand display: showing {currentHand.Count} cards");
    }
    
    /// <summary>
    /// Clears all displayed hand cards from the scene
    /// </summary>
    public void ClearHandDisplay()
    {
        foreach (GameObject card in displayedHandCards)
        {
            if (card != null)
            {
                DestroyImmediate(card);
            }
        }
        displayedHandCards.Clear();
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
    /// Adds click handler to a card for interaction
    /// </summary>
    private void AddCardClickHandler(GameObject card, int cardIndex)
    {
        // Add a collider if it doesn't have one
        if (card.GetComponent<Collider2D>() == null)
        {
            BoxCollider2D collider = card.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
        }
        
        // Add click detection component
        CardClickHandler clickHandler = card.GetComponent<CardClickHandler>();
        if (clickHandler == null)
        {
            clickHandler = card.AddComponent<CardClickHandler>();
        }
        clickHandler.Initialize(this, cardIndex);
    }
    
    /// <summary>
    /// Gets the appropriate prefab for a card type
    /// </summary>
    private GameObject GetCardPrefab(CardType cardType)
    {
        // Find the CardDeck in the scene to get prefabs
        CardDeck deck = FindObjectOfType<CardDeck>();
        if (deck != null)
        {
            return deck.GetCardPrefab(cardType);
        }
        
        Debug.LogError("No CardDeck found in scene!");
        return null;
    }
    
    /// <summary>
    /// Shows the hand in the scene
    /// </summary>
    public void ShowHand()
    {
        showHandInScene = true;
        UpdateHandDisplay();
    }
    
    /// <summary>
    /// Hides the hand from the scene
    /// </summary>
    public void HideHand()
    {
        showHandInScene = false;
        ClearHandDisplay();
    }
    
    /// <summary>
    /// Called when a card is clicked
    /// </summary>
    public void OnCardClicked(int cardIndex)
    {
        if (cardIndex >= 0 && cardIndex < currentHand.Count)
        {
            CardType clickedCard = currentHand[cardIndex];
            Debug.Log($"Card clicked: {clickedCard} at index {cardIndex}");
            
            // Check if this is the player's hand and it's their turn
            if (gameSystem != null && this == gameSystem.playerHand)
            {
                if (gameSystem.CurrentPhase == GameSystem.GamePhase.PlayerTurn)
                {
                    // Play the card and notify GameSystem
                    CardType? playedCard = PlayCard(cardIndex);
                    if (playedCard.HasValue)
                    {
                        gameSystem.OnPlayerCardPlayed(playedCard.Value);
                    }
                }
                else
                {
                    Debug.Log("It's not the player's turn to play a card!");
                }
            }
            else
            {
                // For enemy hand or when no GameSystem, just play the card normally
                PlayCard(cardIndex);
            }
        }
    }
    
    /// <summary>
    /// Plays a card from the hand at the specified index
    /// </summary>
    public CardType? PlayCard(int cardIndex)
    {
        if (cardIndex < 0 || cardIndex >= currentHand.Count)
        {
            Debug.LogWarning($"Cannot play card at index {cardIndex} - invalid index!");
            return null;
        }
        
        CardType playedCard = currentHand[cardIndex];
        currentHand.RemoveAt(cardIndex);
        
        // Add to played cards
        playedCards.Add(playedCard);
        
        Debug.Log($"Played card: {playedCard} from index {cardIndex}. Hand size: {HandSize}, Played cards: {PlayedCardsCount}");
        
        // Update visual displays
        if (showHandInScene)
        {
            UpdateHandDisplay();
        }
        
        if (showPlayedCardsInScene)
        {
            UpdatePlayedCardsDisplay();
        }
        
        // Invoke events
        OnCardPlayed?.Invoke(playedCard);
        OnCardRemovedFromHand?.Invoke(playedCard);
        
        return playedCard;
    }
    
    /// <summary>
    /// Plays a specific card type from the hand (plays first occurrence)
    /// </summary>
    public bool PlayCard(CardType cardType)
    {
        int index = currentHand.IndexOf(cardType);
        if (index >= 0)
        {
            PlayCard(index);
            return true;
        }
        
        Debug.LogWarning($"Cannot play {cardType} - not found in hand!");
        return false;
    }
    
    /// <summary>
    /// Checks if a specific card type can be played from the hand
    /// </summary>
    public bool CanPlayCard(CardType cardType)
    {
        return currentHand.Contains(cardType);
    }
    
    /// <summary>
    /// Gets the count of a specific card type in hand
    /// </summary>
    public int GetCardCount(CardType cardType)
    {
        int count = 0;
        foreach (CardType card in currentHand)
        {
            if (card == cardType)
            {
                count++;
            }
        }
        return count;
    }
    
    /// <summary>
    /// Updates the visual display of played cards in the scene
    /// </summary>
    public void UpdatePlayedCardsDisplay()
    {
        if (!showPlayedCardsInScene) return;
        
        // Clear existing displayed played cards
        ClearPlayedCardsDisplay();
        
        // Calculate how many cards to show (limit to maxDisplayedPlayedCards)
        int startIndex = Mathf.Max(0, playedCards.Count - maxDisplayedPlayedCards);
        int cardsToShow = Mathf.Min(playedCards.Count, maxDisplayedPlayedCards);
        
        // Create visual representations of played cards
        for (int i = 0; i < cardsToShow; i++)
        {
            int playedCardsIndex = startIndex + i;
            if (playedCardsIndex < playedCards.Count)
            {
                CardType cardType = playedCards[playedCardsIndex];
                GameObject cardPrefab = GetCardPrefab(cardType);
                
                if (cardPrefab != null)
                {
                    // Calculate position for this card (overlapping at parent position)
                    Vector3 basePosition = playedCardsParent != null ? playedCardsParent.position : Vector3.zero;
                    Vector3 cardPosition = basePosition + (playedCardsOffset * i);
                    
                    // Create the card instance
                    GameObject cardInstance = Instantiate(cardPrefab, cardPosition, Quaternion.identity);
                    
                    // Set parent if specified
                    if (playedCardsParent != null)
                    {
                        cardInstance.transform.SetParent(playedCardsParent);
                    }
                    
                    // Add to displayed cards list
                    displayedPlayedCards.Add(cardInstance);
                    
                    // Set transparency (newer cards are more opaque)
                    float transparency = playedCardsTransparency + (0.2f * i / cardsToShow);
                    transparency = Mathf.Clamp01(transparency);
                    SetCardTransparency(cardInstance, transparency);
                    
                    // Set sorting order so newer cards appear on top
                    SpriteRenderer[] renderers = cardInstance.GetComponentsInChildren<SpriteRenderer>();
                    foreach (SpriteRenderer renderer in renderers)
                    {
                        renderer.sortingOrder = i;
                    }
                    
                    // Only show text on the topmost (newest) card
                    TextMeshProUGUI[] textComponents = cardInstance.GetComponentsInChildren<TextMeshProUGUI>();
                    foreach (TextMeshProUGUI text in textComponents)
                    {
                        // Only enable text for the topmost card (i == cardsToShow - 1)
                        bool isTopCard = (i == cardsToShow - 1);
                        text.enabled = isTopCard;
                        
                        if (isTopCard)
                        {
                            // Set text transparency to match card transparency
                            Color textColor = text.color;
                            textColor.a = transparency;
                            text.color = textColor;
                            
                            // Set text sorting order to be above the card
                            Canvas canvas = text.GetComponentInParent<Canvas>();
                            if (canvas != null)
                            {
                                canvas.sortingOrder = i + 10; // Text appears above the card
                            }
                        }
                    }
                }
            }
        }
        
        Debug.Log($"Updated played cards display: showing {cardsToShow} cards overlapping at parent position");
    }
    
    /// <summary>
    /// Clears all displayed played cards from the scene
    /// </summary>
    public void ClearPlayedCardsDisplay()
    {
        foreach (GameObject card in displayedPlayedCards)
        {
            if (card != null)
            {
                DestroyImmediate(card);
            }
        }
        displayedPlayedCards.Clear();
    }
    
    /// <summary>
    /// Clears all played cards from the history
    /// </summary>
    public void ClearPlayedCards()
    {
        playedCards.Clear();
        Debug.Log("Played cards cleared");
        
        // Update visual display
        if (showPlayedCardsInScene)
        {
            UpdatePlayedCardsDisplay();
        }
    }
    
    /// <summary>
    /// Shows the played cards in the scene
    /// </summary>
    public void ShowPlayedCards()
    {
        showPlayedCardsInScene = true;
        UpdatePlayedCardsDisplay();
    }
    
    /// <summary>
    /// Hides the played cards from the scene
    /// </summary>
    public void HidePlayedCards()
    {
        showPlayedCardsInScene = false;
        ClearPlayedCardsDisplay();
    }
    
    // Debug methods
    [ContextMenu("Add Random Card")]
    private void DebugAddRandomCard()
    {
        CardType randomType = (CardType)Random.Range(0, 4);
        AddCardToHand(randomType);
    }
    
    [ContextMenu("Remove First Card")]
    private void DebugRemoveFirstCard()
    {
        if (currentHand.Count > 0)
        {
            RemoveCardFromHand(0);
        }
    }
    
    [ContextMenu("Clear Hand")]
    private void DebugClearHand()
    {
        ClearHand();
    }
    
    [ContextMenu("Update Hand Display")]
    private void DebugUpdateHandDisplay()
    {
        UpdateHandDisplay();
    }
    
    [ContextMenu("Show Hand")]
    private void DebugShowHand()
    {
        ShowHand();
    }
    
    [ContextMenu("Hide Hand")]
    private void DebugHideHand()
    {
        HideHand();
    }
    
    [ContextMenu("Play First Card")]
    private void DebugPlayFirstCard()
    {
        if (currentHand.Count > 0)
        {
            PlayCard(0);
        }
        else
        {
            Debug.Log("No cards in hand to play!");
        }
    }
    
    [ContextMenu("Play Random Card")]
    private void DebugPlayRandomCard()
    {
        if (currentHand.Count > 0)
        {
            int randomIndex = Random.Range(0, currentHand.Count);
            PlayCard(randomIndex);
        }
        else
        {
            Debug.Log("No cards in hand to play!");
        }
    }
    
    [ContextMenu("Print Hand Contents")]
    private void DebugPrintHandContents()
    {
        Debug.Log($"Hand contains {currentHand.Count} cards:");
        for (int i = 0; i < currentHand.Count; i++)
        {
            Debug.Log($"  {i}: {currentHand[i]}");
        }
    }
    
    [ContextMenu("Update Played Cards Display")]
    private void DebugUpdatePlayedCardsDisplay()
    {
        UpdatePlayedCardsDisplay();
    }
    
    [ContextMenu("Show Played Cards")]
    private void DebugShowPlayedCards()
    {
        ShowPlayedCards();
    }
    
    [ContextMenu("Hide Played Cards")]
    private void DebugHidePlayedCards()
    {
        HidePlayedCards();
    }
    
    [ContextMenu("Clear Played Cards")]
    private void DebugClearPlayedCards()
    {
        ClearPlayedCards();
    }
    
    [ContextMenu("Print Played Cards")]
    private void DebugPrintPlayedCards()
    {
        Debug.Log($"Played cards ({playedCards.Count}):");
        for (int i = 0; i < playedCards.Count; i++)
        {
            Debug.Log($"  {i}: {playedCards[i]}");
        }
    }
}

/// <summary>
/// Component to handle card clicks
/// </summary>
public class CardClickHandler : MonoBehaviour
{
    private HandCard handCard;
    private int cardIndex;
    
    public void Initialize(HandCard hand, int index)
    {
        handCard = hand;
        cardIndex = index;
    }
    
    void OnMouseDown()
    {
        if (handCard != null)
        {
            handCard.OnCardClicked(cardIndex);
        }
    }
}
