using UnityEngine;
using UnityEngine.Tilemaps;

public class ArrowSpawn : MonoBehaviour
{
    public GameObject arrowPrefab; //trash prefab
    public Tilemap cueTilemap; //ground tilemap

    public int arrowAmount;

    void Start()
    {
        arrowAmount = Random.Range(3, 7); //range of trash amount

        BoundsInt bounds = cueTilemap.cellBounds;

        for (int i = 0; i < arrowAmount; i++)
        {
            for (int attempt = 0; attempt < 100; attempt++)
            {
                int x = Random.Range(bounds.xMin, bounds.xMax);
                int y = Random.Range(bounds.yMin, bounds.yMax);

                Vector3Int cellPosition = new Vector3Int(x, y, 0);

                if (cueTilemap.HasTile(cellPosition))
                {
                    Vector3 spawnPosition = cueTilemap.GetCellCenterWorld(cellPosition);

                    Instantiate(arrowPrefab, spawnPosition, Quaternion.identity);

                    break;
                }
            }
        }
    }
}
