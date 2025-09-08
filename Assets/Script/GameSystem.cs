using UnityEngine;
using System.Collections;
using TMPro;

public class GameSystem : MonoBehaviour
{
    [Header("Game References")]
    public HandCard playerHand;
    public HandCard enemyHand;
    public CardDeck cardDeck;
    public Enemy enemyAI;
    
    [Header("Game Settings")]
    public int startingHandSize = 5;
    public float turnDelay = 1f;
    
    [Header("UI References")]
    public UnityEngine.UI.Button drawCardButton;
    public TextMeshProUGUI gameStateDisplay;
    public TextMeshProUGUI roundResultDisplay;
    
    [Header("Game State")]
    [SerializeField] private GamePhase currentPhase = GamePhase.PlayerTurn;
    [SerializeField] private int currentRound = 1;
    [SerializeField] private bool gameStarted = false;
    [SerializeField] private bool gameOver = false;
    
    // Card effect tracking
    [SerializeField] private bool playerSkipNextDraw = false;
    [SerializeField] private bool enemySkipNextDraw = false;
    [SerializeField] private CardType lastPlayerCard = CardType.Sword; // Default to track last played card
    [SerializeField] private CardType lastEnemyCard = CardType.Sword;
    
    // Events
    public System.Action<GamePhase> OnPhaseChanged;
    public System.Action<int> OnRoundChanged;
    public System.Action OnGameStarted;
    public System.Action OnGameEnded;
    
    public enum GamePhase
    {
        PlayerTurn,
        EnemyTurn,
        PlayerDraw, // Player draws, then enemy draws automatically
        RoundEnd
    }
    
    // Properties
    public GamePhase CurrentPhase => currentPhase;
    public int CurrentRound => currentRound;
    public bool IsGameStarted => gameStarted;
    public bool IsGameOver => gameOver;
    
    void Start()
    {
        InitializeGame();
        SetupDrawCardButton();
        UpdateGameStateDisplay();
        ClearRoundResultDisplay();
    }

    void Update()
    {
        // Handle input for player turn
        if (currentPhase == GamePhase.PlayerTurn && Input.GetMouseButtonDown(0))
        {
            HandlePlayerInput();
        }
    }
    
    /// <summary>
    /// Initializes the game and starts the first round
    /// </summary>
    public void InitializeGame()
    {
        if (playerHand == null || enemyHand == null || cardDeck == null)
        {
            Debug.LogError("GameSystem: Missing required references! Please assign playerHand, enemyHand, and cardDeck.");
            return;
        }
        
        // Find Enemy AI if not assigned
        if (enemyAI == null)
        {
            enemyAI = FindObjectOfType<Enemy>();
        }
        
        // Generate deck
        cardDeck.GenerateDeck();
        
        // Deal starting hands
        DealStartingHands();
        
        // Start the game
        StartGame();
    }
    
    /// <summary>
    /// Deals starting hands to both player and enemy
    /// </summary>
    private void DealStartingHands()
    {
        // Deal cards to player
        for (int i = 0; i < startingHandSize; i++)
        {
            CardType? drawnCard = cardDeck.DrawCard();
            if (drawnCard.HasValue)
            {
                playerHand.AddCardToHand(drawnCard.Value);
            }
        }
        
        // Deal cards to enemy
        for (int i = 0; i < startingHandSize; i++)
        {
            CardType? drawnCard = cardDeck.DrawCard();
            if (drawnCard.HasValue)
            {
                enemyHand.AddCardToHand(drawnCard.Value);
            }
        }
        
        Debug.Log($"Dealt starting hands: Player({playerHand.HandSize}), Enemy({enemyHand.HandSize})");
    }
    
    /// <summary>
    /// Starts the game and begins the first round
    /// </summary>
    public void StartGame()
    {
        gameStarted = true;
        gameOver = false;
        currentRound = 1;
        currentPhase = GamePhase.PlayerTurn;
        
        // Ensure draw card button is hidden at game start
        DisableDrawCardButton();
        
        Debug.Log("Game Started! Round 1 - Player's turn to play a card.");
        OnGameStarted?.Invoke();
        OnRoundChanged?.Invoke(currentRound);
        OnPhaseChanged?.Invoke(currentPhase);
        UpdateGameStateDisplay();
    }
    
