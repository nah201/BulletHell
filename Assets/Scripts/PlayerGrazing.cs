using System;
using UnityEngine;

public class PlayerGrazing : MonoBehaviour
{
    private TokenManager _pointManager;

    public GameObject target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _pointManager = GameObject.Find("TokenManager").GetComponent<TokenManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = target.transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
             _pointManager.Addtoken(50);
        }
    }
}
