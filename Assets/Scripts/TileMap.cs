using UnityEngine;

public class TileMap : MonoBehaviour
{
    [SerializeField] GameObject tilePrefab;
    [SerializeField] int sizeX = 5;
    [SerializeField] int sizeY = 6;
    private float x = 0.36f;
    private float y = 3.33f;

    public static BaseTile[,] tileGrid; // Tüm tile'lara eriþim için
    [SerializeField] GameObject startFlagPrefab;
    [SerializeField] GameObject targetFlagPrefab;

    [SerializeField] GameObject playerPrefab;
    void Start()
    {
        tileGrid = new BaseTile[sizeY, sizeX]; // [i, j] þeklinde eriþim yapýlacak

        for (int i = 0; i < sizeY; i++)
        {
            for (int j = 0; j < sizeX; j++)
            {
                GameObject tile = Instantiate(tilePrefab, new Vector3(i * (-0.70f) + j * (0.73f) + x, i * (-0.35f) + j * (-0.37f) + y, 0), Quaternion.Euler(new Vector3(60.189f, -2.615f, 43.748f)));
                tile.name = $"Tile_{i}_{j}";

                BaseTile tileScript = tile.GetComponent<BaseTile>();
                if (tileScript != null)
                {
                    tileScript.SetCoordinates(i, j);

                    string[] types = { "Empty", "Solar", "Plastic", "Fossil" };
                    tileScript.conceptType = types[Random.Range(0, types.Length)];

                    tileGrid[i, j] = tileScript; // grid'e ekle
                }
            }
        }
        PlaceFlagsAndPlayer();

    }

    private void PlaceFlagsAndPlayer()
    {
        // Örnek olarak sabit baþlatma (dilersen rastgele seçebilirim)
        BaseTile startTile = tileGrid[0, 0];
        BaseTile targetTile = tileGrid[sizeY - 1, sizeX - 1];

        // Flagleri instantiate et
        Instantiate(startFlagPrefab, startTile.transform.position , Quaternion.identity);
        Instantiate(targetFlagPrefab, targetTile.transform.position , Quaternion.identity);

        // Oyuncuyu baþlat
        GameObject player = Instantiate(playerPrefab, startTile.transform.position, Quaternion.identity);

        // Oyuncuya koordinat ver
        PlayerController pc = player.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.SetPosition(startTile.gridX, startTile.gridY);
        }
    }

}
