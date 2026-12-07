using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private float maxX;
    [SerializeField] private float maxY;



    private void Start()
    {
        StartCoroutine(Spawner());
    }

    IEnumerator Spawner()
    {
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(10f);
        }
    }
    private void Spawn()
    {
        Vector2 position = new Vector2(Random.Range(-maxX, maxX), Random.Range(-maxY, maxY));
        Instantiate(enemy, (Vector3)position, Quaternion.identity);
    }
}
