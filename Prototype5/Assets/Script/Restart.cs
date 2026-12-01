using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    // Update is called once per frame
    public void ReLoad()
    {
        SceneManager.LoadScene("Day1");
    }
}
