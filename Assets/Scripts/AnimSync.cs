using UnityEngine;

public class AnimSync : MonoBehaviour
{
    public Animator animator;
    public WalkAndRun walkandRun;
    public JumpAndFall jumpandfall;
    public SpriteRenderer spriteRenderer;

    public float AirMovementModifier = 1f;

    bool bWasJumpingBeforeFalling;

    void Update()
    {
        SyncWithAnimator();

        if (jumpandfall.IsFalling || jumpandfall.IsJumping)
        {
            walkandRun.AccelerationModifier = AirMovementModifier;
        }
    }

    void SyncWithAnimator()
    {
        if (!animator)
        {
            return;
        }

        if (jumpandfall != null)
        {
            if (jumpandfall.isgrounded)
            {
                bWasJumpingBeforeFalling = false;
            }
            if (jumpandfall.IsJumping)
            {
                bWasJumpingBeforeFalling = true;
            }
        }

        animator.SetBool("isJumping", jumpandfall.IsJumping);
        if (jumpandfall.IsFalling)
        {
            if (bWasJumpingBeforeFalling)
            {
                animator.SetBool("isJumping", true);
                animator.SetBool("isFalling", false);
            }
            else
            {
                animator.SetBool("isFalling", true);
                animator.SetBool("isJumping", false);
            }
        }
        else
        {
            animator.SetBool("isFalling", false);
        }

        if (walkandRun != null)
        {
            animator.SetBool("isWalking", walkandRun.Velocity.x != 0.0f);
            if (walkandRun.Velocity.x > 0.0f && spriteRenderer.flipX == true)
            {
                spriteRenderer.flipX = false;
            }
            if (walkandRun.Velocity.x < 0.0f && spriteRenderer.flipX == false)
            {
                spriteRenderer.flipX = true;
            }

            // U turn
            if ((walkandRun.Velocity.x > 0 && walkandRun.bWantToGoLeft) || (walkandRun.Velocity.x < 0 && walkandRun.bWantToGoRight))
            {
                animator.SetBool("isAccelBack", true);
                spriteRenderer.flipX = !spriteRenderer.flipX;
            }
            else
            {
                animator.SetBool("isAccelBack", false);
            }

            // Crouching and Running
            animator.SetBool("isCrouched", walkandRun.bWantToCrouch == true);
            animator.SetBool("isRunning", walkandRun.bWantToRun == true);
        }

    }
}

