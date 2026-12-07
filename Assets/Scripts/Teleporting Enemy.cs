using System.Collections;
using UnityEngine;

public class TeleportingEnemy : MonoBehaviour
{
    private Transform player;
    [SerializeField] private int cycles;
    [SerializeField] private float range;
    [SerializeField] private GameObject bulletPrefab;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(FullCycle());
    }

    IEnumerator FullCycle()
    {
        for (int i = 0; i < cycles; i++)
        {
            yield return new WaitForSeconds(3f);
            Teleport();
            yield return new WaitForSeconds(2f);
            Shoot();
        }
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
    private void Teleport()
    {
        Vector2 rawPosition = Random.insideUnitCircle.normalized * range;
        transform.position = player.position + (Vector3)rawPosition;
    }
    private void Shoot()
    {
        float angle = Vector2.SignedAngle(Vector2.right, transform.position - player.position);
        GameObject newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        newBullet.transform.Rotate(0f, 0f, angle + 90f);
    }
}
