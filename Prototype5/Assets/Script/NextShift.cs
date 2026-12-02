using UnityEngine;
using UnityEngine.SceneManagement;

public class NextShift : MonoBehaviour
{
    public void LoadNextShift()
    {
        SceneManager.LoadScene("Day2");
    }
}
