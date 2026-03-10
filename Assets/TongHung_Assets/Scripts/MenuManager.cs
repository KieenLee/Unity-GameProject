using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;
    [SerializeField] private GameObject homeUI;
    [SerializeField] private GameObject newGameBtn;
    [SerializeField] private GameObject continueBtn;
    [SerializeField] private RectTransform popupSetting;
    [SerializeField] private RectTransform popupTutorial;
    [SerializeField] private GameObject offMusicIcon;
    [SerializeField] private GameObject onMusicIcon;
    [SerializeField] private GameObject offSoundIcon;
    [SerializeField] private GameObject onSoundIcon;

    bool musicStatus = true;
    bool effectStatus = true;
    
    private const string GAME_SAVED_KEY = "GameSaved";
    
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
    
    private void Start()
    {
        InitToggle();
        CheckSaveGame();
    }
    
    private void CheckSaveGame()
    {
        bool hasSaveGame = PlayerPrefs.GetInt(GAME_SAVED_KEY, 0) == 1;
        
        if (hasSaveGame)
        {
            newGameBtn.SetActive(true);
            continueBtn.SetActive(true);
        }
        else
        {
            newGameBtn.SetActive(true);
            continueBtn.SetActive(false);
        }
    }
    
    public void InitToggle()
    {
        offMusicIcon.SetActive(!musicStatus);
        onMusicIcon.SetActive(musicStatus);
        offSoundIcon.SetActive(!effectStatus);
        onSoundIcon.SetActive(effectStatus);
    }
    
    public void ToggleMusic()
    {
        musicStatus = !musicStatus;
        offMusicIcon.SetActive(!musicStatus);
        onMusicIcon.SetActive(musicStatus);
        AudioManager.Instance.SetStatusMusic(musicStatus);
    }
    
    public void ToggleEffect()
    {
        effectStatus = !effectStatus;
        offSoundIcon.SetActive(!effectStatus);
        onSoundIcon.SetActive(effectStatus);
        AudioManager.Instance.SetStatusEffect(effectStatus);
    }
    
    public void NewGame()
    {
        Debug.Log("New Game button clicked - Clearing all save data");
        
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        
        DeleteSaveFile();
        
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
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
    
    public void ContinueGame()
    {
        Debug.Log("Continue Game button clicked");
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
    
    public void PlayGame()
    {
        Debug.Log("Play Game button clicked");
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
    
    public void OpenPopupSetting()
    {
        popupSetting.gameObject.SetActive(true);
    }

    public void OpenPopupTutorial()
    {
        popupTutorial.gameObject.SetActive(true);
    }
    
    public void QuitGame()
    {
        Debug.Log("Quit Game button clicked");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}