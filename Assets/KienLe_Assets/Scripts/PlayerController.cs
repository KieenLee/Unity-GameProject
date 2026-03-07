using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sr;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintSpeed = 10f;
    Vector2 moveInput;
    
    PlayerStats stats;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        stats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        sr.flipX = mouseWorldPos.x < transform.position.x;
    }

    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        if (stats == null) return;

        float currentSpeed = moveSpeed;
        bool isMoving = moveInput.magnitude > 0;

        // Sprint Logic
        if (Input.GetKey(KeyCode.LeftShift) && isMoving && !stats.isExhausted)
        {
            currentSpeed = sprintSpeed;
            stats.SpendStamina(stats.sprintStaminaDrain * Time.deltaTime);
        }
        // Walk Logic
        else if (isMoving)
        {
            stats.SpendStamina(stats.walkStaminaDrain * Time.deltaTime);
        }
        // Idle Logic
        else
        {
            stats.SpendStamina(stats.idleStaminaDrain * Time.deltaTime);
        }

        rb.velocity = moveInput * currentSpeed;
    }
}
