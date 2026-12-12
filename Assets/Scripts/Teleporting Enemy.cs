using System.Collections;
using UnityEngine;

public class TeleportingEnemy : MonoBehaviour
{
    private Transform player;
    [SerializeField] private int cycles;
    [SerializeField] private float range;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource shootSFX;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(FullCycle());
    }

    IEnumerator FullCycle()
    {
        for (int i = 0; i < cycles; i++)
        {
            yield return new WaitForSeconds(5f);
            Teleport();
        }
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }
    private void Teleport()
    {
        Vector2 rawPosition = Random.insideUnitCircle.normalized * range * (LightManager.lightValue + 1f);
        transform.position = player.position + (Vector3)rawPosition;
        animator.SetTrigger("attack");
    }
    public void Shoot()
    {
        float angle = Vector2.SignedAngle(Vector2.right, transform.position - player.position);
        GameObject newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        newBullet.transform.Rotate(0f, 0f, angle + 90f);
        AudioSource sfx = Instantiate(shootSFX, transform.position, Quaternion.identity);
        sfx.Play();
    }
}
