using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Restart : MonoBehaviour
{
    // Reference to the TextMeshPro text displaying the reason for losing.
    public TMP_Text restartText;

    // Stores the message that will be displayed on the Lose scene.
    private static string endText;

    // Stores the name of the scene the player was in before losing.
    public static string PreviousScene;

    void Start()
    {
        // Display the appropriate losing message.
        restartText.text = endText;
    }

    // Reloads the previous scene when the player presses the Restart button.
    public void ReLoad()
    {
        SceneManager.LoadScene(PreviousScene);
        Debug.Log("Reloading");
    }

    // Sets the losing message when the player fails to clock out in time.
    public static void TimeOut()
    {
        endText = "You failed to clock out in time!";
    }

    // Sets the losing message when the player is caught by the ghost.
    public static void GhostCaught()
    {
        endText = "You were caught by the ghost!";
    }

    // Clears the losing message.
    public static void clearKey()
    {
        endText = "";
    }
}