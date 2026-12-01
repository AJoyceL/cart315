using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TMP_Text TimerText;

    private float timer = 540f; //timer shoudl say 9:00
    // private bool isTimer = false;

    void Update()
    {
        timer += Time.deltaTime;
        DisplayTime();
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

    // public void StopTimer()
    // {
    //     isTimer = false;
    // }

    // public void ResetTimer()
    // {
    //     timer = 0f;
    // }
}


