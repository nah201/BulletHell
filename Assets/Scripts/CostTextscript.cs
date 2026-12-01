using TMPro;
using UnityEngine;

public class CostTextscript : MonoBehaviour
{
    public TMP_Text[] costText;
    public TextMeshProUGUI CostText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (TMP_Text text in costText)
        {
            text.text = $"Common cost is {10 * CountdownTimer.Level}, Rare Cost is {25 * CountdownTimer.Level}, Legendary cost is {50 * CountdownTimer.Level} and Mythical cost is {200 * CountdownTimer.Level} score." ;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
