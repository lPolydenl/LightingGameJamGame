using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject tentacleEnemy;
    [SerializeField] private GhostEnemy ghostEnemy;
    [SerializeField] private float maxX;
    [SerializeField] private float maxY;
    [SerializeField] private float timeToSpawn = 10f;
    [SerializeField] private float timeToGhostSpawn = 6f;


    private void Start()
    {
        StartCoroutine(Spawner());
        StartCoroutine(GhostSpawner());
    }

    IEnumerator Spawner()
    {
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(timeToSpawn / (LightManager.lightValue * 2 + 1));
        }
    }
    IEnumerator GhostSpawner()
    {
        while (true)
        {
            GhostSpawn();
            yield return new WaitForSeconds(timeToGhostSpawn / (LightManager.lightValue * 2 + 1));
        }
    }
    private void Spawn()
    {
        Vector2 position = new Vector2(Random.Range(-maxX, maxX), Random.Range(-maxY, maxY));
        Instantiate(tentacleEnemy, (Vector3)position, Quaternion.identity);
    }
    private void GhostSpawn()
    {
        int direction = Random.Range(0, 4);
        Vector2 position = Vector2.zero;
        switch (direction)
        {
            case 0:
                position = new Vector2(-maxX, Random.Range(-maxY, maxY)); break;
            case 1:
                position = new Vector2(maxX, Random.Range(-maxY, maxY)); break;
            case 2:
                position = new Vector2(Random.Range(-maxX, maxX), -maxY); break;
            case 3:
                position = new Vector2(Random.Range(-maxX, maxX), maxY); break;
        }
        GhostEnemy newGhostEnemy = Instantiate(ghostEnemy, (Vector3)position, Quaternion.identity);
        newGhostEnemy.direction = direction;
    }
}
