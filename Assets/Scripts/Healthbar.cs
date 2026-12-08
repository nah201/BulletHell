using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    private TokenManager _tokenManager;
    public int lives = 3;
    public Image[] livesUI;
    private CountdownTimer _countdownTimer;
   

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _tokenManager = GameObject.Find("TokenManager").GetComponent<TokenManager>();
        _countdownTimer = GameObject.Find("CountdownTimer").GetComponent<CountdownTimer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            lives -= 1;
            for (int i = 0; i < livesUI.Length; i++)
            {
                if (i < lives)
                {
                    livesUI[i].enabled = true;
                }
                else
                {
                    livesUI[i].enabled = false;
                }
            }
            if (lives <= 0)
            {
                GameOver();
            }
        }
    }

    void GameOver()
    {
        _countdownTimer.LevelReset();
        _tokenManager.ResetToken();
        SceneManager.LoadScene("MainMenu Scene");
    }
}
