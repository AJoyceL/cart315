using UnityEngine;
using UnityEngine.InputSystem;


public class Cleaning : MonoBehaviour
{
    private bool playerOver;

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
        if (playerOver && Keyboard.current.spaceKey.isPressed)
        {
            Destroy(gameObject);
            Debug.Log("Trash cleaned");
        }
    }
}
