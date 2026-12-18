using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class EnemyBulletScript : MonoBehaviour
{
    private GameObject _player;
    private Rigidbody2D _rb;

    private float timer;

    public float force;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _player = GameObject.FindGameObjectWithTag("Player");
        
        Vector3  direction = _player.transform.position - transform.position;
        _rb.linearVelocity = new Vector2(direction.x, direction.y).normalized * force;
        
        float rot = Mathf.Atan2(-direction.y, -direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, rot + 90);
    }
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 10)
        {
            GameObject.Destroy(gameObject);
        }
    }
}
