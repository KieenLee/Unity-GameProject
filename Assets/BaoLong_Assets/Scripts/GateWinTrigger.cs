using UnityEngine;

public class GateWinTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra nếu là Player chạm vào cổng chiến thắng
        if (other.CompareTag("Player"))
        {
            if (InGameUiManager.Instance != null)
            {
                Debug.Log("[GateWinTrigger] Player entered GateWin - Showing Win UI");
                InGameUiManager.Instance.ShowWin();
            }
            else
            {
                Debug.LogError("[GateWinTrigger] InGameUiManager.Instance is null!");
            }
        }
    }
}
