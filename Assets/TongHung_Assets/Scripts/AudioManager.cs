using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip enemyattackClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip collectClip;
    [SerializeField] private AudioClip playerWalk;
    [SerializeField] private AudioClip playerRun;
    [SerializeField] private AudioClip playerPickup;
    [SerializeField] private AudioClip playerDeath;
    [SerializeField] private AudioClip playerHurt;
    [SerializeField] private AudioClip playerMining;
    [SerializeField] private AudioClip playerAttack;
    [SerializeField] private AudioClip playerCutDown;
    [SerializeField] private AudioClip House;
    [SerializeField] private AudioClip Furnance;
    [SerializeField] private AudioClip Turret;
    [SerializeField] private AudioClip GoldForge;
    [SerializeField] private AudioClip Craft;

    private AudioSource footstepSource;
    private AudioSource buildingLoopSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            footstepSource = gameObject.AddComponent<AudioSource>();
            footstepSource.loop = true;
            footstepSource.playOnAwake = false;

            buildingLoopSource = gameObject.AddComponent<AudioSource>();
            buildingLoopSource.loop = true;
            buildingLoopSource.playOnAwake = false;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Tự động xử lý audio khi đổi scene
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Dừng các âm thanh loop liên quan đến gameplay
        StopPlayerMovementSound();
        StopBuildingLoop();

        // Nếu về Scene Menu (index 0), dừng nhạc nền của MainWorld
        if (scene.buildIndex == 0)
        {
            StopMusic();
        }
    }
    void Start()
    {
        musicAudioSource.clip = musicClip;
        musicAudioSource.Play();
    }
    public void SetStatusMusic(bool status)
    {
        if (status)
        {
            musicAudioSource.volume = 1;
        }
        else
        {
            musicAudioSource.volume = 0;
        }
    }
    public void SetStatusEffect(bool status)
    {
        if (status)
        {
            sfxAudioSource.volume = 1;
        }
        else
        {
            sfxAudioSource.volume = 0;
        }
    }
    public void PlayClickSound()
    {
        sfxAudioSource.PlayOneShot(clickClip);
    }
    public void PlayEnemyAttack()
    {
        sfxAudioSource.PlayOneShot(enemyattackClip);
    }
    public void PlayWinSound()
    {
        sfxAudioSource.PlayOneShot(winClip);
    }
    public void PlayLoseSound()
    {
        sfxAudioSource.PlayOneShot(loseClip);
    }
    public void PlayTreasureSound()
    {
        sfxAudioSource.PlayOneShot(collectClip);
    }
    //Player Sound Effects
    public void PlayPlayerWalk()
    {
        if (footstepSource == null || playerWalk == null) return;
        if (footstepSource.clip != playerWalk)
        {
            footstepSource.clip = playerWalk;
            footstepSource.Play();
        }
        else if (!footstepSource.isPlaying)
        {
            footstepSource.Play();
        }
    }
    public void PlayPlayerRun()
    {
        if (footstepSource == null || playerRun == null) return;
        if (footstepSource.clip != playerRun)
        {
            footstepSource.clip = playerRun;
            footstepSource.Play();
        }
        else if (!footstepSource.isPlaying)
        {
            footstepSource.Play();
        }
    }
    public void StopPlayerMovementSound()
    {
        if (footstepSource != null && footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }
    public void PlayPlayerPickup()
    {
        sfxAudioSource.PlayOneShot(playerPickup);
    }
    public void PlayPlayerDeath()
    {
        sfxAudioSource.PlayOneShot(playerDeath);
    }
    public void PlayPlayerHurt()
    {
        sfxAudioSource.PlayOneShot(playerHurt);
    }
    public void PlayPlayerMining()
    {
        sfxAudioSource.PlayOneShot(playerMining);
    }
    public void PlayPlayerAttack()
    {
        sfxAudioSource.PlayOneShot(playerAttack);
    }
    public void PlayPlayerCutDown()
    {
        sfxAudioSource.PlayOneShot(playerCutDown);
    }
    //Building Sound Effects
    public void PlayHouse()
    {
        if (buildingLoopSource == null) return;
        buildingLoopSource.clip = House;
        if (!buildingLoopSource.isPlaying) buildingLoopSource.Play();
    }
    public void PlayFurnance()
    {
        if (buildingLoopSource == null) return;
        buildingLoopSource.clip = Furnance;
        if (!buildingLoopSource.isPlaying) buildingLoopSource.Play();
    }
    public void PlayGoldForge()
    {
        if (buildingLoopSource == null) return;
        buildingLoopSource.clip = GoldForge;
        if (!buildingLoopSource.isPlaying) buildingLoopSource.Play();
    }
    public void StopBuildingLoop()
    {
        if (buildingLoopSource != null) buildingLoopSource.Stop();
    }

    public void PlayTurret()
    {
        sfxAudioSource.PlayOneShot(Turret);
    }
    
    public void PlayCraft()
    {
        sfxAudioSource.PlayOneShot(Craft);
    }

    // --- Music Control ---
    public void StopMusic()
    {
        if (musicAudioSource != null && musicAudioSource.isPlaying)
        {
            musicAudioSource.Stop();
        }
    }

    public void PlayMusic(AudioClip clip = null)
    {
        if (musicAudioSource == null) return;
        if (clip != null) musicAudioSource.clip = clip;
        if (musicAudioSource.clip != null)
        {
            musicAudioSource.Play();
        }
    }

    void Update()
    {
    }
}
