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
    [HideInInspector] public float maxX = 20f;
    [HideInInspector] public float maxY = 11f;
    [SerializeField] private LayerMask walls;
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
        for (int i = 0; i <= 1000; i++)
        {
            Vector2 rawPosition = Random.insideUnitCircle.normalized * range * (LightManager.lightValue / 4f + 1f);
            Vector2 position = player.position + (Vector3)rawPosition;
            if (position.x >= maxX ||
                position.x <= -maxX ||
                position.y >= maxY ||
                position.y <= -maxY)
            {
                Debug.Log("outside borders");
                continue;
            }
            if (Physics2D.OverlapCircle(position, 0.9f, walls) || Physics2D.OverlapPoint(position, walls))
            {
                Debug.Log("In walls");
                continue;
            }
            else if (Physics2D.OverlapCircle(position, 0.3f, walls) == false)
            {
                Debug.Log("Success!");
            }
            Debug.Log($"good! {i}");
            transform.position = position;
            animator.SetTrigger("attack");
            break;
        }
        




        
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
