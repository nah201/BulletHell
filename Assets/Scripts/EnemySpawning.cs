using UnityEngine;

public class EnemySpawning : MonoBehaviour
{
    private EnemyController Shoot;
    private CountdownTimer Count;

    public GameObject Enemy; 
    private int Espawn;

    public Transform squarepos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void CreateStuffOnRoad()
    {
        //update the x & z values depending on the specific boundaries of your scene
        Vector2 randomizePosition = new Vector2(Random.Range(5, 20), -1000);

        //update the y value depending on how much you want the thing to randomly rotate
        Quaternion randomizeRotation = Quaternion.Euler(0, Random.Range(0, 0), 0);

         Instantiate(Enemy, randomizePosition, randomizeRotation);
    }
    void Start()
    {
        Shoot = GameObject.Find("EnemySpawn").GetComponent<EnemyController>();
        Count = GameObject.Find("CountdownTimer").GetComponent<CountdownTimer>();
        if (CountdownTimer.Level % 5 == 0)
        {
            Espawn = CountdownTimer.Level / 5;
            for (int i = 0; i < Espawn; i++)
            {
                CreateStuffOnRoad();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
