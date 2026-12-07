using UnityEngine;

public class Firefly : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            LightManager.lightValue += 0.1f;
            Destroy(gameObject);
        }
    }
}
