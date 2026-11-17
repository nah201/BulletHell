using UnityEngine;
using UnityEngine.Serialization;

public class EnemyController : MonoBehaviour
{
    public GameObject bullet;
    [FormerlySerializedAs("BulletPosition")] public Transform bulletPosition;

    public float timer;
    void Start()
    {
        
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 2)
        {
            timer = 0;
            Shoot();
        }
    }

    void Shoot()
    {
        Instantiate(bullet, bulletPosition.position, Quaternion.identity);
        
    }
}