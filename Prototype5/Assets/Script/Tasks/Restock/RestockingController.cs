using UnityEngine;
using TMPro;

public class RestockingController : MonoBehaviour
{
    // Reference to the TextMeshPro UI element that displays the shelf count.
    public TMP_Text shelfText;

    // Tracks the number of shelves that still need to be restocked.
    private int shelfCount;

    // Increases the shelf count when a new shelf needs restocking.
    public void AddShelf()
    {
        shelfCount++;

        // Update the UI to display the new shelf count.
        UpdateRestockText();
    }

    // Decreases the shelf count when a shelf has been restocked.
    public void RestockShelf()
    {
        shelfCount--;

        // Update the UI to display the new shelf count.
        UpdateRestockText();
    }

    // Updates the UI text to show the current number of shelves to restock.
    void UpdateRestockText()
    {
        shelfText.text = "Restock: " + shelfCount;
    }
}