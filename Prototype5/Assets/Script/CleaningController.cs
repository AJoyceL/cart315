using TMPro;
using UnityEngine;

public class CleaningController : MonoBehaviour
{
    public TMP_Text trashText;

    private int trashCount;

    public void AddTrash()
    {
        trashCount++;
        UpdateText();
    }

    public void CleanTrash()
    {
        trashCount--;
        UpdateText();
    }

    void UpdateText()
    {
        trashText.text = "Trash: " + trashCount;
    }
}