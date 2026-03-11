using UnityEngine;

/// <summary>
/// Gắn vào prefab House. Khi player ở gần và ấn E, mở HouseCraftPanel.
/// </summary>
public class HouseInteract : MonoBehaviour
{
    private bool playerNear = false;

    private void Update()
    {
        if (playerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (HouseCraftPanel.Instance == null) return;

            if (HouseCraftPanel.Instance.IsPanelActive())
                HouseCraftPanel.Instance.HidePanel();
            else
                HouseCraftPanel.Instance.ShowPanel();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            // Tự đóng panel khi đi ra xa
            if (HouseCraftPanel.Instance != null)
                HouseCraftPanel.Instance.HidePanel();
        }
    }
}
