using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sr;
    [SerializeField] float moveSpeed = 2f;
    //[SerializeField] LayerMask groundLayer;
    Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        // ← Thêm phần flip theo chuột
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        sr.flipX = mouseWorldPos.x < transform.position.x;
    }

    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        //if (!IsOnGround()) return;
        rb.velocity = moveInput * moveSpeed;
    }

    //bool IsOnGround()
    //{
    //    return Physics2D.OverlapCircle(transform.position, 0.1f, groundLayer) != null;
    //}

    //void OnDrawGizmosSelected()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(transform.position, 0.1f);
    //}
}
