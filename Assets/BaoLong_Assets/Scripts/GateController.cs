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

    public GameObject nextGate;
    public GameObject nextTreeSpawner;
    public GameObject nextOreSpawner;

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

            if (nextTreeSpawner != null)
                nextTreeSpawner.SetActive(true);

            if (nextOreSpawner != null)
                nextOreSpawner.SetActive(true);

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
            OpenGate();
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

        if (nextTreeSpawner != null)
            nextTreeSpawner.SetActive(true);

        if (nextOreSpawner != null)
            nextOreSpawner.SetActive(true);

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