    /// <summary>
    /// Handles player input during their turn
    /// </summary>
    private void HandlePlayerInput()
    {
        // This will be called when the player clicks on a card
        // The actual card playing is handled by the HandCard's OnCardClicked method
        // We just need to check if a card was played and advance the phase
    }
    
    /// <summary>
    /// Called when the player plays a card
    /// </summary>
    public void OnPlayerCardPlayed(CardType playedCard)
    {
        if (currentPhase != GamePhase.PlayerTurn)
        {
            Debug.LogWarning("Player tried to play card outside of their turn!");
            return;
        }
        
        Debug.Log($"Player played: {playedCard}");
        lastPlayerCard = playedCard;
        
        // Apply immediate card effects (poison and fate)
        ApplyImmediateCardEffects(playedCard, true); // true = player played the card
        
        // Check for game over conditions after player plays card
        if (CheckGameOverConditions())
        {
            EndGame();
            return;
        }
        
        // Advance to enemy turn
        StartCoroutine(AdvanceToEnemyTurn());
    }
    
    /// <summary>
    /// Advances the game to the enemy turn
    /// </summary>
    private IEnumerator AdvanceToEnemyTurn()
    {
        yield return new WaitForSeconds(turnDelay);
        
        currentPhase = GamePhase.EnemyTurn;
        OnPhaseChanged?.Invoke(currentPhase);
        UpdateGameStateDisplay();
        
        Debug.Log("Enemy's turn to play a card.");
        
        // Let enemy play a card
        yield return new WaitForSeconds(turnDelay);
        PlayEnemyCard();
    }
    
    /// <summary>
    /// Makes the enemy play a card
    /// </summary>
    private void PlayEnemyCard()
    {
        if (enemyHand.HandSize == 0)
        {
            Debug.Log("Enemy has no cards to play!");
            EndGame();
            return;
        }
        
        // Use Enemy AI to play a card
        CardType? playedCard = null;
        if (enemyAI != null)
        {
            playedCard = enemyAI.PlayCard();
        }
        else
        {
            // Fallback: Simple AI: play a random card
            int randomIndex = Random.Range(0, enemyHand.HandSize);
            playedCard = enemyHand.PlayCard(randomIndex);
        }
        
        if (playedCard.HasValue)
        {
            Debug.Log($"Enemy played: {playedCard.Value}");
            lastEnemyCard = playedCard.Value;
            
            // Apply immediate card effects (poison and fate)
            ApplyImmediateCardEffects(playedCard.Value, false); // false = enemy played the card
        }
        
        // Check for game over conditions after enemy plays card
        if (CheckGameOverConditions())
        {
            EndGame();
            return;
        }
        
        // Advance to player draw phase
        StartCoroutine(AdvanceToPlayerDraw());
    }
    
    /// <summary>
    /// Advances the game to the player draw phase
    /// </summary>
    private IEnumerator AdvanceToPlayerDraw()
    {
        yield return new WaitForSeconds(turnDelay);
        
        currentPhase = GamePhase.PlayerDraw;
        OnPhaseChanged?.Invoke(currentPhase);
        UpdateGameStateDisplay();
        
        Debug.Log("Player draw phase - click button to draw or skip if poisoned. Enemy will draw after you.");
        
        // Enable draw card button and wait for player input
        EnableDrawCardButton();
        
        // Wait for player to click draw button (this will be handled by OnDrawCardButtonClicked)
        // When player clicks, both player and enemy will draw, then round ends
    }
    
    /// <summary>
    /// Makes the player draw a card
    /// </summary>
    private void DrawCardForPlayer()
    {
        if (cardDeck.IsEmpty)
        {
            Debug.Log("Deck is empty! Player cannot draw a card, but game continues.");
            return;
        }
        
        CardType? drawnCard = cardDeck.DrawCard();
        if (drawnCard.HasValue)
        {
            playerHand.AddCardToHand(drawnCard.Value);
            Debug.Log($"Player drew: {drawnCard.Value}");
        }
    }
    
    /// <summary>
    /// Sets up the draw card button
    /// </summary>
    private void SetupDrawCardButton()
    {
        if (drawCardButton != null)
        {
            drawCardButton.onClick.AddListener(OnDrawCardButtonClicked);
            drawCardButton.gameObject.SetActive(false); // Initially hidden
        }
    }
    
