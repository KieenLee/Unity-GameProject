using UnityEngine;

public class BuildMenuController : MonoBehaviour
{
    public GameObject buildMenu;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            buildMenu.SetActive(!buildMenu.activeSelf);
        }
    }
}