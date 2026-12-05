using UnityEngine;
using UnityEngine.SceneManagement;

public class ClockOut : MonoBehaviour
{
    // Tracks whether the player is inside the clock-out area's trigger.
    private bool playerOver;

    // Prevents the game from checking or completing the tasks multiple times.
    private bool completedTasks;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player enters the clock-out area.
        if (other.CompareTag("Player"))
        {
            playerOver = true;
            Debug.Log("Player entered clock-out area!");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player leaves the clock-out area.
        if (other.CompareTag("Player"))
        {
            playerOver = false;
            Debug.Log("Player left clock-out area!");
        }
    }

    void Update()
    {
        // Check for remaining tasks while the player is in the clock-out area.
        if (playerOver && !completedTasks)
        {
            // Count the remaining trash objects and arrows in the scene.
            int trashCount = GameObject.FindGameObjectsWithTag("Trash").Length;
            int arrowCount = GameObject.FindGameObjectsWithTag("Arrow").Length;

            // Display the number of remaining tasks in the Console.
            Debug.Log("Trash remaining: " + trashCount);
            Debug.Log("Arrows remaining: " + arrowCount);

            // Check whether all trash and shelves have been cleared.
            if (trashCount == 0 && arrowCount == 0)
            {
                // Mark the tasks as completed to prevent repeated execution.
                completedTasks = true;
                Debug.Log("All tasks completed! Loading Win scene.");

                // Get the name of the current scene.
                string currentScene = SceneManager.GetActiveScene().name;

                // Extract the current day number from the scene name.
                int currentDay = int.Parse(currentScene.Replace("Day", ""));

                // Set the next day's scene name for the Continue button.
                NextShift.nextScene = "Day" + (currentDay + 1);

                // Load the Win scene after completing the tasks.
                SceneManager.LoadScene("Win");

                // Load the End scene instead if the player has completed Day 6.
                if (currentDay == 6)
                {
                    SceneManager.LoadScene("End");
                }
            }
        }
    }
}