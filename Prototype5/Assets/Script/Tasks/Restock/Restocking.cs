using UnityEngine;
using UnityEngine.InputSystem;

public class Restocking : MonoBehaviour
{
    // Tracks whether the player is inside the shelf's trigger area.
    private bool playerOver;

    // Tracks whether an arrow is currently overlapping the shelf.
    private bool arrowON;

    // Stores a reference to the arrow object that needs to be restocked.
    private GameObject arrow;

    // AudioSource used to play the restocking sound.
    public AudioSource restockSound;

    // Reference to the script that manages the number of shelves to restock.
    private RestockingController restockingController;

    void Awake()
    {
        // Find the RestockingController in the scene.
        restockingController = FindFirstObjectByType<RestockingController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player enters the shelf's trigger area.
        if (other.CompareTag("Player"))
        {
            playerOver = true;

            // Update the interaction prompt.
            UpdatePrompt();
        }

        // Check if an arrow enters the shelf's trigger area.
        if (other.CompareTag("Arrow"))
        {
            arrowON = true;

            // Store the arrow that needs to be restocked.
            arrow = other.gameObject;

            // Update the interaction prompt.
            UpdatePrompt();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player leaves the shelf's trigger area.
        if (other.CompareTag("Player"))
        {
            playerOver = false;

            // Update the interaction prompt.
            UpdatePrompt();
        }

        // Check if an arrow leaves the shelf's trigger area.
        if (other.CompareTag("Arrow"))
        {
            arrowON = false;

            // Clear the reference to the arrow.
            arrow = null;

            // Update the interaction prompt.
            UpdatePrompt();

            Debug.Log("Arrow detected!");
        }
    }

    void Update()
    {
        // Check if the player is nearby, an arrow is present, the player has a box,
        // and the E key has been pressed.
        if (playerOver && arrowON && arrow != null && BoxOver.hasBox &&
            Keyboard.current != null && Keyboard.current.eKey.isPressed)
        {
            // Remove the arrow after the shelf has been restocked.
            Destroy(arrow);

            // Reset the arrow tracking variables.
            arrowON = false;
            arrow = null;

            // Consume the box and hide its UI icon.
            BoxOver.hasBox = false;
            BoxOver.boxUIImage.SetActive(false);

            // Play the restocking sound.
            restockSound.Play();

            // Update the number of restocked shelves.
            restockingController.RestockShelf();

            Debug.Log("Shelf restocked!");

            // Refresh the interaction prompt.
            UpdatePrompt();
        }
    }

    void UpdatePrompt()
    {
        // Show the restocking prompt if the player is nearby, an arrow is present,
        // and the player has a box.
        if (playerOver && arrowON && arrow != null && BoxOver.hasBox)
        {
            Keybinds.restockKey();
        }
        // Show an information prompt if an arrow is present but the player has no box.
        else if (playerOver && arrowON && arrow != null)
        {
            Keybinds.restockInfoKey();
        }
        // Clear the prompt if the interaction conditions are not met.
        else
        {
            Keybinds.clearKey();
        }
    }
}