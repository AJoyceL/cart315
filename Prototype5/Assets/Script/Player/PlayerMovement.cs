using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Controls how fast the player moves.
    public float speed = 5f;

    // Stores the direction the player is moving in.
    public Vector2 direction;

    // Reference to the player's Rigidbody2D.
    private Rigidbody2D _rigidBody;

    // Start is called once before the first frame update.
    private void Start()
    {
        // Get the Rigidbody2D component attached to the player.
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame.
    private void Update()
    {
        // Reset the movement direction before checking player input.
        direction = Vector2.zero;

        // Movement on the Y Axis.
        if (Keyboard.current.wKey.isPressed)
        {
            direction.y = 1;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            direction.y = -1;
        }

        // Movement on the X Axis.
        if (Keyboard.current.dKey.isPressed)
        {
            direction.x = 1;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            direction.x = -1;
        }

        // Normalize the direction to prevent faster diagonal movement.
        direction = direction.normalized;
    }

    // FixedUpdate is called at consistent time intervals for physics calculations.
    private void FixedUpdate()
    {
        // Apply movement to the Rigidbody2D using the direction and speed.
        _rigidBody.linearVelocity = direction * speed;
    }
}