using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    // Update is called once per frame
    public void LoadGame()
    {
        SceneManager.LoadScene("Day1");
    }
}
