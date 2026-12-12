using UnityEngine;

public class SFXScript : MonoBehaviour
{
    [SerializeField] private float timeToDestroy = 1f;

    private void Update()
    {
        timeToDestroy -= Time.deltaTime;
        if(timeToDestroy < 0)
        {
            Destroy(gameObject);
        }
    }
}
