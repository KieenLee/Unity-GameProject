using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;
    [SerializeField] private GameObject homeUI;
    [SerializeField] private RectTransform popupSetting;
    [SerializeField] private GameObject offMusicIcon;
    [SerializeField] private GameObject onMusicIcon;
    [SerializeField] private GameObject offSoundIcon;
    [SerializeField] private GameObject onSoundIcon;

    bool musicStatus = true;
    bool effectStatus = true;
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
        // TODO: Implement music toggle functionality
    }
    public void ToggleEffect()
    {
        effectStatus = !effectStatus;
        offSoundIcon.SetActive(!effectStatus);
        onSoundIcon.SetActive(effectStatus);
        // TODO: Implement sound effect toggle functionality
    }
    public void PlayGame()
    {
        Debug.Log("Play Game button clicked");
        // TODO: Implement scene transition to the main game
    }
    public void OpenPopupSetting()
    {
        popupSetting.gameObject.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game button clicked");
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
    public void OpenHomeUI()
    {
        homeUI.SetActive(true);
    }
}

// Test mergeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee 
// Test 2
// Test 3 