    /// <summary>
    /// Enables the draw card button
    /// </summary>
    private void EnableDrawCardButton()
    {
        if (drawCardButton != null)
        {
            drawCardButton.gameObject.SetActive(true);
            UpdateDrawCardButtonText();
        }
    }
    
    /// <summary>
    /// Updates the draw card button text based on poison status
    /// </summary>
    private void UpdateDrawCardButtonText()
    {
        if (drawCardButton == null) return;
        
        TextMeshProUGUI buttonText = drawCardButton.GetComponentInChildren<TextMeshProUGUI>();
        if (buttonText != null)
        {
            if (playerSkipNextDraw)
            {
                buttonText.text = "Skip (Poisoned)";
            }
            else
            {
                int remainingCards = cardDeck?.RemainingCards ?? 0;
                if (remainingCards == 0)
                {
                    buttonText.text = "Deck Empty";
                }
                else
                {
                    buttonText.text = $"Draw Card ({remainingCards})";
                }
            }
        }
    }
    
    /// <summary>
    /// Disables the draw card button
    /// </summary>
    private void DisableDrawCardButton()
    {
        if (drawCardButton != null)
        {
            drawCardButton.gameObject.SetActive(false);
        }
    }
    
    /// <summary>
    /// Called when the draw card button is clicked
    /// </summary>
    public void OnDrawCardButtonClicked()
    {
        if (currentPhase != GamePhase.PlayerDraw)
        {
            Debug.LogWarning("Draw card button clicked outside of player draw phase!");
            return;
        }
        
        // Disable the button
        DisableDrawCardButton();
        
        // Check if player is poisoned
        if (playerSkipNextDraw)
        {
            Debug.Log("Player clicks Skip button - skipping draw due to poison effect!");
            playerSkipNextDraw = false; // Reset the effect
        }
        else
        {
            // Player draws a card
            DrawCardForPlayer();
        }
        
        // Enemy draws a card immediately after player (or after player skips)
        StartCoroutine(EnemyDrawAfterPlayer());
    }
    
    /// <summary>
    /// Enemy draws a card immediately after player draws
    /// </summary>
    private IEnumerator EnemyDrawAfterPlayer()
    {
        yield return new WaitForSeconds(turnDelay);
        
        Debug.Log("Enemy draws a card after player.");
        
        // Enemy draws a card directly (no AI involvement to avoid double drawing)
        DrawCardForEnemy();
        
        yield return new WaitForSeconds(turnDelay);
        
        // End the round
        EndRound();
    }
    
    
    /// <summary>
    /// Makes the enemy draw a card
    /// </summary>
    private void DrawCardForEnemy()
    {
        // Check if enemy should skip drawing due to poison effect
        if (enemySkipNextDraw)
        {
            Debug.Log("Enemy skips drawing due to poison effect!");
            enemySkipNextDraw = false; // Reset the effect
            return;
        }
        
        if (cardDeck.IsEmpty)
        {
            Debug.Log("Deck is empty! Enemy cannot draw a card, but game continues.");
            return;
        }
        
        // Draw card directly from deck and add to enemy hand
        CardType? drawnCard = cardDeck.DrawCard();
        if (drawnCard.HasValue)
        {
            enemyHand.AddCardToHand(drawnCard.Value);
            Debug.Log($"Enemy drew: {drawnCard.Value}");
        }
    }
    
    /// <summary>
    /// Ends the current round and starts the next one
    /// </summary>
    private void EndRound()
    {
        currentPhase = GamePhase.RoundEnd;
        OnPhaseChanged?.Invoke(currentPhase);
        UpdateGameStateDisplay();
        
        // Apply sword effects after both players have played
        ApplySwordEffects();
        
        // Show round results
        ShowRoundResults();
        
        Debug.Log($"Round {currentRound} completed!");
        
        // Check for game over conditions
        if (CheckGameOverConditions())
        {
            EndGame();
            return;
        }
        
        // Start next round
        StartCoroutine(StartNextRound());
    }
    
