using UnityEngine;

public class Healthbar : MonoBehaviour
{
    public float lives;
    public float maxlives;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxlives = lives;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
