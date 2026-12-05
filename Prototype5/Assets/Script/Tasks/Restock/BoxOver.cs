using UnityEngine;
using UnityEngine.InputSystem;

public class BoxOver : MonoBehaviour
{
    // Tracks whether the player is inside the box's trigger area.
    private bool playerOver;

    // References to the box UI icon and pickup sound.
    public GameObject boxUI;
    public AudioSource boxPickupSound;

    // Tracks whether the player currently has a box.
    public static bool hasBox = false;

    // Stores a reference to the box UI so other scripts can access it.
    public static GameObject boxUIImage;

    void Start()
    {
        // Store the box UI reference for other scripts.
        boxUIImage = boxUI;

        // Hide the box icon when the game starts.
        boxUI.SetActive(false);

        // Make sure the player starts without a box.
        hasBox = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player enters the box's trigger area.
        if (other.CompareTag("Player"))
        {
            playerOver = true;

            // Display the prompt to pick up the box.
            Keybinds.boxKey();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player leaves the box's trigger area.
        if (other.CompareTag("Player"))
        {
            playerOver = false;

            // Clear the pickup prompt.
            Keybinds.clearKey();
        }
    }

    void Update()
    {
        // Pick up the box when the player is nearby, presses Q, and does not already have one.
        if (playerOver && Keyboard.current != null && Keyboard.current.qKey.isPressed && !hasBox)
        {
            // Update the player's box status and display the UI icon.
            hasBox = true;
            boxUI.SetActive(true);

            // Play the box pickup sound.
            boxPickupSound.Play();

            Debug.Log("Box picked up!");
        }
    }
}