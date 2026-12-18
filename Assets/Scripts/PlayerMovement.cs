
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 4f;

    private Rigidbody2D body;
    private Animator animator;

    private Vector2 move;
    private Vector2 facingDirection = Vector2.down;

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
                facingDirection = move.x > 0
                    ? Vector2.right
                    : Vector2.left;
            }
            else
            {
                facingDirection = move.y > 0
                    ? Vector2.up
                    : Vector2.down;
            }
        }


        animator.SetFloat("MoveX", facingDirection.x);
        animator.SetFloat("MoveY", facingDirection.y);
        animator.SetBool("IsMoving", isMoving);
    }

    void FixedUpdate()
    {
        body.linearVelocity = move * speed;
    }
}
