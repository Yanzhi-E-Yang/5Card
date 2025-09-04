using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [Header("AI Settings")]
    public float cardDrawDelay = 0.5f;
    public float cardPlayDelay = 1.0f;
    public bool useStrategicAI = false; // If true, uses strategic card selection instead of random
    
    [Header("References")]
    public HandCard enemyHandCard;
    public CardDeck cardDeck;
    public HandCard playerHandCard;
    
    [Header("AI Behavior")]
    [Range(0f, 1f)]
    public float aggressionLevel = 0.5f; // 0 = defensive, 1 = aggressive
    
    private void Start()
    {
        // Find references if not assigned
        if (enemyHandCard == null)
            enemyHandCard = GetComponent<HandCard>();
        
        if (cardDeck == null)
            cardDeck = FindObjectOfType<CardDeck>();
        
        if (playerHandCard == null)
        {
            // Find player's HandCard (assuming it's not this enemy's HandCard)
            HandCard[] allHandCards = FindObjectsOfType<HandCard>();
            foreach (HandCard handCard in allHandCards)
            {
                if (handCard != enemyHandCard)
                {
                    playerHandCard = handCard;
                    break;
                }
            }
        }
        
        // NOTE: Removed automatic event subscriptions - GameSystem will control when enemy acts
        // The enemy will now only act when explicitly called by GameSystem
        
        Debug.Log("Enemy AI initialized - controlled by GameSystem");
    }
    
    private void OnDestroy()
    {
        // No event subscriptions to clean up since GameSystem controls the enemy
    }
    
    /// <summary>
    /// Called by GameSystem to make the enemy play a card
    /// </summary>
    public CardType? PlayCard()
    {
        Debug.Log("GameSystem requested enemy to play a card");
        
        if (enemyHandCard != null && enemyHandCard.HandSize > 0)
        {
            int cardIndex = SelectCardToPlay();
            if (cardIndex >= 0)
            {
                CardType? playedCard = enemyHandCard.PlayCard(cardIndex);
                if (playedCard.HasValue)
                {
                    Debug.Log($"AI played {playedCard.Value}");
                    return playedCard.Value;
                }
            }
            else
            {
                Debug.Log("AI decided not to play any card");
            }
        }
        else
        {
            Debug.Log("AI has no cards to play");
        }
        
        return null;
    }
    
    /// <summary>
    /// Called by GameSystem to make the enemy draw a card
    /// Note: GameSystem handles the actual card drawing, this just provides a delay
    /// </summary>
    public void DrawCard()
    {
        Debug.Log("GameSystem requested enemy to draw a card");
        StartCoroutine(DrawCardAfterDelay());
    }
    
    /// <summary>
    /// Provides a delay for enemy card drawing (GameSystem handles actual drawing)
    /// </summary>
    private IEnumerator DrawCardAfterDelay()
    {
        yield return new WaitForSeconds(cardDrawDelay);
        
        // GameSystem will handle the actual card drawing
        // This method now just provides the delay for visual effect
        Debug.Log("Enemy draw delay completed - GameSystem should handle the actual drawing");
    }
    
    
    /// <summary>
    /// Selects which card the AI should play
    /// </summary>
    private int SelectCardToPlay()
    {
        if (enemyHandCard == null || enemyHandCard.HandSize == 0)
            return -1;
        
        if (useStrategicAI)
        {
            return SelectCardStrategically();
        }
        else
        {
            return SelectCardRandomly();
        }
    }
    
    /// <summary>
    /// Randomly selects a card to play
    /// </summary>
    private int SelectCardRandomly()
    {
        int randomIndex = Random.Range(0, enemyHandCard.HandSize);
        return randomIndex;
    }
    
    /// <summary>
    /// Strategically selects a card to play based on AI behavior
    /// </summary>
    private int SelectCardStrategically()
    {
        var hand = enemyHandCard.CurrentHand;
        
        // Simple strategic logic based on aggression level
        if (aggressionLevel > 0.7f)
        {
            // Aggressive AI prefers Sword cards
            for (int i = 0; i < hand.Count; i++)
            {
                if (hand[i] == CardType.Sword)
                    return i;
            }
        }
        else if (aggressionLevel < 0.3f)
        {
            // Defensive AI prefers Shield cards
            for (int i = 0; i < hand.Count; i++)
            {
                if (hand[i] == CardType.Shield)
                    return i;
            }
        }
        
        // If no preferred card found, or moderate aggression, play randomly
        return SelectCardRandomly();
    }
    
    /// <summary>
    /// Manually trigger AI to draw a card (for testing)
    /// </summary>
    [ContextMenu("Force AI Draw Card")]
    public void ForceDrawCard()
    {
        StartCoroutine(DrawCardAfterDelay());
    }
    
    /// <summary>
    /// Manually trigger AI to play a card (for testing)
    /// </summary>
    [ContextMenu("Force AI Play Card")]
    public void ForcePlayCard()
    {
        CardType? playedCard = PlayCard();
        if (playedCard.HasValue)
        {
            Debug.Log($"Force played: {playedCard.Value}");
        }
    }
    
    /// <summary>
    /// Set the AI's aggression level
    /// </summary>
    public void SetAggressionLevel(float level)
    {
        aggressionLevel = Mathf.Clamp01(level);
        Debug.Log($"AI aggression level set to {aggressionLevel}");
    }
    
    /// <summary>
    /// Toggle between random and strategic AI
    /// </summary>
    public void ToggleStrategicAI()
    {
        useStrategicAI = !useStrategicAI;
        Debug.Log($"AI strategic mode: {(useStrategicAI ? "ON" : "OFF")}");
    }
}
