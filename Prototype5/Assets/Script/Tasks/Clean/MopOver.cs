using UnityEngine;
using UnityEngine.InputSystem;

public class MopOver : MonoBehaviour
{
    // Tracks whether the player is inside the mop's trigger area.
    private bool playerOver;

    // References to the mop UI, pickup sound, and player's Transform.
    public GameObject mopUI;
    public AudioSource mopPickupSound;
    public Transform player;

    // Tracks whether the player currently has the mop.
    public static bool hasMop = false;

    // References to the mop's visual and collision components.
    private SpriteRenderer mopRenderer;
    private Collider2D mopCollider;

    void Start()
    {
        // Make sure the player starts without the mop.
        hasMop = false;

        // Hide the mop icon from the UI at the start.
        mopUI.SetActive(false);

        // Get the SpriteRenderer and Collider2D attached to the mop.
        mopRenderer = GetComponent<SpriteRenderer>();
        mopCollider = GetComponent<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player enters the mop's trigger area.
        if (other.CompareTag("Player"))
        {
            playerOver = true;

            // Display the prompt to pick up the mop.
            Keybinds.mopKey();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player leaves the mop's trigger area.
        if (other.CompareTag("Player"))
        {
            playerOver = false;

            // Clear the pickup prompt.
            Keybinds.clearKey();
        }
    }

    void Update()
    {
        // Pick up the mop when the player is nearby and presses Space.
        if (playerOver && Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
        {
            // Set the mop as collected and display its UI icon.
            hasMop = true;
            mopUI.SetActive(true);

            // Play the mop pickup sound.
            mopPickupSound.Play();

            // Hide the mop sprite and disable its collider.
            mopCollider.enabled = false;
            mopRenderer.enabled = false;

            Debug.Log("Mop picked up!");
        }

        // Put away the mop when the player presses Tab outside its trigger area.
        if (Keyboard.current != null && Keyboard.current.tabKey.isPressed && !playerOver && hasMop)
        {
            // Hide the mop UI icon and update the player's mop status.
            mopUI.SetActive(false);
            hasMop = false;

            // Play the mop sound.
            mopPickupSound.Play();

            // Move the mop to the player's position.
            transform.position = player.position;

            // Make the mop visible and enable its collider again.
            mopRenderer.enabled = true;
            mopCollider.enabled = true;

            Debug.Log("Mop put away!");
        }
    }
}