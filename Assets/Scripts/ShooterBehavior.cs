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
        _countdownTimer = GameObject.Find("CountdownTimer").GetComponent<CountdownTimer>();
        levelscale = CountdownTimer.Level;
        bulletinterval = (int)(bulletinterval - (levelscale / 10 ));
        if (bulletinterval < 1)
        {
            bulletinterval = 1;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= bulletinterval)
        {
            timer = 0;
            _levelscale = levelscale % 5;
            if (_levelscale == 0)
            {
                Shoot();
                Invoke("Shoot", 1);
                Shoot();
            }
            else
            {
                Shoot();
            }
           
        }
    }

    void Shoot()
    {
        Instantiate(bullet, bulletPosition.position, Quaternion.identity);
        
    }
}