using TMPro;
using UnityEngine;

public class CleaningController : MonoBehaviour
{
    public TMP_Text trashText;

    private int trashCount;

    public void AddTrash()
    {
        trashCount++;
        UpdateCleanText();
    }

    public void CleanTrash()
    {
        trashCount--;
        UpdateCleanText();
    }

    void UpdateCleanText()
    {
        trashText.text = "Clean: " + trashCount;
    }
}