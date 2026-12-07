using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float startLifeTime;
    private float lifeTime;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed;
    private void Start()
    {
        lifeTime = startLifeTime;
    }
    private void Update()
    {
        lifeTime -= Time.deltaTime;
        if(lifeTime < 0 )
        {
            Destroy(gameObject);
        }
        rb.linearVelocity = transform.up * speed;
    }
}
