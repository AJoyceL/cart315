using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    // Reference to the TextMeshPro UI element that displays the timer.
    public TMP_Text TimerText;

    // Starting time of the shift in seconds (9 minutes = 540 seconds).
    private float timer = 540f;

    // Reference to the Restart script.
    private Restart Restart;

    void Update()
    {
        // Increase the timer as time passes.
        timer += Time.deltaTime;

        // Update the timer displayed on the screen.
        DisplayTime();

        // Check whether the time limit has been reached.
        StopTimer();
    }

    void DisplayTime()
    {
        // Convert the total seconds into minutes and seconds.
        int min = Mathf.FloorToInt(timer / 60f);
        int sec = Mathf.FloorToInt(timer - min * 60);

        // Display the time in MM:SS format.
        TimerText.text = string.Format("{0:00}:{1:00}", min, sec);
    }

    public void StopTimer()
    {
        // Check whether the timer has passed 11 minutes (660 seconds).
        if (timer > 660f)
        {
            LoadEnd();
        }
    }

    public void LoadEnd()
    {
        // Set the losing message when the player runs out of time.
        Restart.TimeOut();

        // Get the name of the current scene.
        string currentScene = SceneManager.GetActiveScene().name;

        // Store the current scene so the player can restart the same shift.
        Restart.PreviousScene = currentScene;

        // Load the Lose scene.
        SceneManager.LoadScene("Lose");
    }
}