using UnityEngine;

public class Restocking : MonoBehaviour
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
}
