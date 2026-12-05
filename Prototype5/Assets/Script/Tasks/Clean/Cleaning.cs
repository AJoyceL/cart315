using UnityEngine;
using UnityEngine.InputSystem;

public class Cleaning : MonoBehaviour
{
    // Tracks whether the player is inside the trash's trigger area.
    private bool playerOver;

    // Reference to the AudioSource used to play the sweeping sound.
    private AudioSource sweepSound;

    // Reference to the script that manages the trash count.
    private CleaningController cleaningController;

    void Awake()
    {
        // Find the CleaningController in the scene.
        cleaningController = FindFirstObjectByType<CleaningController>();

        // Find the Sweep GameObject and get its AudioSource component.
        sweepSound = GameObject.Find("Sweep").GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object entering the trigger is the player.
        if (other.CompareTag("Player"))
        {
            playerOver = true;

            // Display the appropriate prompt depending on whether the player has a mop.
            if (MopOver.hasMop)
            {
                Keybinds.cleanKey();
            }
            else
            {
                Keybinds.cleanInfoKey();
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player leaves the trash's trigger area.
        if (other.CompareTag("Player"))
        {
            playerOver = false;

            // Clear the cleaning prompt.
            Keybinds.clearKey();
        }
    }

    void Update()
    {
        // Check if the player is nearby, has a mop, and is pressing Space.
        if (playerOver && MopOver.hasMop && Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
        {
            // Decrease the remaining trash count.
            cleaningController.CleanTrash();

            // Play the sweeping sound.
            sweepSound.Play();

            // Destroy the trash object after it has been cleaned.
            Destroy(gameObject);

            Debug.Log("Trash cleaned!");
        }
    }
}