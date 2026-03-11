using UnityEngine;

public class GoldForgeInteract : MonoBehaviour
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
            if (GoldForgeCraftPanel.Instance == null) return;

            if (GoldForgeCraftPanel.Instance.IsPanelActive())
                GoldForgeCraftPanel.Instance.HidePanel();
            else
                GoldForgeCraftPanel.Instance.ShowPanel();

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
            if (GoldForgeCraftPanel.Instance != null)
                GoldForgeCraftPanel.Instance.HidePanel();
        }
    }
}
