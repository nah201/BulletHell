using UnityEngine;

public class Instantiate : MonoBehaviour
{
    private CountdownTimer _countdownTimer;
    private TokenManager _tokenManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _tokenManager = GameObject.Find("TokenManager").GetComponent<TokenManager>();
        _countdownTimer = GameObject.Find("CountdownTimer").GetComponent<CountdownTimer>();
        CountdownTimer.Level = 1;
        TokenManager.Tokens = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
