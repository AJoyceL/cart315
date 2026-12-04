using UnityEngine;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    public void Replay()
    {
        SceneManager.LoadScene("Start");
    }
}
