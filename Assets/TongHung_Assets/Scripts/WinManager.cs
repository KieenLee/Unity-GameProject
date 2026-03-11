using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinManager : MonoBehaviour
{
    public void OnEnable()
    {
        // Dừng toàn bộ audio gameplay trước khi hiện bảng Win
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.StopBuildingLoop();
            AudioManager.Instance.StopPlayerMovementSound();
            AudioManager.Instance.PlayWinSound();
        }
        Time.timeScale = 0;
    }
    
    public void OnDisable()
    {
        Time.timeScale = 1;
    }
    
    public void Restart()
    {
        Debug.Log("Restart button clicked - Clearing all save data");
        
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        
        DeleteSaveFile();
        
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
    
    private void DeleteSaveFile()
    {
#if UNITY_EDITOR
        string savePath = System.IO.Path.Combine(Application.dataPath, "TongHung_Assets", "gamesave.json");
#else
        string savePath = System.IO.Path.Combine(Application.persistentDataPath, "gamesave.json");
#endif
        if (System.IO.File.Exists(savePath))
        {
            System.IO.File.Delete(savePath);
            Debug.Log("Save file deleted: " + savePath);
        }
    }
    
    public void Home()
    {
        Debug.Log("Home button clicked");
        SaveAllData();
        StopAllAudio();
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void HomeWin() 
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        StopAllAudio();
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    private void StopAllAudio()
    {
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.StopBuildingLoop();
        AudioManager.Instance.StopPlayerMovementSound();
    }

    void SaveAllData()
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

        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.SaveGame();
        }
    }
}
