using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 4f;

    static readonly int MoveXHash = Animator.StringToHash("MoveX");
    static readonly int MoveYHash = Animator.StringToHash("MoveY");
    static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    private Rigidbody2D body;
    private Animator animator;

    private Vector2 move;
    private Vector2 facingDirection = Vector2.down;
    private Vector2 lastFacingDirection;
    private bool lastIsMoving;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    void Update()
    {
        bool isMoving = move.sqrMagnitude > 0.01f;

        if (isMoving)
        {
            // Choose the dominant direction.
            if (Mathf.Abs(move.x) > Mathf.Abs(move.y))
            {
                facingDirection = move.x > 0f
                    ? Vector2.right
                    : Vector2.left;
            }
            else
            {
                facingDirection = move.y > 0f
                    ? Vector2.up
                    : Vector2.down;
            }
        }

        if (animator == null)
            return;

        if (facingDirection != lastFacingDirection)
        {
            animator.SetFloat(MoveXHash, facingDirection.x);
            animator.SetFloat(MoveYHash, facingDirection.y);
            lastFacingDirection = facingDirection;
        }

        if (isMoving != lastIsMoving)
        {
            animator.SetBool(IsMovingHash, isMoving);
            lastIsMoving = isMoving;
        }
    }

    void FixedUpdate()
    {
        Vector2 input = Vector2.ClampMagnitude(move, 1f);
        body.linearVelocity = input * speed;
    }
}
