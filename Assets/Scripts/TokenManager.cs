using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using TMPro;

public class TokenManager : MonoBehaviour
{
    public int tokens;
    public TMP_Text tokentext;

    public void Addtoken(int amount)
    {
        tokens += amount;
        tokentext.text = "Tokens: " + tokens.ToString();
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