    /// <summary>
    /// Starts the next round
    /// </summary>
    private IEnumerator StartNextRound()
    {
        yield return new WaitForSeconds(turnDelay);
        
        currentRound++;
        currentPhase = GamePhase.PlayerTurn;
        
        Debug.Log($"Round {currentRound} - Player's turn to play a card.");
        OnRoundChanged?.Invoke(currentRound);
        OnPhaseChanged?.Invoke(currentPhase);
        UpdateGameStateDisplay();
    }
    
    /// <summary>
    /// Checks if the game should end (Game Over conditions)
    /// </summary>
    private bool CheckGameOverConditions()
    {
        // Game ends only if either player has no cards in hand
        if (playerHand.HandSize == 0)
        {
            Debug.Log("Game Over: Player has no cards in hand!");
            return true;
        }
        
        if (enemyHand.HandSize == 0)
        {
            Debug.Log("Game Over: Enemy has no cards in hand!");
            return true;
        }
        
        // Game continues even if deck is empty - players keep playing until someone runs out of cards
        return false;
    }
    
    /// <summary>
    /// Ends the game
    /// </summary>
    private void EndGame()
    {
        gameOver = true;
        currentPhase = GamePhase.RoundEnd;
        
        Debug.Log("Game Over!");
        OnGameEnded?.Invoke();
        OnPhaseChanged?.Invoke(currentPhase);
        UpdateGameStateDisplay();
    }
    
    /// <summary>
    /// Restarts the game
    /// </summary>
    public void RestartGame()
    {
        // Clear hands
        playerHand.ClearHand();
        enemyHand.ClearHand();
        
        // Disable draw card button
        DisableDrawCardButton();
        
        // Reset game state
        gameStarted = false;
        gameOver = false;
        currentRound = 1;
        
        // Reset card effects
        playerSkipNextDraw = false;
        enemySkipNextDraw = false;
        lastPlayerCard = CardType.Sword;
        lastEnemyCard = CardType.Sword;
        
        // Reinitialize
        InitializeGame();
    }
    
    /// <summary>
    /// Updates the game state display with current information
    /// </summary>
    private void UpdateGameStateDisplay()
    {
        if (gameStateDisplay == null)
        {
            Debug.LogWarning("GameSystem: gameStateDisplay is not assigned!");
            return;
        }
        
        string displayText = "";
        
        if (!gameStarted)
        {
            displayText = "Game Not Started";
        }
        else if (gameOver)
        {
            // Game Over display - show when game is over
            displayText = "<b>GAME OVER</b>\n\n";
            
            if (playerHand.HandSize == 0)
            {
                displayText += "<color=red>Player has no cards!</color>\n";
                displayText += "<color=green>Enemy Wins!</color>";
            }
            else if (enemyHand.HandSize == 0)
            {
                displayText += "<color=red>Enemy has no cards!</color>\n";
                displayText += "<color=green>Player Wins!</color>";
            }
            
            displayText += $"\n\n<b>Final Round:</b> {currentRound}";
        }
        else
        {
            // Format the display with game information
            displayText = $"<b>Round {currentRound}</b>\n";
            displayText += $"<b>Phase:</b> {GetPhaseDisplayName(currentPhase)}\n";
            
            // Show deck status
            int remainingCards = cardDeck?.RemainingCards ?? 0;
            if (remainingCards == 0)
            {
                displayText += $"<b>Deck:</b> <color=yellow>Empty</color>";
            }
            else
            {
                displayText += $"<b>Deck:</b> {remainingCards} cards";
            }
            
            // Show poison status
            if (playerSkipNextDraw)
            {
                displayText += "\n<b>Player Status:</b> <color=purple>Poisoned (will skip next draw)</color>";
            }
            if (enemySkipNextDraw)
            {
                displayText += "\n<b>Enemy Status:</b> <color=purple>Poisoned (will skip next draw)</color>";
            }
            
            
            // Add phase-specific instructions
            switch (currentPhase)
            {
                case GamePhase.PlayerTurn:
                    displayText += "\n\n<i>Click a card to play it</i>";
                    break;
                case GamePhase.EnemyTurn:
                    displayText += "\n\n<i>Enemy is thinking...</i>";
                    break;
                case GamePhase.PlayerDraw:
                    if (remainingCards == 0)
                    {
                        displayText += "\n\n<i>Deck is empty - no cards to draw</i>";
                    }
                    else if (playerSkipNextDraw)
                    {
                        displayText += "\n\n<i>Click 'Skip' button (you are poisoned)</i>";
                    }
                    else
                    {
                        displayText += "\n\n<i>Click 'Draw Card' button</i>";
                    }
                    break;
                case GamePhase.RoundEnd:
                    displayText += "\n\n<i>Round completed!</i>";
                    break;
            }
        }
        
        gameStateDisplay.text = displayText;
    }
    
