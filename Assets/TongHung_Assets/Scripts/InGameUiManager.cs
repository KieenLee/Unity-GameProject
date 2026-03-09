using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InGameUiManager : MonoBehaviour
{
    public static InGameUiManager Instance { get; private set; }
    [SerializeField] private GameObject pausePopup;
    [SerializeField] private GameObject winPopup;
    [SerializeField] private GameObject losePopup;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            ShowPause();
        }
    }

    public void ShowPause()
    {
        pausePopup.SetActive(true);
    }

    public void ShowWin()
    {
        winPopup.SetActive(true);
    }
    
    public void ShowLose()
    {
        losePopup.SetActive(true);
    }
    
    public void BackHome()
    {
        SavePlayerData();
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
    
    void SavePlayerData()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.SavePlayerPosition();
        }
        
        PlayerStats stats = FindObjectOfType<PlayerStats>();
        if (stats != null)
        {
            stats.SavePlayerStats();
        }
    }
    
    public void ClickSound()
    {
        AudioManager.Instance.PlayClickSound();
    }
}
