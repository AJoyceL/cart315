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
        if (playerOver && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (cleaningController != null)
            {
                cleaningController.CleanTrash();
            }

            Destroy(gameObject);

            Debug.Log("Trash cleaned!");
        }
    }
}