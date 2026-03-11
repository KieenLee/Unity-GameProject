using UnityEngine;

public class GateController : MonoBehaviour
{
    public GameObject block;
    public GameObject ground;
    public GameObject bridge;
    public GameObject abyss;
    public GameObject abysszone;

    [Tooltip("Unique ID for each gate (e.g., 1, 2, 3...)")]
    public int gateID = 0;

    [Tooltip("Amount of Gold required to open this gate")]
    public int requiredGold = 50;

    public GameObject nextGate;
    public GameObject nextSpawner;
    public GameObject gateWin;
    public GameObject previousGate;
    

    private bool playerNear = false;
    private bool opened = false;

    private string SaveKey => "Gate_" + gateID + "_Opened";
    private const string GAME_SAVED_KEY = "GameSaved";

    void Start()
    {
        // nếu cổng đã mở trước đó
        if (PlayerPrefs.GetInt(SaveKey, 0) == 1)
        {
            block.SetActive(false);
            ground.SetActive(true);

            if (bridge != null)
                bridge.SetActive(true);

            if (nextGate != null)
                nextGate.SetActive(true);

            if (nextSpawner != null)
                nextSpawner.SetActive(true);

            if (gateWin != null)
                gateWin.SetActive(true);

            if (previousGate != null)
                previousGate.SetActive(false);

            opened = true;

            if (EnemyManager.instance != null)
                EnemyManager.instance.UpdateMaxIsland();

            Debug.Log("Gate " + gateID + " was opened previously");
        }
    }

    void Update()
    {
        if (playerNear && Input.GetKeyDown(KeyCode.E) && !opened)
        {
            if (GateUnlockPanel.Instance != null && !GateUnlockPanel.Instance.IsPanelActive())
            {
                GateUnlockPanel.Instance.ShowPanel(this);
            }
            else if (GateUnlockPanel.Instance == null)
            {
                // Fallback in case UI is not set up
                AttemptUnlock();
            }
        }
    }

    public void AttemptUnlock()
    {
        if (InventoryManager.Instance != null)
        {
            int currentGold = InventoryManager.Instance.GetResourceAmount("Gold");
            if (currentGold >= requiredGold)
            {
                Debug.Log($"[GateController] Unlocking Gate {gateID}. gateWin is {(gateWin != null ? "ASSIGNED" : "NULL")}");
                InventoryManager.Instance.RemoveResource("Gold", requiredGold);
                OpenGate();
                
                if (GateUnlockPanel.Instance != null)
                {
                    GateUnlockPanel.Instance.HidePanel();
                }
            }
            else
            {
                Debug.Log("Not enough gold to unlock gate " + gateID + ". Required: " + requiredGold + ", Current: " + currentGold);
            }
        }
        else
        {
            // Fallback for testing without inventory
            OpenGate();
            if (GateUnlockPanel.Instance != null)
            {
                GateUnlockPanel.Instance.HidePanel();
            }
        }
    }

    void OpenGate()
    {
        block.SetActive(false);
        ground.SetActive(true);

        if (bridge != null)
            bridge.SetActive(true);

        if (nextGate != null)
            nextGate.SetActive(true);

        if (abyss != null)
            abyss.SetActive(false);

        if (abysszone != null)
            abysszone.SetActive(true);

        if (nextSpawner != null)
            nextSpawner.SetActive(true);

        if (gateWin != null)
        {
            Debug.Log($"[GateController] Setting gateWin ACTIVE for Gate {gateID}");
            gateWin.SetActive(true);
        }

        // Tắt cổng trước đó nếu có
        if (previousGate != null)
        {
            Debug.Log($"[GateController] Deactivating previous gate for Gate {gateID}");
            previousGate.SetActive(false);
        }

        opened = true;

        // lưu trạng thái
        PlayerPrefs.SetInt(SaveKey, 1);
        PlayerPrefs.SetInt(GAME_SAVED_KEY, 1);
        PlayerPrefs.Save();

        if (EnemyManager.instance != null)
            EnemyManager.instance.UpdateMaxIsland();

        Debug.Log("Gate " + gateID + " Opened and Saved");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNear = false;
    }
}