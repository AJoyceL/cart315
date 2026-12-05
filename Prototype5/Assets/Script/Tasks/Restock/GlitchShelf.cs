using UnityEngine;
using UnityEngine.Tilemaps;

public class GlitchShelf : MonoBehaviour
{
    // Reference to the TilemapRenderer component.
    private TilemapRenderer tilemapRenderer;

    // Controls how quickly the shelf flickers.
    public float glitchSpeed = 0.15f;

    // Tracks the time until the next visibility change.
    private float timer;

    void Start()
    {
        // Get the TilemapRenderer attached to the shelf.
        tilemapRenderer = GetComponent<TilemapRenderer>();

        // Make sure the shelf is visible when the game starts.
        tilemapRenderer.enabled = true;

        // Initialize the timer using the glitch speed.
        timer = glitchSpeed;
    }

    void Update()
    {
        // Decrease the timer based on the time passed since the last frame.
        timer -= Time.deltaTime;

        // Check if the timer has reached zero.
        if (timer <= 0f)
        {
            // Toggle the shelf's visibility to create a flickering effect.
            tilemapRenderer.enabled = !tilemapRenderer.enabled;

            // Reset the timer before the next visibility change.
            timer = glitchSpeed;
        }
    }
}