    /// <summary>
    /// Gets a user-friendly display name for the game phase
    /// </summary>
    private string GetPhaseDisplayName(GamePhase phase)
    {
        switch (phase)
        {
            case GamePhase.PlayerTurn:
                return "Player Turn";
            case GamePhase.EnemyTurn:
                return "Enemy Turn";
            case GamePhase.PlayerDraw:
                return "Player Draw";
            case GamePhase.RoundEnd:
                return "Round End";
            default:
                return phase.ToString();
        }
    }
    
    /// <summary>
    /// Applies immediate card effects (poison and fate) when a card is played
    /// </summary>
    private void ApplyImmediateCardEffects(CardType playedCard, bool isPlayerCard)
    {
        switch (playedCard)
        {
            case CardType.Poison:
                ApplyPoisonEffect(isPlayerCard);
                break;
            case CardType.Fate:
                ApplyFateEffect(isPlayerCard);
                break;
            case CardType.Sword:
            case CardType.Shield:
                // These have no immediate effects
                Debug.Log($"{(isPlayerCard ? "Player" : "Enemy")} played {playedCard} - no immediate effect");
                break;
        }
    }
    
    /// <summary>
    /// Applies sword effects after both players have played their cards
    /// </summary>
    private void ApplySwordEffects()
    {
        // Check if player played sword
        if (lastPlayerCard == CardType.Sword)
        {
            ApplySwordEffect(true);
        }
        
        // Check if enemy played sword
        if (lastEnemyCard == CardType.Sword)
        {
            ApplySwordEffect(false);
        }
    }
    
    /// <summary>
    /// Applies sword card effect - opponent loses additional card unless they play shield
    /// </summary>
    private void ApplySwordEffect(bool isPlayerCard)
    {
        if (isPlayerCard)
        {
            // Player played sword, check if enemy played shield
            if (lastEnemyCard != CardType.Shield)
            {
                // Enemy didn't play shield, they lose an additional card
                if (enemyHand.HandSize > 0)
                {
                    int randomIndex = Random.Range(0, enemyHand.HandSize);
                    CardType? discardedCard = enemyHand.PlayCard(randomIndex);
                    if (discardedCard.HasValue)
                    {
                        Debug.Log($"Sword effect: Enemy lost additional card: {discardedCard.Value}");
                    }
                }
            }
            else
            {
                Debug.Log("Player's Sword effect blocked by Enemy's Shield!");
            }
        }
        else
        {
            // Enemy played sword, check if player played shield
            if (lastPlayerCard != CardType.Shield)
            {
                // Player didn't play shield, they lose an additional card
                if (playerHand.HandSize > 0)
                {
                    int randomIndex = Random.Range(0, playerHand.HandSize);
                    CardType? discardedCard = playerHand.PlayCard(randomIndex);
                    if (discardedCard.HasValue)
                    {
                        Debug.Log($"Sword effect: Player lost additional card: {discardedCard.Value}");
                    }
                }
            }
            else
            {
                Debug.Log("Enemy's Sword effect blocked by Player's Shield!");
            }
        }
    }
    
    /// <summary>
    /// Applies poison card effect - opponent skips next drawing turn
    /// </summary>
    private void ApplyPoisonEffect(bool isPlayerCard)
    {
        if (isPlayerCard)
        {
            // Player played poison, enemy skips next draw
            enemySkipNextDraw = true;
            Debug.Log("Poison effect: Enemy will skip next drawing turn!");
        }
        else
        {
            // Enemy played poison, player skips next draw
            playerSkipNextDraw = true;
            Debug.Log("Poison effect: Player will skip next drawing turn!");
        }
    }
    
