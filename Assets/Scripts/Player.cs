using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerInput input;
    [SerializeField] private float speed;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource[] stepSounds;
    [SerializeField] private float startTimeBetweenSteps;
    private float timeBetweenSteps;
    private bool isMoving = false;

    private void Start()
    {
        timeBetweenSteps = startTimeBetweenSteps;
    }
    private void Update()
    {
        timeBetweenSteps -= Time.deltaTime;
        if (timeBetweenSteps <= 0)
        {
            if (isMoving)
            {
                timeBetweenSteps = startTimeBetweenSteps / (LightManager.lightValue + 1f);
                AudioSource sound = Instantiate(stepSounds[Random.Range(0, stepSounds.Length)], transform.position, Quaternion.identity);
                sound.Play();
            }
        }
    }

    public void MoveHorizontal(InputAction.CallbackContext context)
    {
        Vector2 direction = context.ReadValue<Vector2>();
        rb.linearVelocity = direction * speed * (LightManager.lightValue + 1);
        if (direction != Vector2.zero)
        {
            animator.SetBool("isMoving", true);
            isMoving = true;
        }
        else
        {
            animator.SetBool("isMoving", false);
            isMoving = false;
        }
        if(direction.x > 0)
        {
            transform.localScale = Vector3.one;
        }
        else if (direction.x < 0)
        {
            transform.localScale = new Vector3 (-1f, 1f, 1f);
        }
    }
}
