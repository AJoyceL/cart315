using UnityEngine;
using UnityEngine.InputSystem;

public class Cleaning : MonoBehaviour
{
    private bool playerOver;
    private CleaningController cleaningController;

    void Awake()
    {
        cleaningController = FindFirstObjectByType<CleaningController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = true;
            Keybinds.cleanKey();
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
        if (playerOver && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            cleaningController.CleanTrash();

            Destroy(gameObject);

            Debug.Log("Trash cleaned!");
        }
    }
}