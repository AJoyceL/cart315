using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public TMP_Text TimerText;

    private float timer = 540f; //timer shoudl say 9:00
    // private bool isTimer = false;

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

    // public void StartTimer()
    // {
    //     isTimer = true;
    // }

    public void StopTimer()
    {
        if (timer > 545f)
        {
            LoadEnd();
        }
    }

    // public void ResetTimer()
    // {
    //     timer = 0f;
    // }

    public void LoadEnd()
    {
        // Debug.Log("Button called");
        SceneManager.LoadScene("Lose");
    }
}


