using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CountdownTimer : MonoBehaviour
{
    public float timeRemaining = 60f;
    public TextMeshProUGUI timerText;
    public TMP_Text leveltext;  
    private Upgrades Upgrade;
    
    private bool _timerFinished;

    public static int Level = 1 ;

    void Start()
    {
        Upgrade = GameObject.Find("Upgrades").GetComponent<Upgrades>();
        timeRemaining = timeRemaining + ((Level * 5 ) - 5);
        timeRemaining = timeRemaining - (Upgrades.CountdownTimerDown * 2);
    }

    public void LevelReset()
    {
        Level = 1;
    }
    void Update()
    {
        leveltext.text =  "Level: " + Level.ToString();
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
        SceneManager.LoadScene("Shop Scene");
        Debug.Log("Time's Up!");
    }
}