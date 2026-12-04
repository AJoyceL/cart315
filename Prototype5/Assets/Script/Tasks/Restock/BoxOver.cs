
using UnityEngine;
using UnityEngine.InputSystem;

public class BoxOver : MonoBehaviour
{
    private bool playerOver;

    public GameObject boxUI;

    public static bool hasBox = false;

    void Start()
    {
        boxUI.SetActive(false);
        hasBox = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = false;
        }
    }

    void Update()
    {
        if (playerOver && Keyboard.current != null &&
            Keyboard.current.eKey.isPressed)
        {
            hasBox = true;
            boxUI.SetActive(true);

            Debug.Log("Box picked up!");
        }
    }
}
