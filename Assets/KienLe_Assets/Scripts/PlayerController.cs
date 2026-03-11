using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sr;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintSpeed = 10f;
    private float baseSpeed;
    private float baseSprint;
    Vector2 moveInput;
    Animator animator;

    PlayerStats stats;

    private const string PLAYER_POS_X_KEY = "PlayerPosX";
    private const string PLAYER_POS_Y_KEY = "PlayerPosY";
    private const string GAME_SAVED_KEY = "GameSaved";

    private Vector3 startPosition;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        stats = GetComponent<PlayerStats>();
        animator = GetComponent<Animator>();

        baseSpeed  = moveSpeed;
        baseSprint = sprintSpeed;
        startPosition = transform.position;
    }

    void Start()
    {
        LoadPlayerPosition();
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
            currentSpeed = 0;
            stats.SpendStamina(stats.idleStaminaDrain * Time.deltaTime);
        }

        rb.velocity = moveInput * currentSpeed;

        if (animator != null)
        {
            animator.SetFloat("moveSpeed", currentSpeed);
        }

        if (isMoving && currentSpeed > 0 && AudioManager.Instance != null)
        {
            if (currentSpeed == sprintSpeed)
                AudioManager.Instance.PlayPlayerRun();
            else
                AudioManager.Instance.PlayPlayerWalk();
        }
        else if (!isMoving && AudioManager.Instance != null)
        {
            AudioManager.Instance.StopPlayerMovementSound();
        }
    }

    void LoadPlayerPosition()
    {
        if (PlayerPrefs.HasKey(PLAYER_POS_X_KEY) && PlayerPrefs.HasKey(PLAYER_POS_Y_KEY))
        {
            float savedX = PlayerPrefs.GetFloat(PLAYER_POS_X_KEY);
            float savedY = PlayerPrefs.GetFloat(PLAYER_POS_Y_KEY);
            transform.position = new Vector3(savedX, savedY, transform.position.z);
            Debug.Log("Player position loaded: " + transform.position);
        }
        else
        {
            Debug.Log("No saved position found, using start position");
        }
    }

    public void SavePlayerPosition()
    {
        PlayerPrefs.SetFloat(PLAYER_POS_X_KEY, transform.position.x);
        PlayerPrefs.SetFloat(PLAYER_POS_Y_KEY, transform.position.y);
        PlayerPrefs.SetInt(GAME_SAVED_KEY, 1);
        PlayerPrefs.Save();
        Debug.Log("Player position saved: " + transform.position);
    }

    void OnApplicationQuit()
    {
        SavePlayerPosition();
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SavePlayerPosition();
        }
    }

    // Called by UpgradeManager to apply speed bonus
    public void ApplySpeedUpgrade(float bonus)
    {
        moveSpeed  = baseSpeed  + bonus;
        sprintSpeed = baseSprint + bonus;
    }
}