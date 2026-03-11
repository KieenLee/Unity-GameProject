using UnityEngine;

public class FurnaceInteract : MonoBehaviour
{
    private bool playerNear;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (playerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (FurnaceCraftPanel.Instance == null) return;

            if (FurnaceCraftPanel.Instance.IsPanelActive())
                FurnaceCraftPanel.Instance.HidePanel();
            else
                FurnaceCraftPanel.Instance.ShowPanel();

            if (animator != null)
                animator.SetBool("IsWorking", true);
        }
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
            if (FurnaceCraftPanel.Instance != null)
                FurnaceCraftPanel.Instance.HidePanel();
        }
    }
}