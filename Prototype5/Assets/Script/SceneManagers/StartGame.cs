using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    // Loads the Day1 scene when the Start button is pressed.
    public void LoadGame()
    {
        SceneManager.LoadScene("Day1");
    }
}