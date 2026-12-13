using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private TeleportingEnemy tentacleEnemy;
    [SerializeField] private GhostEnemy ghostEnemy;
    [SerializeField] private float maxX;
    [SerializeField] private float maxY;
    [SerializeField] private float timeToSpawn = 10f;
    [SerializeField] private float timeToGhostSpawn = 6f;
    [SerializeField] private LayerMask walls;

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
            yield return new WaitForSeconds(timeToSpawn / (LightManager.lightValue * 2 + 1f));
        }
    }
    IEnumerator GhostSpawner()
    {
        while (true)
        {
            GhostSpawn();
            yield return new WaitForSeconds(timeToGhostSpawn / (Mathf.Pow(LightManager.lightValue * 2 + 1, 1.7f)));
        }
    }
    private void Spawn()
    {
        for(int i = 0; i <= 1000; i++)
        {
            Vector2 position = new Vector2(Random.Range(-maxX, maxX), Random.Range(-maxY, maxY));
            if (Physics2D.OverlapCircle(position, 0.9f, walls) == true || Physics2D.OverlapPoint(position, walls))
            {
                continue;
            }
            TeleportingEnemy enemy = Instantiate(tentacleEnemy, (Vector3)position, Quaternion.identity);
            enemy.maxX = maxX;
            enemy.maxY = maxY;
            break;
        }
    }
    private void GhostSpawn()
    {
        int direction = Random.Range(0, 4);
        Vector2 position = Vector2.zero;
        switch (direction)
        {
            case 0:
                position = new Vector2(-maxX - 10f, Random.Range(-maxY, maxY)); break;
            case 1:
                position = new Vector2(maxX + 10f, Random.Range(-maxY, maxY)); break;
            case 2:
                position = new Vector2(Random.Range(-maxX, maxX), -maxY - 10f); break;
            case 3:
                position = new Vector2(Random.Range(-maxX, maxX), maxY + 10f); break;
        }
        GhostEnemy newGhostEnemy = Instantiate(ghostEnemy, (Vector3)position, Quaternion.identity);
        newGhostEnemy.direction = direction;
    }
}
