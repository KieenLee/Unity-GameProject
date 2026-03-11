using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Header("Item Data")]
    public string itemName;
    public int amount = 1;

    [Header("Magnet Settings")]
    public float pickupDistance = 2f;
    public float moveSpeed = 5f;

    private Transform player;
    private bool isBeingCollected = false;

    private void Start()
    {
        // Find player by tag or component
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (player == null) return;

        // Task 3: Khu vực thu thập tự động (Magnet)
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < pickupDistance)
        {
            isBeingCollected = true;
        }

        if (isBeingCollected)
        {
            // Di chuyển vật phẩm về phía Player (hiệu ứng hút)
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

            // Thu thập khi chạm vào người chơi (Collision/Trigger or Distance)
            if (Vector2.Distance(transform.position, player.position) < 0.1f)
            {
                Collect();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddResource(itemName, amount);
        }
        
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerPickup();
        Debug.Log($"Collected {amount} {itemName}");
        Destroy(gameObject);
    }
}
