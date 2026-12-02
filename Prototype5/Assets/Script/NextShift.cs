using UnityEngine;
using UnityEngine.SceneManagement;

public class NextShift : MonoBehaviour
{
    public static string nextScene;

    public void LoadNextShift()
    {
        SceneManager.LoadScene(nextScene);
    }
}