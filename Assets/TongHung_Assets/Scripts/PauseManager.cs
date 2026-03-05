using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PauseManager : MonoBehaviour
{
    public void Restart()
    {
        Debug.Log("Restart button clicked");
    }
    public void Resume()
    {
        Debug.Log("Resume button clicked");
        this.gameObject.SetActive(false);
    }
    public void Home()
    {
        MenuManager.Instance.OpenHomeUI();
        Debug.Log("Home button clicked");
    }
}
