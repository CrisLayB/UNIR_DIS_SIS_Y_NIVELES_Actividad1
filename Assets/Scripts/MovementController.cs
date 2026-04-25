using UnityEngine;

public class MovementController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float jumpSpeed = 10f;
    [SerializeField] private int maxJumps = 2;

    private Rigidbody2D rb2D;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private int currentJumps = 0;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private Vector2 desiredMove = Vector2.zero;
    private bool mustJump = false;
    private bool mustPunch = false;

    private void Update()
    {
        rb2D.linearVelocityX = desiredMove.x * walkSpeed;

        animator.SetBool("IsWalking", desiredMove.x != 0f);

        if (mustPunch)
        {
            mustPunch = false;
            animator.SetTrigger("PerformAttack");
        }

        if (desiredMove.x < 0f)
        {
            spriteRenderer.flipX = true;
        }
        else if (desiredMove.x > 0f)
        {
            spriteRenderer.flipX = false;
        }

        if (mustJump && currentJumps < maxJumps)
        {
            mustJump = false;
            currentJumps++;
            rb2D.linearVelocityY = jumpSpeed;
        }
        else if (mustJump)
        {
            mustJump = false;
        }
    }

    public void SetdesiredMove(Vector2 desiredMove)
    {
        this.desiredMove = desiredMove;
    }

    public void MustJump()
    {
        mustJump = true;
    }

    public void MustPunch()
    {
        mustPunch = true;
    }

    public void IsDead()
    {
        animator.SetTrigger("IsDead");
        this.enabled = false;
    }

    public void ResetJumps()
    {
        currentJumps = 0;
    }
}
