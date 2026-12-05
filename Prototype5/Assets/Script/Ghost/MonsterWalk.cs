
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public class MonsterPatrol : MonoBehaviour
{
    public Tilemap groundTilemap;

    public float moveSpeed = 2f;
    public float waitTime = 2f;
    private float sightRange = 6f;
    private float atkRange = .5f;
    public AudioSource ghostMoan;

    private Vector3 targetPosition;
    private float waitTimer;
    private bool waiting;
    private bool playerInSight;
    private bool playerInAtkRange;

    Transform target;
    Vector2 moveDirection;
    Rigidbody2D rb;
    BoxCollider2D boxCollider;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Start()
    {
        ChooseDestination();
        ghostMoan.Play();

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            target = player.transform;
        }
    }

    void Update()
    {
        if (target)
        {
            // Check if player is within range
            float distance = Vector2.Distance(transform.position, target.position);

            playerInSight = distance <= sightRange;
            playerInAtkRange = distance <= atkRange;

            // Attack if player is close enough
            if (playerInAtkRange)
            {
                Attack();
                return;
            }

            // Chase if player is within sight range
            if (playerInSight)
            {
                moveDirection = (target.position - transform.position).normalized;

                float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
                rb.rotation = angle - 90f;

                return;
            }
        }

        // Patrol when player is outside sight range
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

        moveDirection = (targetPosition - transform.position).normalized;

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            waiting = true;
            waitTimer = 0f;
        }
    }

    private void FixedUpdate()
    {
        if (playerInAtkRange || waiting)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = moveDirection * moveSpeed;
        }
    }

    void Attack()
    {
        rb.linearVelocity = Vector2.zero;
        Restart.GhostCaught();

        string currentScene = SceneManager.GetActiveScene().name;
        
        Restart.PreviousScene = currentScene;
        SceneManager.LoadScene("Lose");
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
