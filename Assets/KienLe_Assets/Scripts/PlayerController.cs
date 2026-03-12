using UnityEngine;
using System;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sr;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintSpeed = 10f;
    Vector2 moveInput;
    Animator animator;
    PlayerStats stats;

    private const string PLAYER_POS_X_KEY = "PlayerPosX";
    private const string PLAYER_POS_Y_KEY = "PlayerPosY";
    private const string GAME_SAVED_KEY = "GameSaved";

    // --- Biến cho Auto Move (chuột phải) ---
    [HideInInspector] public bool isAutoMoving;
    private Vector2 targetPosition;
    public Action onReachedDestination;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        stats = GetComponent<PlayerStats>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        LoadPlayerPosition();
    }

    void Update()
    {
        // 1. Phím di chuyển Tự do (WASD)
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        
        // Hủy việc tự động chạy nếu người chơi tự bấm WASD
        if (moveInput.magnitude > 0)
        {
            isAutoMoving = false;
        }

        // 2. Click Chuột phải để tự động di chuyển
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (Input.GetMouseButtonDown(1))
        {
            targetPosition = mouseWorldPos;
            isAutoMoving = true;
        }

        // Xoay mặt nhân vật sang trái/phải dựa vào vị trí chuột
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
        Vector2 velocity = Vector2.zero;
        bool isMoving = false;

        // Xử lý di chuyển đến điểm Click chuột phải
        if (isAutoMoving)
        {
            Vector2 currentPos = transform.position;
            if (Vector2.Distance(currentPos, targetPosition) > 0.1f) // Vẫn chưa đến đích
            {
                Vector2 dir = (targetPosition - currentPos).normalized;
                velocity = dir * currentSpeed;
                isMoving = true;
                stats.SpendStamina(stats.walkStaminaDrain * Time.deltaTime);
            }
            else
            {
                // Đã đến vị trí click chuột
                isAutoMoving = false;
                velocity = Vector2.zero;
                onReachedDestination?.Invoke(); // Gọi sự kiện thông báo đã đến nơi
                stats.SpendStamina(stats.idleStaminaDrain * Time.deltaTime);
            }
        }
        else // Xử lý di chuyển bằng bàn phím (WASD)
        {
            isMoving = moveInput.magnitude > 0;
            if (Input.GetKey(KeyCode.LeftShift) && isMoving && !stats.isExhausted)
            {
                currentSpeed = sprintSpeed;
                stats.SpendStamina(stats.sprintStaminaDrain * Time.deltaTime);
            }
            else if (isMoving)
            {
                stats.SpendStamina(stats.walkStaminaDrain * Time.deltaTime);
            }
            else
            {
                currentSpeed = 0;
                stats.SpendStamina(stats.idleStaminaDrain * Time.deltaTime);
            }

            velocity = moveInput * currentSpeed;
        }

        // Thực thi Update vận tốc và Animation
        rb.velocity = velocity;
        if (animator != null) animator.SetFloat("moveSpeed", isMoving ? currentSpeed : 0);

        // Phát âm thanh
        if (isMoving && currentSpeed > 0 && AudioManager.Instance != null)
        {
            if (currentSpeed == sprintSpeed) AudioManager.Instance.PlayPlayerRun();
            else AudioManager.Instance.PlayPlayerWalk();
        }
        else if (!isMoving && AudioManager.Instance != null)
        {
            AudioManager.Instance.StopPlayerMovementSound();
        }
    }

    void LoadPlayerPosition()
    {
        if (PlayerPrefs.HasKey(PLAYER_POS_X_KEY) && PlayerPrefs.HasKey(PLAYER_POS_Y_KEY))
            transform.position = new Vector3(PlayerPrefs.GetFloat(PLAYER_POS_X_KEY), PlayerPrefs.GetFloat(PLAYER_POS_Y_KEY), transform.position.z);
    }
    public void SavePlayerPosition()
    {
        PlayerPrefs.SetFloat(PLAYER_POS_X_KEY, transform.position.x);
        PlayerPrefs.SetFloat(PLAYER_POS_Y_KEY, transform.position.y);
        PlayerPrefs.SetInt(GAME_SAVED_KEY, 1);
        PlayerPrefs.Save();
    }
    void OnApplicationQuit() => SavePlayerPosition();
    void OnApplicationPause(bool pauseStatus) { if (pauseStatus) SavePlayerPosition(); }
}
