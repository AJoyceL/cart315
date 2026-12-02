using UnityEngine;
using TMPro;

public class RestockingController : MonoBehaviour
{
    public TMP_Text shelfText;

    private int shelfCount;

    public void AddShelf()
    {
        shelfCount++;
        UpdateRestockText();
    }

    public void RestockShelf()
    {
        shelfCount--;
        UpdateRestockText();
    }

    void UpdateRestockText()
    {
        shelfText.text = "Restock: " + shelfCount;
    }
}
