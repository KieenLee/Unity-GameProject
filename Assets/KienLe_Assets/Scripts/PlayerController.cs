using UnityEngine;
using UnityEngine.AI;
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
    NavMeshAgent agent;

    private const string PLAYER_POS_X_KEY = "PlayerPosX";
    private const string PLAYER_POS_Y_KEY = "PlayerPosY";
    private const string GAME_SAVED_KEY = "GameSaved";

    // --- Biến cho Auto Move (Quản lý bởi PlayerInteraction) ---
    [HideInInspector] public bool isAutoMoving;
    private Vector2 targetPosition;
    public Action onReachedDestination;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        stats = GetComponent<PlayerStats>();
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            // Thiết lập riêng cho môi trường 2D kết hợp Rigidbody2D
            agent.updateRotation = false;
            agent.updateUpAxis = false;
            agent.updatePosition = false; 
        }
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
            CancelAutoMove();
        }

        // Xoay mặt nhân vật sang trái/phải dựa vào hướng di chuyển
        if (isAutoMoving)
        {
            float directionX = transform.position.x;
            if (agent != null && agent.isOnNavMesh && agent.hasPath)
            {
                directionX = agent.steeringTarget.x;
            }
            else
            {
                directionX = targetPosition.x;
            }
            sr.flipX = directionX < transform.position.x;
        }
        else
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            sr.flipX = mouseWorldPos.x < transform.position.x;
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void MoveToDestination(Vector2 destination)
    {
        targetPosition = destination;
        isAutoMoving = true;
        
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(targetPosition);
        }
    }

    public void CancelAutoMove()
    {
        isAutoMoving = false;
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    void Move()
    {
        if (stats == null) return;

        // Đồng bộ vị trí liên tục giữa physics body và thuật toán AI dò đường
        if (agent != null && agent.isOnNavMesh)
        {
            agent.nextPosition = transform.position;
        }

        float currentSpeed = moveSpeed;
        Vector2 velocity = Vector2.zero;
        bool isMoving = false;

        // Xử lý di chuyển tự động (AutoMove)
        if (isAutoMoving)
        {
            Vector2 currentPos = transform.position;
            // Kiểm tra đến đích (tạm lấy theo distance thẳng để dễ trigger event)
            if (Vector2.Distance(currentPos, targetPosition) > 0.1f) 
            {
                if (agent != null && agent.isOnNavMesh && agent.hasPath)
                {
                    // Lấy hướng bám theo NavMesh tránh vật cản
                    velocity = agent.desiredVelocity.normalized * currentSpeed;
                }
                else
                {
                    // Fallback: đi đường thẳng nếu không có Agent
                    Vector2 dir = (targetPosition - currentPos).normalized;
                    velocity = dir * currentSpeed;
                }

                isMoving = true;
                stats.SpendStamina(stats.walkStaminaDrain * Time.deltaTime);
            }
            else
            {
                // Đã đến vị trí click đích tuyệt đối
                CancelAutoMove();
                velocity = Vector2.zero;
                onReachedDestination?.Invoke(); 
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
