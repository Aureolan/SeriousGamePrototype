using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI; // UI bileþenlerini kullanmak için

public class BaseTile : MonoBehaviour, IDropHandler
{
    public int gridX;
    public int gridY;
    public bool isOccupied = false;
    public string conceptType = ""; // Örn: "Solar", "Fossil", "Plastic"

    public CardData assignedCard; // Bu tile'a atanmýþ kart

    [SerializeField] private Image iconDisplay; // Kart ikonunu göstermek için UI Image (isteðe baðlý)
    public void OnDrop(PointerEventData eventData)
    {
        CardUI droppedCard = eventData.pointerDrag.GetComponent<CardUI>();
        if (droppedCard != null)
        {
            droppedCard.UseCardOnTile(this);
        }
    }

    public void AssignCard(CardData newCard)
    {
        assignedCard = newCard;

        // Kart görselini tile üstünde göster (varsa)
        if (iconDisplay != null && assignedCard.icon != null)
        {
            iconDisplay.sprite = assignedCard.icon;
            iconDisplay.enabled = true;
        }

        Debug.Log($"Card '{assignedCard.cardName}' assigned to tile ({gridX}, {gridY})");
    }

    public void ApplyCardEffect(CardData card)
    {
        Debug.Log("DENEME");
        // Örnek oyuncuyu bulalým (etiketle tanýmlý olabilir)
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Player not found! Tag 'Player' atanmýþ mý kontrol et.");
            return;
        }

        // 1. Oyuncuyu hareket ettir
        if (card.moveX != 0 || card.moveY != 0)
        {
            Vector3 move = new Vector3(card.moveX, card.moveY, 0);
            player.transform.position += move;
            Debug.Log($"Moved player by: {move}");
        }

        // 2. Oyuncunun canýný deðiþtir
        if (card.healthChange != 0)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.ChangeHealth(card.healthChange);
            }
            else
            {
                Debug.LogWarning("PlayerHealth component not found on Player.");
            }
        }
    }

    public void SetCoordinates(int x, int y)
    {
        gridX = x;
        gridY = y;
    }

    public void MarkAsVisited()
    {
        GetComponent<SpriteRenderer>().color = Color.green;
    }

}
