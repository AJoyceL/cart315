using UnityEngine;
using UnityEngine.SceneManagement;

public class NextShift : MonoBehaviour
{
    // Stores the name of the next scene to load.
    public static string nextScene;

    // Loads the next shift when the Continue button is pressed.
    public void LoadNextShift()
    {
        SceneManager.LoadScene(nextScene);
    }
}