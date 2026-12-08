using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CountdownTimer : MonoBehaviour
{
    public float timeRemaining = 60f;
    public TextMeshProUGUI timerText;
    
    private bool _timerFinished;

    public static int Level = 1 ;

    public void LevelReset()
    {
        Level = 1;
    }
    void Update()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
        }
        else
        {
            timeRemaining = 0;

            if (!_timerFinished)
            {
                _timerFinished = true;
                TimerFinished();
            }
        }
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (timeRemaining <= 10)
        {
            timerText.color = Color.red;
        }
    }

    void TimerFinished()
    {
        Level += 1;
        SceneManager.LoadScene("MainMenu Scene");
        Debug.Log("Time's Up!");
    }
}