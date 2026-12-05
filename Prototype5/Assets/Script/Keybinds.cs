using UnityEngine;
using TMPro;

public class Keybinds : MonoBehaviour
{
    // Reference to the TextMeshPro UI element that displays interaction prompts.
    public TMP_Text KeysText;

    // Stores the current interaction prompt.
    private static string keybindsText = "";

    // Variables previously used for camera positioning and smoothing.
    // [SerializeField] private Vector3 offset;
    // [SerializeField] private float damping = 0.1f;
    // public Transform target;

    // Stores the camera's movement velocity for SmoothDamp.
    // private Vector3 vel = Vector3.zero;

    void Start()
    {
        // Display the current interaction prompt when the game starts.
        KeysText.text = keybindsText;
    }

    void Update()
    {
        // Keep the UI text updated whenever the interaction prompt changes.
        KeysText.text = keybindsText;
    }

    // Displays the prompt for picking up a box.
    public static void boxKey()
    {
        keybindsText = "Press Q to pick up";
    }

    // Displays the prompt for restocking a shelf.
    public static void restockKey()
    {
        keybindsText = "Press E to restock";
    }

    // Displays an information message when the player does not have a box.
    public static void restockInfoKey()
    {
        keybindsText = "You need a box to restock";
    }

    // Displays the prompts for picking up and putting down a mop.
    public static void mopKey()
    {
        keybindsText = "Press SPACE to pick up Press TAB to put down";
    }

    // Displays the prompt for cleaning trash.
    public static void cleanKey()
    {
        keybindsText = "Press SPACE to clean";
    }

    // Displays an information message when the player does not have a mop.
    public static void cleanInfoKey()
    {
        keybindsText = "You need a mop to clean";
    }

    // Clears the interaction prompt from the UI.
    public static void clearKey()
    {
        keybindsText = "";
    }
}