    /// <summary>
    /// Applies fate card effect - player gets additional non-fate card
    /// </summary>
    private void ApplyFateEffect(bool isPlayerCard)
    {
        if (cardDeck.IsEmpty)
        {
            Debug.Log("Fate effect: Cannot draw additional card - deck is empty!");
            return;
        }
        
        // Draw cards until we get a non-fate card
        CardType? drawnCard = null;
        int attempts = 0;
        const int maxAttempts = 10; // Prevent infinite loop
        
        while (attempts < maxAttempts && cardDeck.RemainingCards > 0)
        {
            drawnCard = cardDeck.DrawCard();
            if (drawnCard.HasValue && drawnCard.Value != CardType.Fate)
            {
                break;
            }
            attempts++;
        }
        
        if (drawnCard.HasValue && drawnCard.Value != CardType.Fate)
        {
            if (isPlayerCard)
            {
                playerHand.AddCardToHand(drawnCard.Value);
                Debug.Log($"Fate effect: Player gained additional card: {drawnCard.Value}");
            }
            else
            {
                enemyHand.AddCardToHand(drawnCard.Value);
                Debug.Log($"Fate effect: Enemy gained additional card: {drawnCard.Value}");
            }
        }
        else
        {
            Debug.Log("Fate effect: Could not draw additional non-fate card!");
        }
    }
    
    /// <summary>
    /// Shows the results of the current round
    /// </summary>
    private void ShowRoundResults()
    {
        if (roundResultDisplay == null)
        {
            Debug.LogWarning("GameSystem: roundResultDisplay is not assigned!");
            return;
        }
        
        string resultText = $"<b>Round {currentRound} Results:</b>\n\n";
        resultText += $"Player played: <color=blue>{lastPlayerCard}</color>\n";
        resultText += $"Enemy played: <color=red>{lastEnemyCard}</color>\n\n";
        
        // Show card effects
        resultText += "<b>Effects:</b>\n";
        
        // Check for sword effects
        if (lastPlayerCard == CardType.Sword && lastEnemyCard != CardType.Shield)
        {
            resultText += "• <color=red>Sword Attack!</color> Enemy lost an additional card\n";
        }
        else if (lastEnemyCard == CardType.Sword && lastPlayerCard != CardType.Shield)
        {
            resultText += "• <color=red>Sword Attack!</color> Player lost an additional card\n";
        }
        else if ((lastPlayerCard == CardType.Sword && lastEnemyCard == CardType.Shield) ||
                 (lastEnemyCard == CardType.Sword && lastPlayerCard == CardType.Shield))
        {
            resultText += "• <color=green>Shield Blocked!</color> Sword attack was blocked\n";
        }
        
        // Check for poison effects
        if (lastPlayerCard == CardType.Poison)
        {
            resultText += "• <color=purple>Poison!</color> Enemy will skip next drawing turn\n";
        }
        if (lastEnemyCard == CardType.Poison)
        {
            resultText += "• <color=purple>Poison!</color> Player will skip next drawing turn\n";
        }
        
        // Check for fate effects
        if (lastPlayerCard == CardType.Fate)
        {
            resultText += "• <color=yellow>Fate!</color> Player gained an additional card\n";
        }
        if (lastEnemyCard == CardType.Fate)
        {
            resultText += "• <color=yellow>Fate!</color> Enemy gained an additional card\n";
        }
        
        // Show hand sizes
        resultText += $"\n<b>Hand Sizes:</b>\n";
        resultText += $"Player: {playerHand.HandSize} cards\n";
        resultText += $"Enemy: {enemyHand.HandSize} cards\n";
        
        // Show deck status
        int remainingCards = cardDeck?.RemainingCards ?? 0;
        resultText += $"Deck: {remainingCards} cards remaining";
        
        roundResultDisplay.text = resultText;
    }
    
    /// <summary>
    /// Clears the round result display
    /// </summary>
    private void ClearRoundResultDisplay()
    {
        if (roundResultDisplay != null)
        {
            roundResultDisplay.text = "";
        }
    }
    
    // Debug methods
    [ContextMenu("Start Game")]
    private void DebugStartGame()
    {
        StartGame();
    }
    
    [ContextMenu("End Game")]
    private void DebugEndGame()
    {
        EndGame();
    }
    
    [ContextMenu("Restart Game")]
    private void DebugRestartGame()
    {
        RestartGame();
    }
}
