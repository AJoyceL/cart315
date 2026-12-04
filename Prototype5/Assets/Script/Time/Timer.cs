using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public TMP_Text TimerText;

    private float timer = 420f; //timer should say 7:00
    // private bool isTimer = false;

    private Restart Restart;
    void Update()
    {
        timer += Time.deltaTime;
        DisplayTime();
        StopTimer();
    }

    void DisplayTime()
    {
        int min = Mathf.FloorToInt(timer / 60f);
        int sec = Mathf.FloorToInt(timer - min * 60);

        TimerText.text = string.Format("{0:00}:{1:00}", min, sec);
    }

    public void StopTimer()
    {
        if (timer > 660f) //11:00 = 660f
        {
            LoadEnd();
        }
    }

    public void LoadEnd()
    {
        Restart.TimeOut();
        string currentScene = SceneManager.GetActiveScene().name;
        
        Restart.PreviousScene = currentScene;
        SceneManager.LoadScene("Lose");
    }
}


