using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("Cấu hình di chuyển")]
    [SerializeField] private float walkDistance = 2f;
    [SerializeField] private float _speed = 2f;

    private Vector2 rightPoint;
    private Vector2 leftPoint;
    private Vector2 currentTarget;

    private Rigidbody2D rg;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [SerializeField] private bool isAttacking = false;
    void Start()
    {
        spriteRenderer = this.GetComponent<SpriteRenderer>();
        rg = this.GetComponent<Rigidbody2D>();
        animator = this.GetComponent<Animator>();

        leftPoint = new Vector2(this.transform.position.x - walkDistance, this.transform.position.y);
        rightPoint = new Vector2(this.transform.position.x + walkDistance, this.transform.position.y);

        currentTarget = rightPoint;
    }

    // Update is called once per frame
    void Update()
    {
        //     this.transform.position = Vector2.MoveTowards(this.transform.position, 
        //                 new Vector2(currentTarget.x, this.transform.position.y), _speed * Time.deltaTime);

        if(isAttacking) return;

        if (Mathf.Abs(transform.position.x - currentTarget.x) < 0.1f)
        {
            if (currentTarget == rightPoint)
            {
                currentTarget = leftPoint;
                if (spriteRenderer != null) spriteRenderer.flipX = true;
            }
            else
            {
                currentTarget = rightPoint;
                if (spriteRenderer != null) spriteRenderer.flipX = false;
            }
        }
    }

    void FixedUpdate()
    {
        if (isAttacking)
        {
            rg.linearVelocity = new Vector2(0f, rg.linearVelocity.y);
            return;
        }
        if (rg != null)
        {
            float direction = Mathf.Sign(currentTarget.x - this.transform.position.x);
            rg.linearVelocity = new Vector2(direction * _speed, rg.linearVelocity.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isAttacking = true;
            if(animator != null)
            {
                animator.SetBool("IsAttacking", isAttacking);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isAttacking = false;
            if(animator != null)
            {
                animator.SetBool("IsAttacking", isAttacking);
            }
        }
    }
    void OnDrawGizmosSelected()
    {
        Vector2 origin = Application.isPlaying ? (leftPoint + rightPoint) / 2f : (Vector2)transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector2(origin.x - walkDistance, origin.y), new Vector2(origin.x + walkDistance, origin.y));
    }
}
