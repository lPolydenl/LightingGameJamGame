using UnityEngine;

public class Firefly : MonoBehaviour
{
    [SerializeField] private bool isFinal;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            if (!isFinal || LightManager.lightValue <= 1.05f)
            {
                LightManager.lightValue += 0.1f;
                Destroy(gameObject);
            }
            else
            {
                LightManager manager = GameObject.FindWithTag("LightManager").GetComponent<LightManager>();
                manager.Win();
                Destroy(gameObject);
            }
        }
    }
}
