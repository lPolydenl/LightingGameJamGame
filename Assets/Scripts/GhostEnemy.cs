using UnityEngine;

public class GhostEnemy : MonoBehaviour
{
    [SerializeField] private float forwardSpeed;
    [SerializeField] private float frequency;
    [SerializeField] private float amplitude;
    [SerializeField] private float damage = 0.3f;
    private float lifeTime = 0f;
    [SerializeField] private float timeToDeath = 10f;
    public int direction;
    [SerializeField] private Rigidbody2D rb;

    private void Update()
    {
        float x = forwardSpeed * (LightManager.lightValue + 1);
        float y = Mathf.Cos(lifeTime * frequency * (LightManager.lightValue + 1)) * amplitude * (LightManager.lightValue + 1);
        lifeTime += Time.deltaTime;
        timeToDeath -= Time.deltaTime;

        switch (direction)
        {
            case 0:
                {
                    rb.linearVelocity = new Vector2(x, y); break;
                }
            case 1:
                {
                    rb.linearVelocity = new Vector2(-x, y); break;
                }
            case 2:
                {
                    rb.linearVelocity = new Vector2(y, x); break;
                }
            case 3:
                {
                    rb.linearVelocity = new Vector2(y, -x); break;
                }

        }


        if(timeToDeath <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            LightManager.lightValue -= damage * Time.fixedDeltaTime * LightManager.lightValue;
        }
    }
}
