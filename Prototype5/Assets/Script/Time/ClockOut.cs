using UnityEngine;
using UnityEngine.SceneManagement;

public class ClockOut : MonoBehaviour
{
    private bool playerOver;
    private bool completedTasks;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = true;
            Debug.Log("Player entered clock-out area!");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOver = false;
            Debug.Log("Player left clock-out area!");
        }
    }

    void Update()
    {
        if (playerOver && !completedTasks)
        {
            int trashCount = GameObject.FindGameObjectsWithTag("Trash").Length;
            int arrowCount = GameObject.FindGameObjectsWithTag("Arrow").Length;

            Debug.Log("Trash remaining: " + trashCount);
            Debug.Log("Arrows remaining: " + arrowCount);

            if (trashCount == 0 && arrowCount == 0)
            {
                completedTasks = true;
                Debug.Log("All tasks completed! Loading Win scene.");
                
                string currentScene = SceneManager.GetActiveScene().name;

                int currentDay = int.Parse(currentScene.Replace("Day", ""));

                NextShift.nextScene = "Day" + (currentDay + 1);

                SceneManager.LoadScene("Win");

                if (currentDay == 6)
                {
                    SceneManager.LoadScene("End");
                }
            }
        }
    }
}