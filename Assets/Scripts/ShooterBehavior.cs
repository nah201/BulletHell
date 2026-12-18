using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class EnemyController : MonoBehaviour
{
    public GameObject bullet;
    public Transform bulletPosition;

    private int levelscale; 
    public float timer;
    private CountdownTimer _countdownTimer;
    private int bulletinterval = 2;
    private int _levelscale;

    void Start()
    {
        _countdownTimer = GameObject.Find("CountdownTimer").GetComponent<CountdownTimer>(); // Gets countdown timer script
        levelscale = CountdownTimer.Level; // Gets the current level
        bulletinterval = (int)(bulletinterval - (levelscale / 10 )); // Bullet intervals are decreased by the current level number divided by 10
        if (bulletinterval < 1)
        {
            bulletinterval = 1; // Lowest interval it can go to
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= bulletinterval)
        {
            timer = 0; // Enemy ready to shoot
            _levelscale = levelscale % 5; 
            if (_levelscale == 0) // Every 5 levels, a harder level will appear
            {
                Shoot();
                Invoke("Shoot", 1); 
                Shoot(); // Enemy shoots twice with a 1 second wait between each shot if its a buffed level
            }
            else
            {
                Shoot(); // Only shoots once otherwise.
            }
           
        }
    }

    void Shoot()
    {
        Instantiate(bullet, bulletPosition.position, Quaternion.identity);
        
    }
}