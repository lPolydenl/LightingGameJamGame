
using System.Collections;
using UnityEngine;

public class FireflySpawner : MonoBehaviour
{
    [SerializeField] private GameObject firefly;
    [SerializeField] private float maxX;
    [SerializeField] private float maxY;
    [SerializeField] private float timeBetweenSpawns;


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
        Vector2 position = new Vector2(Random.Range(-maxX, maxX), Random.Range(-maxY, maxY));
        Instantiate(firefly, (Vector3)position, Quaternion.identity);
    }
}
