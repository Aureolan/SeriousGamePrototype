using UnityEngine;

public class CardManager : MonoBehaviour
{
    [SerializeField] private Transform cardPanel; // Alt panel (CardPanel)
    [SerializeField] private GameObject cardPrefab; // CardUI prefab’ý
    [SerializeField] private CardData[] availableCards; // Elimizdeki kartlar

    void Start()
    {
        foreach (CardData card in availableCards)
        {
            GameObject cardGO = Instantiate(cardPrefab, cardPanel);
            CardUI ui = cardGO.GetComponent<CardUI>();
            ui.cardData = card;
            //cardGO.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = card.cardName + "\n" + card.description;
            //cardGO.GetComponentInChildren<SpriteRenderer>().sprite = card.icon;
        }
    }
}
