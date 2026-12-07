using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 4f;
    Rigidbody2D body;
    Vector2 move;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        body.linearVelocity = move * speed;
    }
}