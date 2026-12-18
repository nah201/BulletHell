using System;
using UnityEngine;

public class PlayerGrazing : MonoBehaviour
{
    private TokenManager _pointManager;
    private SpriteRenderer spriteRenderer;
    public float timer;
    public float gtime = 999;

    public GameObject target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _pointManager = GameObject.Find("TokenManager").GetComponent<TokenManager>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        transform.position = target.transform.position;
        if ((timer >= (gtime + 0.25)))
        {
            var color = spriteRenderer.color;
            color.a = (0f);
            spriteRenderer.color = color;
        }
        
        

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            var color = spriteRenderer.color;
            color.a = (0.5f);
            spriteRenderer.color = color;
             _pointManager.Addtoken(50);
             gtime = timer;

        }
    }
}
