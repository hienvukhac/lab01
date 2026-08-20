using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 8f;

    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private SpriteRenderer spriteRenderer;
    [SerializeField]private float moveInput;
    [SerializeField] private bool isGrounded;
    private Animator anim;
    private Rigidbody2D rg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rg = this.GetComponent<Rigidbody2D>();
        rg.gravityScale = 2;
        anim = this.GetComponent<Animator>();
        spriteRenderer = this.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        ReadInput();
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        UpdateAnimation();

        anim.SetBool("IsGrounded", isGrounded);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            Jump();
        }

    }

    void FixedUpdate()
    {
        Move();
    }

    private void Jump()
    {
        rg.linearVelocity = new Vector2(rg.linearVelocity.x, 0f);

        rg.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        anim.SetTrigger("Jump");

        anim.SetBool("IsGrounded", false);
    }

    private void ReadInput()
    {
        moveInput = 0f;

        if (Keyboard.current.aKey.isPressed || 
                Keyboard.current.leftArrowKey.isPressed ||
                Keyboard.current.aKey.wasPressedThisFrame)
        {
            moveInput = -1f;
        }
        else if (Keyboard.current.dKey.isPressed || 
                Keyboard.current.rightArrowKey.isPressed ||
                Keyboard.current.dKey.wasPressedThisFrame)
        {
            moveInput = 1f;
        }
    }

    private void Move()
    {
        rg.linearVelocity = new Vector2(moveInput * moveSpeed, rg.linearVelocity.y);
    }
    private void UpdateAnimation()
    {
        anim.SetFloat("Speed", isGrounded ? Mathf.Abs(moveInput) : 0f);

        if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    public void TakeHurt(bool isHurt)
    {
        if(anim != null)
        {
            anim.SetBool("IsHurt", isHurt);
        }
    }

    private void OnDrawGizmosSelected()
{
    if (groundCheck != null)
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundCheck.position, new Vector3(0.5f, 0.1f, 0f));
    }
}
}
