using UnityEngine;
using TMPro;

public enum CardType
{
    Sword,
    Shield,
    Poison,
    Fate
}

public class Card : MonoBehaviour
{
    [Header("Card Information")]
    public CardType cardType;
    public string nameText;
    public string descriptionText;
    
    [Header("UI References")]
    public TextMeshProUGUI nameTextUI;
    public TextMeshProUGUI descriptionTextUI;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateCardName();
        UpdateCardDescription();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void UpdateCardName()
    {
        if (nameTextUI != null)
        {
            nameTextUI.text = cardType.ToString();
        }
    }
    
    public void UpdateCardDescription()
    {
        if (descriptionTextUI != null)
        {
            descriptionTextUI.text = descriptionText;
        }
    }
    
    public string GetCardTypeName()
    {
        return cardType.ToString();
    }
}
