using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UpgradeRng : MonoBehaviour
{
    public int commonChance = 60;
    public int rareChance = 25;
    public int legendaryChance = 10;
    public int mythicalChance = 5;
    
    public String[] Values;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < Values.Length; i++)
        {
            int rand = UnityEngine.Random.Range(0, 100);
            if (rand <= commonChance)
            {
                Values[i] = "Common";
            }
            else if (rand <= rareChance)
            {
                Values[i] = "Rare";
            }
            else if (rand <= legendaryChance)
            {
                Values[i] = "Legendary";
            }
            else
            {
                Values[i] = "Mythical";
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
