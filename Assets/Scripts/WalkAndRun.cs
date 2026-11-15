using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class WalkAndRun : MonoBehaviour
{
    public Rigidbody2D rb;
    public BoxCollider2D boxCollider;
    public float MaxSpeed = 5f;
    public float RunMaxSpeed = 8f;
    public float MinSpeedThreshold = 0.1f;
    public float Acceleration = 5f;
    public float AccelerationModifier = 1.0f;
    public float FrictionForce = 3f;
    public Vector2 Velocity;

    public BoxCollider2D MainCollider;

    public bool bWantToGoLeft;
    public bool bWantToGoRight;
    public bool bWantToCrouch;
    public bool bWantToRun;

    private void Update()
    {
        ManageInput();
        ManageMovement();
    }

    void ManageInput()
    {
        bWantToGoLeft = Input.GetKey(KeyCode.LeftArrow);
        bWantToGoRight = Input.GetKey(KeyCode.RightArrow);
        bWantToCrouch = Input.GetKey(KeyCode.DownArrow);
        bWantToRun = Input.GetKey(KeyCode.LeftShift);
    }

    // Movement
    void ManageMovement()
    {
        if (bWantToGoLeft)
        {
            Velocity += Vector2.left * (Acceleration * AccelerationModifier * Time.deltaTime);
        }
        if (bWantToGoRight)
        {
            Velocity += Vector2.right * (Acceleration * AccelerationModifier * Time.deltaTime);
        }

        // Walk & Run speed
        Vector2 VelocityDir = Velocity.normalized;
        Vector2 Friction = (FrictionForce * Time.deltaTime) * -VelocityDir;

        if (Friction.sqrMagnitude >= Velocity.sqrMagnitude)
        {
            Velocity = Vector2.zero;
        }
        else
        {
            Velocity += Friction;
        }
        if (Velocity.sqrMagnitude > (MaxSpeed * MaxSpeed))
        {
            Velocity = Velocity.normalized * MaxSpeed;
        }
        transform.Translate(Velocity * Time.deltaTime);

        // Crouching
        if (bWantToCrouch)
        {
            AccelerationModifier = 0f;
        }
        if (!bWantToCrouch)
        {
            AccelerationModifier = 1f;
        }

        // Running 
        if (bWantToRun)
        {
            AccelerationModifier = 2;
        }
        if (!bWantToRun)
        {
            AccelerationModifier = 1;
        }
    }
   

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.otherCollider != MainCollider)
        {
            return;
        }
        Velocity = Vector2.zero;
        Vector2 rbVelocity = rb.linearVelocity;
        rbVelocity.x = 0.0f;
        rb.linearVelocity = rbVelocity;
    }
}