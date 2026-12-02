using UnityEngine;
using UnityEngine.Tilemaps;

public class MonsterPatrol : MonoBehaviour
{
    public Tilemap groundTilemap;

    public float moveSpeed = 2f;
    public float waitTime = 2f;

    private Vector3 targetPosition;
    private float waitTimer;
    private bool waiting;

    void Start()
    {
        ChooseDestination();
    }

    void Update()
    {
        if (waiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                waiting = false;
                ChooseDestination();
            }

            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            waiting = true;
            waitTimer = 0f;
        }
    }

    void ChooseDestination()
    {
        BoundsInt bounds = groundTilemap.cellBounds;

        for (int i = 0; i < 100; i++)
        {
            int x = Random.Range(bounds.xMin, bounds.xMax);
            int y = Random.Range(bounds.yMin, bounds.yMax);

            Vector3Int cell = new Vector3Int(x, y, 0);

            if (groundTilemap.HasTile(cell))
            {
                targetPosition = groundTilemap.GetCellCenterWorld(cell);
                return;
            }
        }
    }
}