using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public class MonsterPatrol : MonoBehaviour
{
    // Reference to the ground tilemap used to choose patrol destinations.
    public Tilemap groundTilemap;

    // Monster movement and detection settings.
    public float moveSpeed = 2f;
    public float waitTime = 2f;
    private float sightRange = 6f;
    private float atkRange = .5f;

    // Audio played when the monster starts.
    public AudioSource ghostMoan;

    // Stores the monster's current patrol destination.
    private Vector3 targetPosition;

    // Controls how long the monster waits at each destination.
    private float waitTimer;
    private bool waiting;

    // Tracks whether the player is within detection or attack range.
    private bool playerInSight;
    private bool playerInAtkRange;

    // References to the player and monster components.
    Transform target;
    Vector2 moveDirection;
    Rigidbody2D rb;
    BoxCollider2D boxCollider;

    void Awake()
    {
        // Get the Rigidbody2D and BoxCollider2D attached to the monster.
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Start()
    {
        // Choose the monster's first patrol destination.
        ChooseDestination();

        // Play the monster's moaning sound.
        ghostMoan.Play();

        // Find the player using the Player tag.
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // Store the player's Transform if the player exists.
        if (player != null)
        {
            target = player.transform;
        }
    }

    void Update()
    {
        // Check the player's position if a target has been found.
        if (target)
        {
            // Calculate the distance between the monster and the player.
            float distance = Vector2.Distance(transform.position, target.position);

            // Check whether the player is within sight or attack range.
            playerInSight = distance <= sightRange;
            playerInAtkRange = distance <= atkRange;

            // Attack the player if they are close enough.
            if (playerInAtkRange)
            {
                Attack();
                return;
            }

            // Chase the player if they are within sight range.
            if (playerInSight)
            {
                // Calculate the direction towards the player.
                moveDirection = (target.position - transform.position).normalized;

                // Rotate the monster to face the player.
                float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
                rb.rotation = angle - 90f;

                return;
            }
        }

        // Continue patrolling when the player is outside sight range.

        // Wait at the current destination before choosing another one.
        if (waiting)
        {
            waitTimer += Time.deltaTime;

            // Stop waiting once the wait time has passed.
            if (waitTimer >= waitTime)
            {
                waiting = false;
                ChooseDestination();
            }

            return;
        }

        // Move towards the current patrol destination.
        moveDirection = (targetPosition - transform.position).normalized;

        // Check whether the monster has reached its destination.
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            waiting = true;
            waitTimer = 0f;
        }
    }

    private void FixedUpdate()
    {
        // Stop the monster while attacking or waiting at a destination.
        if (playerInAtkRange || waiting)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            // Move the monster in the calculated direction.
            rb.linearVelocity = moveDirection * moveSpeed;
        }
    }

    void Attack()
    {
        // Stop the monster's movement.
        rb.linearVelocity = Vector2.zero;

        // Record that the ghost caught the player.
        Restart.GhostCaught();

        // Save the current scene so the player can restart it later.
        string currentScene = SceneManager.GetActiveScene().name;
        Restart.PreviousScene = currentScene;

        // Load the Lose scene.
        SceneManager.LoadScene("Lose");
    }

    void ChooseDestination()
    {
        // Get the boundaries of the ground tilemap.
        BoundsInt bounds = groundTilemap.cellBounds;

        // Try up to 100 random positions to find a valid ground tile.
        for (int i = 0; i < 100; i++)
        {
            // Choose a random cell within the tilemap boundaries.
            int x = Random.Range(bounds.xMin, bounds.xMax);
            int y = Random.Range(bounds.yMin, bounds.yMax);

            Vector3Int cell = new Vector3Int(x, y, 0);

            // Check whether the selected cell contains a ground tile.
            if (groundTilemap.HasTile(cell))
            {
                // Set the center of that cell as the monster's next destination.
                targetPosition = groundTilemap.GetCellCenterWorld(cell);
                return;
            }
        }
    }
}