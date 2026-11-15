using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class JumpAndFall : MonoBehaviour
{
    public float JumpForce = 20.00f;
    public float JumpGravityRatio = 1.0f;
    public float fallgravity = 2.0f;
    public bool isgrounded = true;
    public float JumpBoostRatio = 1.0f;
    public float JumpCanceledRatio = 3.0f;
    public bool IsFalling = false;
    public bool IsJumpCanceled = false;
    public bool IsUsingJumpCanceled = false;
    public float JumpRequestLifeTime = 0.2f;
    public bool IsJumping = false;
    public bool IsJumpRequested = false;
    public float JumpRequestTime = 0f;
    [SerializeField]
    private Rigidbody2D rb;
    public BoxCollider2D GroundCollider;
    public BoxCollider2D GroundSensor;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (rb == null)
        {
            Destroy(this);
            return;
        }
        SetFalling();
    }

    void ManageGround()
    {
        if (!isgrounded || GroundSensor == null)
        {
            return;
        }
        Collider2D[] colliders = Physics2D.OverlapBoxAll(GroundSensor.bounds.center, GroundSensor.bounds.extents, 0.0f);
        bool isGroundFound = false;
        for (int i = 0; i < colliders.Length; ++i)
        {
            if (colliders[i].CompareTag("SolidTile"))
            {
                isGroundFound = true;
                break;
            }
        }
        if (!isGroundFound)
        {
            SetFalling();
        }
    }

    // Update is called once per frame
    void Update()
    {
        ManageInput();
        ManageGround();
        if (isgrounded)
        {
            ManageJumpRequest();
        }
        ManageJumping();

    }

    void ManageInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            IsJumpRequested = true;
            JumpRequestTime = Time.time;
        }
    }
    void ManageJumpRequest()
    {
        if (IsJumpRequested)
        {
            if (Time.time - JumpRequestTime < JumpRequestLifeTime)
            {
                Jump();
            }
            IsJumpRequested = false;

        }
    }
    void SetFalling()
    {
        isgrounded = false;
        IsJumping = false;
        IsFalling = true;
        rb.gravityScale = fallgravity;
        if (GroundCollider)
        {
            GroundCollider.enabled = true;
        }
    }
    void ManageJumping()
    {
        if (!IsJumping)
        {
            return;
        }
        if (rb.linearVelocityY <= 0)
        {
            SetFalling();
            return;
        }
        if (IsUsingJumpCanceled)
        {
            if (IsJumpCanceled && !Input.GetKey(KeyCode.Space))
            {
                IsJumpCanceled = true;
                rb.gravityScale = JumpCanceledRatio;
            }
        }
    }
    void Jump()
    {
        isgrounded = false;
        IsJumpCanceled = false;
        IsJumping = true;
        IsFalling = false;
        rb.gravityScale = JumpGravityRatio;
        rb.AddForce(Vector2.up * JumpForce * JumpBoostRatio, ForceMode2D.Impulse);
    }
    void SetOnGround(float groundYPos)
    {
        IsJumping = false;
        IsFalling = false;
        isgrounded = true;
        if (GroundCollider)
        {
            GroundCollider.enabled = false;
        }
        rb.gravityScale = 0.0f;
        Vector2 position = transform.position;
        position.y = groundYPos;
        transform.position = position;
    }
    void OnCollision(Collision2D collision)
    {
        if (collision.otherCollider == GroundCollider)
        {
            if (collision.gameObject.CompareTag("SolidTile"))
            {
                SetOnGround(collision.contacts[0].point.y);
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.otherCollider == GroundCollider)
        {
            OnCollision(collision);
        }

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        OnCollision(collision);
    }
}
