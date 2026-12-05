using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class ArrowSpawn : MonoBehaviour
{
    // References to the arrow prefab and cue tilemap.
    public GameObject arrowPrefab;
    public Tilemap cueTilemap;

    // Reference to the script that manages the number of shelves to restock.
    private RestockingController restockingController;

    // Stores the randomly selected number of arrows to spawn.
    public int arrowAmount;

    void Start()
    {
        // Find the RestockingController in the scene.
        restockingController = FindFirstObjectByType<RestockingController>();

        // Choose a random number of arrows between 5 and 8.
        arrowAmount = Random.Range(5, 9);

        // Get the boundaries of the cue tilemap.
        BoundsInt bounds = cueTilemap.cellBounds;

        // Create a list to keep track of cells that have already been used.
        List<Vector3Int> usedPos = new List<Vector3Int>();

        // Repeat until the selected number of arrows has been spawned.
        for (int i = 0; i < arrowAmount; i++)
        {
            // Try up to 100 random positions to find a valid tile.
            for (int attempt = 0; attempt < 100; attempt++)
            {
                // Choose a random cell within the tilemap boundaries.
                int x = Random.Range(bounds.xMin, bounds.xMax);
                int y = Random.Range(bounds.yMin, bounds.yMax);

                // Create a cell position using the random coordinates.
                Vector3Int cellPosition = new Vector3Int(x, y, 0);

                // Check that the cell contains a tile and has not already been used.
                if (cueTilemap.HasTile(cellPosition) && !usedPos.Contains(cellPosition))
                {
                    // Get the world position at the center of the selected tile.
                    Vector3 spawnPosition = cueTilemap.GetCellCenterWorld(cellPosition);

                    // Spawn the arrow prefab at the selected position.
                    Instantiate(arrowPrefab, spawnPosition, Quaternion.identity);

                    // Add the cell to the list to prevent another arrow spawning there.
                    usedPos.Add(cellPosition);

                    // Increase the shelf count in the RestockingController.
                    restockingController.AddShelf();

                    // Stop searching once a valid position has been found.
                    break;
                }
            }
        }
    }
}