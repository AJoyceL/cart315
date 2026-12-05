using UnityEngine;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    // Reload the Start scene when the Replay button is pressed.
    public void Replay()
    {
        SceneManager.LoadScene("Start");
    }
}