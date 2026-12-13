
using System.Collections;
using UnityEngine;

public class FireflySpawner : MonoBehaviour
{
    [SerializeField] private GameObject firefly;
    [SerializeField] private GameObject finalFireFly;
    [SerializeField] private float maxX;
    [SerializeField] private float maxY;
    [SerializeField] private float timeBetweenSpawns;
    [SerializeField] private LayerMask walls;

    private void Start()
    {
        StartCoroutine(Spawner());
    }

    IEnumerator Spawner()
    {
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
    private void Spawn()
    {
        for (int i = 0; i <= 1000; i++)
        {
            Vector2 position = new Vector2(Random.Range(-maxX, maxX), Random.Range(-maxY, maxY));
            if (Physics2D.OverlapCircle(position, 0.9f, walls) || Physics2D.OverlapPoint(position, walls))
            {
                
                continue;

            }
            if(LightManager.lightValue >= 1)
            {
                Instantiate(finalFireFly, (Vector3)position, Quaternion.identity);
            }
            else
            {
                Instantiate(firefly, (Vector3)position, Quaternion.identity);
            }
            break;
        }
    }
}
