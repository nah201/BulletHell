using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class Upgrades : MonoBehaviour
{
    private UpgradeRng _rng;
    private TokenManager _tokenManager;
    private CountdownTimer _countdownTimer;
    public string UpgradeName;
    public int UpgradeCost;
    
    public List<Button> buttons;

    void UpgradeSelection(string upgradeType)
    {
        if (upgradeType == "Common")
        {
                UpgradeName = "Speed Up";
                UpgradeCost = (10 * CountdownTimer.Level);
        }
        else if (upgradeType == "Rare")
        {
            UpgradeName = "GrazeUp";
            UpgradeCost = (25 * CountdownTimer.Level);
        }
        else if (upgradeType == "Legendary")
        {
            UpgradeName = "Hitbox Decrease";
            UpgradeCost = (50 * CountdownTimer.Level);

        }
        else
        {
            UpgradeName = "Timer Down";
            UpgradeCost = (200 * CountdownTimer.Level);
        }
    }
    
    void UpgradeAssigner()
    {
        for (int i = 0; i < _rng.Values.Length; i++)
        {
            UpgradeSelection(_rng.Values[i]);
            foreach(Button text in buttons)
            {
                
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    
    void Start()
    { 
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
