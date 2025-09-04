using UnityEngine;
using UnityEngine.UI;

public class Drawcard : MonoBehaviour
{
    [Header("References")]
    public CardDeck cardDeck;
    public HandCard handCard;
    public Button drawCardButton;
    
    [Header("Button Settings")]
    public string drawButtonText = "Draw Card";
    
    void Start()
    {
        // Delay setup to ensure all components are initialized
        Invoke(nameof(SetupDrawButton), 0.1f);
    }

    void Update()
    {
        
    }
    
    /// <summary>
    /// Sets up the draw card button
    /// NOTE: This script is disabled to prevent conflicts with GameSystem
    /// GameSystem handles all draw card button functionality
    /// </summary>
    private void SetupDrawButton()
    {
        Debug.Log("Draw card.cs setup disabled - GameSystem handles draw card button");
        
        // Disable this script's button handling to prevent conflicts with GameSystem
        // GameSystem.cs handles all draw card button functionality
        if (drawCardButton != null)
        {
            // Only set button text, don't add click listener
            Text buttonText = drawCardButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = drawButtonText;
            }
            
            Debug.Log("Button text set, but click handling disabled (GameSystem controls this)");
        }
    }
    
    /// <summary>
    /// Called when the draw card button is clicked
    /// NOTE: This method is disabled to prevent conflicts with GameSystem
    /// </summary>
    public void OnDrawCardButtonClicked()
    {
        Debug.LogWarning("Draw card.cs OnDrawCardButtonClicked called but disabled - GameSystem handles this");
        // DrawCardToHand(); // Disabled to prevent double drawing
    }
    
    /// <summary>
    /// Draws a card from the deck and adds it to the player's hand
    /// </summary>
    public void DrawCardToHand()
    {
        if (cardDeck == null)
        {
            Debug.LogError("CardDeck not assigned!");
            return;
        }
        
        if (handCard == null)
        {
            Debug.LogError("HandCard not assigned!");
            return;
        }
        
        if (cardDeck.IsEmpty)
        {
            Debug.LogWarning("Cannot draw card - deck is empty!");
            return;
        }
        
        if (handCard.IsHandFull)
        {
            Debug.LogWarning("Cannot draw card - hand is full!");
            return;
        }
        
        CardType? drawnCard = cardDeck.DrawCard();
        if (drawnCard.HasValue)
        {
            bool addedToHand = handCard.AddCardToHand(drawnCard.Value);
            if (addedToHand)
            {
                Debug.Log($"Drew {drawnCard.Value} and added to hand");
            }
            else
            {
                Debug.LogWarning("Failed to add card to hand!");
            }
        }
        
        // Update button state after drawing
        UpdateButtonState();
    }
    
    /// <summary>
    /// Updates the button state based on deck and hand status
    /// </summary>
    public void UpdateButtonState()
    {
        if (drawCardButton != null)
        {
            bool canDraw = CanDrawCard();
            drawCardButton.interactable = canDraw;
            
            // Debug information
            Debug.Log($"UpdateButtonState - CardDeck: {(cardDeck != null ? "Found" : "Missing")}, " +
                     $"HandCard: {(handCard != null ? "Found" : "Missing")}, " +
                     $"CanDraw: {canDraw}, " +
                     $"DeckEmpty: {(cardDeck != null ? cardDeck.IsEmpty.ToString() : "N/A")}, " +
                     $"HandFull: {(handCard != null ? handCard.IsHandFull.ToString() : "N/A")}");
            
            // Update button text to show status
            Text buttonText = drawCardButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                if (cardDeck != null && cardDeck.IsEmpty)
                {
                    buttonText.text = "Deck Empty";
                }
                else if (handCard != null && handCard.IsHandFull)
                {
                    buttonText.text = "Hand Full";
                }
                else
                {
                    string remainingText = cardDeck != null ? $" ({cardDeck.RemainingCards})" : "";
                    buttonText.text = $"{drawButtonText}{remainingText}";
                }
            }
        }
        else
        {
            Debug.LogError("Draw card button is null in UpdateButtonState!");
        }
    }
    
    /// <summary>
    /// Checks if a card can be drawn
    /// </summary>
    public bool CanDrawCard()
    {
        if (cardDeck == null || handCard == null)
        {
            return false;
        }
        
        return !cardDeck.IsEmpty && !handCard.IsHandFull;
    }
    
    /// <summary>
    /// Draws multiple cards at once
    /// </summary>
    public void DrawMultipleCards(int count)
    {
        for (int i = 0; i < count && CanDrawCard(); i++)
        {
            DrawCardToHand();
        }
    }
    
    /// <summary>
    /// Draws a card and returns the card type (without adding to hand)
    /// </summary>
    public CardType? DrawCardOnly()
    {
        if (cardDeck == null)
        {
            Debug.LogError("CardDeck not assigned!");
            return null;
        }
        
        if (cardDeck.IsEmpty)
        {
            Debug.LogWarning("Cannot draw card - deck is empty!");
            return null;
        }
        
        CardType? drawnCard = cardDeck.DrawCard();
        UpdateButtonState();
        return drawnCard;
    }
    
    // Debug methods
    [ContextMenu("Draw Card to Hand")]
    private void DebugDrawCardToHand()
    {
        DrawCardToHand();
    }
    
    [ContextMenu("Update Button State")]
    private void DebugUpdateButtonState()
    {
        UpdateButtonState();
    }
    
    [ContextMenu("Draw 3 Cards")]
    private void DebugDrawThreeCards()
    {
        DrawMultipleCards(3);
    }
}
