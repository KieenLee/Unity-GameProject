using UnityEngine;

public class GateController : MonoBehaviour
{
    public GameObject block;
    public GameObject ground;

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