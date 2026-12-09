using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Params")]
    [Tooltip("Character's movement speed (meters/seconds)")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Input System Reference")]
    [Tooltip("Player/Move action inside ")]
    [SerializeField] private InputActionReference moveAction;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (moveAction != null) {
            moveAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (moveAction != null) { 
            moveAction.action.Disable();
        }
    }
    private void Update()
    {
        if (moveAction != null)
        {
            moveInput = moveAction.action.ReadValue<Vector2>();
        }

        if (moveInput.x < -.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput.x > .01f)
        {
            spriteRenderer.flipX = false;
        }
    }
    private void FixedUpdate()
    {
        Vector2 targetVelocity = moveInput.normalized * moveSpeed;
        rb.linearVelocity = targetVelocity;
    }
}
