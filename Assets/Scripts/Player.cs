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
    [SerializeField] private LightManager lm;
    private float timeBetweenSteps;
    private bool isMoving = false;
    private Vector2 direction;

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
        direction = context.ReadValue<Vector2>();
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
    public void FixedUpdate()
    {
        rb.linearVelocity = direction * speed * (LightManager.lightValue + 1);
    }
    public void Die()
    {
        animator.SetTrigger("die");
        rb.linearVelocity = Vector2.zero;
        StartCoroutine(lm.Lose());
        this.enabled = false;
    }
}
