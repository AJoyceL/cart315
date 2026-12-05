using UnityEngine;
using UnityEngine.Tilemaps;

public class Trash : MonoBehaviour
{
    // References to the trash prefab and ground tilemap.
    public GameObject trashPrefab;
    public Tilemap groundTilemap;

    // Reference to the script that manages the trash count.
    private CleaningController cleaningController;

    // Stores the randomly selected number of trash objects to spawn.
    public int trashAmount;

    void Start()
    {
        // Find the CleaningController in the scene.
        cleaningController = FindFirstObjectByType<CleaningController>();

        // Choose a random number of trash objects between 4 and 9.
        trashAmount = Random.Range(4, 10);

        // Get the boundaries of the ground tilemap.
        BoundsInt bounds = groundTilemap.cellBounds;

        // Repeat until the selected number of trash objects has been spawned.
        for (int i = 0; i < trashAmount; i++)
        {
            // Try up to 100 random positions to find a valid ground tile.
            for (int attempt = 0; attempt < 100; attempt++)
            {
                // Choose a random cell within the tilemap boundaries.
                int x = Random.Range(bounds.xMin, bounds.xMax);
                int y = Random.Range(bounds.yMin, bounds.yMax);

                // Create a cell position using the random coordinates.
                Vector3Int cellPosition = new Vector3Int(x, y, 0);

                // Check whether the selected cell contains a ground tile.
                if (groundTilemap.HasTile(cellPosition))
                {
                    // Get the world position at the center of the selected tile.
                    Vector3 spawnPosition = groundTilemap.GetCellCenterWorld(cellPosition);

                    // Spawn the trash prefab at the selected position.
                    Instantiate(trashPrefab, spawnPosition, Quaternion.identity);

                    // Increase the trash counter in the UI.
                    cleaningController.AddTrash();

                    // Stop searching once a valid position has been found.
                    break;
                }
            }
        }
    }
}