using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerInput input;
    [SerializeField] private float speed;
    [SerializeField] private Rigidbody2D rb;

    public void MoveHorizontal(InputAction.CallbackContext context)
    {
        Vector2 direction = context.ReadValue<Vector2>();
        rb.linearVelocity = direction * speed;
    }
}
