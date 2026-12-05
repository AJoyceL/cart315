
using UnityEngine;
using UnityEngine.InputSystem;

public class Restocking : MonoBehaviour
{
    private bool playerOver;
    private bool arrowON;
    private GameObject arrow;
    public AudioSource restockSound;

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
            Debug.Log("Arrow detected!");
        }
    }


    void Update()
    {
        if (playerOver && arrowON && arrow != null && BoxOver.hasBox &&  Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Destroy(arrow);

            arrowON = false;
            arrow = null;

            BoxOver.hasBox = false;
            BoxOver.boxUIImage.SetActive(false);
            restockSound.Play();

            restockingController.RestockShelf();

            Debug.Log("Shelf restocked!");

            UpdatePrompt();
        }
    }

    void UpdatePrompt()
    {
        if (playerOver && arrowON && arrow != null && BoxOver.hasBox)
        {
            Keybinds.restockKey();
        }
        else if (playerOver && arrowON && arrow != null)
        {
            Keybinds.restockInfoKey();
        }
        else
        {
            Keybinds.clearKey();
        }
    }
}
