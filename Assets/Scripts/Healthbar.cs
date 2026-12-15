using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    private TokenManager _tokenManager;
    public int lives = 3;
    public Image[] livesUI;
    private CountdownTimer _countdownTimer;
    private Upgrades _upgrades;
    private int IncreaseIframe;
    private SpriteRenderer modelSprite;
    
    
    private bool isinvincible = false;
    public float invincibilityduration;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
   
    void Start()
    {
        _tokenManager = GameObject.Find("TokenManager").GetComponent<TokenManager>();
        _countdownTimer = GameObject.Find("CountdownTimer").GetComponent<CountdownTimer>();
        _upgrades = GameObject.Find("Upgrades").GetComponent<Upgrades>();
        IncreaseIframe = (int)(Upgrades.Iframeup / 0.5);
        modelSprite = GetComponent<SpriteRenderer>();
    }

    
        // Update is called once per frame
        void Update()
        {
            if (isinvincible)
            {
                invincibilityduration -= Time.deltaTime;
                if (invincibilityduration <= 0)
                {
                    isinvincible = false;
                }
            }

            
                
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                if (isinvincible == false)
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

                    isinvincible = true;
                    invincibilityduration = (1.5f + IncreaseIframe);
                    if (lives <= 0)
                    {
                        GameOver();
                    }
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
