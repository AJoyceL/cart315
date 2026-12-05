using UnityEngine;
using UnityEngine.Tilemaps;

public class MonsterPresence : MonoBehaviour
{
    // References to the ground tilemap and player.
    public Tilemap groundTilemap;
    public Transform player;

    // Distance at which the monster becomes visible to the player.
    public float detectionRange = 6f;

    private SpriteRenderer ghostRenderer;
    private float timer;
    private bool isMonsterPresent;

    void Start()
    {
        // Get the monster's SpriteRenderer.
        ghostRenderer = GetComponent<SpriteRenderer>();

        // Hide the monster when the game starts.
        ghostRenderer.enabled = false;

        // Set a random timer before the monster changes visibility.
        timer = Random.Range(5f, 20f);
    }

    void Update()
    {
        // Stop checking if no player has been assigned.
        if (player == null) return;

        // Calculate the distance between the monster and the player.
        float distance = Vector2.Distance(transform.position, player.position);

        // If the player is within detection range, make the monster visible.
        if (distance <= detectionRange)
        {
            isMonsterPresent = true;
            ghostRenderer.enabled = true;
        }
        else
        {
            // Otherwise, count down the timer.
            timer -= Time.deltaTime;

            // When the timer reaches zero, toggle the monster's visibility.
            if (timer <= 0f)
            {
                isMonsterPresent = !isMonsterPresent;
                ghostRenderer.enabled = isMonsterPresent;

                // Set a new random timer before the next visibility change.
                timer = Random.Range(5f, 20f);
            }
        }
    }
}