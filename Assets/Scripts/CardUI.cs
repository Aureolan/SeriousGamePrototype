using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public CardData cardData;
    private Transform originalParent;
    private CanvasGroup canvasGroup;
    public Image iconImage;

    public PlayerController player;
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        GetComponent<Button>().onClick.AddListener(OnClickCard);

        iconImage.sprite = cardData.icon; // ikonu atar

    }
    public void UseCardOnTile(BaseTile tile)
    {
        Debug.Log("usecardontilecalisiyor");
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (cardData == null)
        {
            Debug.LogError("cardData boþ!");
        }
        if (player != null)
        {
            player.MoveByCard(cardData);
        }
        else
        {
            Debug.LogError("PlayerController bulunamadý!");
        }

        tile.ApplyCardEffect(cardData);
    }
    public void OnClickCard()
    {
        player.MoveByCard(cardData);
        Debug.Log("clicked");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root); // üst seviyeye taþý
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        // Raycast ile tile tespiti
        Ray ray = Camera.main.ScreenPointToRay(eventData.position);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

        if (hit.collider != null)
        {
            BaseTile tile = hit.collider.GetComponent<BaseTile>();
            if (tile != null)
            {
                UseCardOnTile(tile);
                // Kartý tile objesine de taþýyabilirsin veya baþka iþlem
                transform.SetParent(tile.transform);
                transform.position = tile.transform.position;
                return;
            }
        }

        // Eðer tile bulunamazsa, kartý eski konumuna geri koy
        transform.SetParent(originalParent);
        transform.position = originalParent.position;
    }
}
