
using UnityEngine;
using UnityEngine.InputSystem;

public class BoxOver : MonoBehaviour
{
    private bool playerOver;

    public GameObject boxUI;

    public static bool hasBox = false;
    public static GameObject boxUIImage;

    void Start()
    {
        boxUIImage = boxUI;
        boxUI.SetActive(false);
        hasBox = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = true;
            Keybinds.boxKey();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = false;
            Keybinds.clearKey();
        }
    }

    void Update()
    {
        if (playerOver && Keyboard.current != null && Keyboard.current.qKey.isPressed && !hasBox)
        {
            hasBox = true;
            boxUI.SetActive(true);

            Debug.Log("Box picked up!");
        }
    }
}
