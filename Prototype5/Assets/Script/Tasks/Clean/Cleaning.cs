using UnityEngine;
using UnityEngine.InputSystem;

public class Cleaning : MonoBehaviour
{
    private bool playerOver;
    private AudioSource sweepSound;

    private CleaningController cleaningController;

    void Awake()
    {
        cleaningController = FindFirstObjectByType<CleaningController>();
        sweepSound = GameObject.Find("Sweep").GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = true;

            if (MopOver.hasMop)
            {
                Keybinds.cleanKey();
            }
            else
            {
                Keybinds.cleanInfoKey();
            }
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
        if (playerOver && MopOver.hasMop && Keyboard.current != null &&  Keyboard.current.spaceKey.isPressed)
        {
            cleaningController.CleanTrash();
            sweepSound.Play();

            Destroy(gameObject);

            Debug.Log("Trash cleaned!");
        }
    }
}