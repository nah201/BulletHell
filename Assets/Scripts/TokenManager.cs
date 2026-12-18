using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using TMPro;

public class TokenManager : MonoBehaviour
{
    public static int Tokens;
    
    public TMP_Text tokentext;

    public void Addtoken(int amount)
    {
        Tokens += amount;
        
        tokentext.text = "Points: " + Tokens.ToString();
    }

    public void Subtracttoken(int amount)
    {
        Tokens -= amount;
        tokentext.text = "Points: " + Tokens.ToString();
    }

    public void ResetToken()
    {
        Tokens = 0;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tokentext.text = "Points: " + Tokens.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
