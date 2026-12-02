using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Restart : MonoBehaviour
{
    public TMP_Text restartText;
    private static string endText;

    void Start()
    {
        restartText.text = endText;
    }
    // Update is called once per frame
    public void ReLoad()
    {
        SceneManager.LoadScene("Day1");
        Debug.Log("Reloading");
    }

    public static void TimeOut()
    {
        endText = "You failed to clock out in time!";
    }

    public static void GhostCaught()
    {
        endText = "You were caught by the ghost!";
    }
    public static void clearKey()
    {
        endText = "";
    }
}
