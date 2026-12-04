using UnityEngine;
using TMPro;

public class Keybinds : MonoBehaviour
{
    public TMP_Text KeysText;
    private static string keybindsText = "";

    // [SerializeField] private Vector3 offset;
    // [SerializeField] private float damping = 0.1f;
    // public Transform target;

    // private Vector3 vel = Vector3.zero;

    void Start()
    {
        KeysText.text = keybindsText;
    }

    void Update()
    {
        KeysText.text = keybindsText;
    }

    public static void boxKey()
    {
        keybindsText = "Press Q to pick up";
    }

    public static void restockKey()
    {
        keybindsText = "Press E to restock";
    }
    public static void restockInfoKey()
    {
        keybindsText = "You need a box to restock";
    }
    
    public static void mopKey()
    {
        keybindsText = "Press SPACE to pick up Press TAB to put down";
    }

    public static void cleanKey()
    {
        keybindsText = "Press SPACE to clean";
    }

    public static void cleanInfoKey()
    {
        keybindsText = "You need a mop to clean";
    }

    public static void clearKey()
    {
        keybindsText = "";
    }
}