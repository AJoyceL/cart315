
using UnityEngine;
using UnityEngine.InputSystem;

public class Restocking : MonoBehaviour
{
    private bool playerOver;
    private bool arrowON;
    private GameObject arrow;

    private RestockingController restockingController;

    void Awake()
    {
        restockingController = FindFirstObjectByType<RestockingController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = true;
            UpdatePrompt();
        }

        if (other.CompareTag("Arrow"))
        {
            arrowON = true;
            arrow = other.gameObject;
            UpdatePrompt();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = false;
            UpdatePrompt();
        }

        if (other.CompareTag("Arrow"))
        {
            arrowON = false;
            arrow = null;
            UpdatePrompt();
        }
    }

    void Update()
    {
        if (playerOver && arrowON && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Destroy(arrow);
            arrowON = false;
            arrow = null;
            
            restockingController.RestockShelf();

            Debug.Log("Shelf restocked!");
        }
    }
    void UpdatePrompt()
    {
        if (playerOver && arrowON)
        {
            Keybinds.restockKey();
        }
        else
        {
            Keybinds.clearKey();
        }
    }
}
