using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoseManager : MonoBehaviour
{
    public void OnEnable()
    {
        AudioManager.Instance.PlayLoseSound();
        Time.timeScale = 0;
    }
    
    public void OnDisable()
    {
        Time.timeScale = 1;
    }
    
    // Restart game - xóa toàn bộ save data
    public void Restart()
    {
        Debug.Log("Restart button clicked - Clearing all save data");
        
        // Xóa toàn bộ PlayerPrefs để restart game từ đầu
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        
        // Load lại scene hiện tại
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
    
    public void Home()
    {
        Debug.Log("Home button clicked");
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
}
