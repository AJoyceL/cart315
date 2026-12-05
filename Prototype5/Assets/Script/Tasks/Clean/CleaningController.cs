using TMPro;
using UnityEngine;

public class CleaningController : MonoBehaviour
{
    // Reference to the TextMeshPro UI element that displays the trash count.
    public TMP_Text trashText;

    // Tracks the number of trash objects currently in the scene.
    private int trashCount;

    // Increases the trash count when a new trash object is added.
    public void AddTrash()
    {
        trashCount++;

        // Update the UI to display the new trash count.
        UpdateCleanText();
    }

    // Decreases the trash count when a trash object is cleaned.
    public void CleanTrash()
    {
        trashCount--;

        // Update the UI to display the new trash count.
        UpdateCleanText();
    }

    // Updates the UI text to show the current number of trash objects.
    void UpdateCleanText()
    {
        trashText.text = "Clean: " + trashCount;
    }
}