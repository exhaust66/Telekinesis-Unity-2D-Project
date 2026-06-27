using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    public float moveSpeed = 3f;
    public float moveSpeedOnAir = 5f;
    public float levitateHieght = 2f;

    private bool onHoverState = false;
    //ground check
    public Transform groundCheck;
    public LayerMask groundLayer;
    private float groundCheckRadius = 0.2f;
    private bool isGrounded;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        
        float moveInput = Input.GetAxis("Horizontal");
        body.linearVelocity = new Vector2(moveInput, body.linearVelocity.y);

        
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (onHoverState)
            {
                exitHoverState();
            }
            else
            {
                enterHoverState();
            }
        }
        setAnimation(moveInput);
    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void setAnimation(float moveInput)
    {
        if(moveInput < 0) {
        spriteRenderer.flipX = true;
        }
        if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        if (isGrounded)
        {
            if (moveInput != 0)
            {
                animator.Play("walk");
            }
        }
        if (onHoverState)
        {
            if (moveInput != 0 )
            {
                animator.Play("hover_move");
            }
            if (Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.A))
            {
                animator.Play("move_end");
            }
        }
    }
    
    private void enterHoverState()
    {
        onHoverState = true;
        float targetY = 0.2f;
        if (body.position.y < targetY)
        {
            body.linearVelocity = new Vector2(0,levitateHieght);
        }
        animator.Play("enter_hover");
        body.gravityScale = 0f;
    }

    private void hoveIdleState()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
        animator.Play("hover_idle");
    }

    private void exitHoverState()
    {
        animator.Play("exit_hover");
        body.linearVelocity = new Vector2(body.linearVelocity.x, -2f);
        onHoverState = false;
    }

    private void playIdle()
    {
        body.gravityScale = 1;
        animator.Play("idle");
    }
}

