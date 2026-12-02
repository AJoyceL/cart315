using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class ArrowSpawn : MonoBehaviour
{
    public GameObject arrowPrefab; //trash prefab
    public Tilemap cueTilemap; //ground tilemap

    private RestockingController restockingController;

    public int arrowAmount;

    void Start()
    {
        restockingController = FindFirstObjectByType<RestockingController>();

        arrowAmount = Random.Range(5, 9); //range of trash amount

        BoundsInt bounds = cueTilemap.cellBounds;

        List<Vector3Int> usedPos = new List<Vector3Int>(); 

        for (int i = 0; i < arrowAmount; i++)
        {
            for (int attempt = 0; attempt < 100; attempt++)
            {
                int x = Random.Range(bounds.xMin, bounds.xMax);
                int y = Random.Range(bounds.yMin, bounds.yMax);

                Vector3Int cellPosition = new Vector3Int(x, y, 0);

                if (cueTilemap.HasTile(cellPosition) && !usedPos.Contains(cellPosition))
                {
                    Vector3 spawnPosition = cueTilemap.GetCellCenterWorld(cellPosition);

                    Instantiate(arrowPrefab, spawnPosition, Quaternion.identity);

                    usedPos.Add(cellPosition);
                    
                    restockingController.AddShelf();

                    break;
                }
            }
        }
    }
}
