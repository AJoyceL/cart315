using UnityEngine;
using TMPro;

public class Keybinds : MonoBehaviour
{
    public TMP_Text KeysText;
    private static string keybindsText = "";

    void Start()
    {
        KeysText.text = keybindsText;
    }

    void Update()
    {
        KeysText.text = keybindsText;
    }

    public static void restockKey()
    {
        keybindsText = "Press E to restock.";
    }

    public static void cleanKey()
    {
        keybindsText = "Press SPACE to clean.";
    }

    public static void clearKey()
    {
        keybindsText = "";
    }
}