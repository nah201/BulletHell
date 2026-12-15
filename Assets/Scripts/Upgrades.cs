using TMPro;
using UnityEngine;


public class Upgrades : MonoBehaviour
{
    private UpgradeRng _rng;
    private TokenManager _tokenManager;
    private CountdownTimer _countdownTimer;
    public string UpgradeName;
    public int UpgradeCost;

    public static int TimerDown;
    public static int Speedup;
    public static int CountdownTimerDown;
    public static int Iframeup;
    private TMP_Text _costText;

    private void Start()
    {
        _costText = GetComponentInChildren<TMP_Text>();
        _costText.text = UpgradeName;
        _tokenManager = GameObject.Find("TokenManager").GetComponent<TokenManager>();
    }

    public void Upgrade()
    {
        // if user has the money
        // apply upgrade
        if (TokenManager.Tokens >= UpgradeCost)
        {
            _tokenManager.Subtracttoken(UpgradeCost);
            if (UpgradeName == "TimerDown")
            {
                TimerDown += 1;
            }
            else if (UpgradeName == "Speedup")
            {
                Speedup += 1;
            }
            else if (UpgradeName == "CountdownTimerDown")
                {
                CountdownTimerDown += 1;
                }
            else if (UpgradeName == "Iframeup") 
            {
                Iframeup += 1;
            }
        }
    }
}