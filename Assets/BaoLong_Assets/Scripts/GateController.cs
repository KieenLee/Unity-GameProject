using UnityEngine;

public class GateController : MonoBehaviour
{
    public GameObject block;
    public GameObject ground;
    public GameObject bridge;

    public GameObject nextGate; // cổng tiếp theo
    public GameObject nextTreeSpawner;
    public GameObject nextOreSpawner;

    private bool playerNear = false;
    private bool opened = false;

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

        opened = true;

        // kích hoạt cổng tiếp theo
        if (nextGate != null)
        {
            nextGate.SetActive(true);
        }
        // bật cầu
        if (bridge != null)
        {
            bridge.SetActive(true);
        }
        //spawm cây ở đảo sau
        if (nextTreeSpawner != null)
        {
            nextTreeSpawner.SetActive(true);
        }
        //spawm khoáng sản ở đảo sau
        if (nextOreSpawner != null)
        {
            nextOreSpawner.SetActive(true);
        }
        Debug.Log("Gate Opened");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
}