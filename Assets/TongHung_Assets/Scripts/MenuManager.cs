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
    
    // Ki?m tra xem có save game không ð? hi?n th? nút phù h?p
    private void CheckSaveGame()
    {
        bool hasSaveGame = PlayerPrefs.GetInt(GAME_SAVED_KEY, 0) == 1;
        
        if (hasSaveGame)
        {
            // Ð? chõi r?i -> hi?n th? c? 2 nút New Game và Continue
            newGameBtn.SetActive(true);
            continueBtn.SetActive(true);
        }
        else
        {
            // Chýa chõi bao gi? -> ch? hi?n th? New Game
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
    
    // Chõi game m?i - xóa toàn b? save c?
    public void NewGame()
    {
        Debug.Log("New Game button clicked - Clearing all save data");
        
        // Xóa toàn b? PlayerPrefs ð? b?t ð?u game m?i
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        
        // Load vào scene game
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
    
    // Ti?p t?c game - gi? nguyên save
    public void ContinueGame()
    {
        Debug.Log("Continue Game button clicked");
        
        // Load vào scene game v?i save hi?n t?i
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
    
    // Ð? týõng thích ngý?c v?i code c?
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
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}