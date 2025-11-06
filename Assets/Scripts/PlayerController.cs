using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public int gridX, gridY;

    public void SetPosition(int x, int y)
    {
        gridX = x;
        gridY = y;
        transform.position = TileMap.tileGrid[x, y].transform.position;
    }

    public void MoveByCard(CardData card)
    {
        int newX = gridX + card.moveX;
        int newY = gridY + card.moveY;

        // Grid sýnýrlarý içinde mi?
        if (newX >= 0 && newX < TileMap.tileGrid.GetLength(0) &&
            newY >= 0 && newY < TileMap.tileGrid.GetLength(1))
        {
            gridX = newX;
            gridY = newY;

            transform.position = TileMap.tileGrid[gridX, gridY].transform.position;

            // Gidilen tile’ý yeþile boya
            SpriteRenderer sr = TileMap.tileGrid[gridX, gridY].GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = Color.green;

            if (card.moveX > 1)
            {
                SpriteRenderer dr = TileMap.tileGrid[gridX - 1, gridY].GetComponent<SpriteRenderer>();
                if (dr != null)
                {
                    dr.color = Color.green;
                }
            }


            if (card.moveY > 1)
            {
                SpriteRenderer cr = TileMap.tileGrid[gridX, gridY-1].GetComponent<SpriteRenderer>();
                if (cr != null)
                {
                    cr.color = Color.green;
                }
            }
        }
    }
}
