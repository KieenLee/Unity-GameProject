using UnityEngine;

/// <summary>
/// Gắn script này vào Player, Enemy, hoặc các vật thể tĩnh (Cây, Đá, Nhà...).
/// Nó sẽ tự động chỉnh thứ tự vẽ (sortingOrder) dựa trên trục Y.
/// Ai đứng dưới (Y nhỏ hơn) sẽ được vẽ đè lên ai đứng trên (Y lớn hơn).
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class DepthSortByY : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [Header("Cài đặt Sorting")]
    [Tooltip("Tick nếu object này di chuyển liên tục (Player, Quái). Tắt nếu nó đứng im (Cây, Đá) để tối ưu.")]
    public bool isDynamic = true;

    [Tooltip("Dịch chuyển tâm sorting xuống dưới chân (nếu Pivot của ảnh đang để ở giữa).")]
    public float offset = 0f;

    [Tooltip("Layer cơ bản để bắt đầu cộng trừ (ví dụ 5000 để đè lên cỏ background).")]
    public int sortingBase = 5000;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateSortOrder();
    }

    void Update()
    {
        // Chạy mỗi frame chỉ với các vật thể di chuyển
        if (isDynamic)
        {
            UpdateSortOrder();
        }
    }

    private void UpdateSortOrder()
    {
        // Object vị trí Y càng nhỏ (càng xuống dưới) -> sortingOrder càng lớn (càng in ra trên cùng)
        spriteRenderer.sortingOrder = (int)(sortingBase - (transform.position.y - offset) * 100);
    }
}
