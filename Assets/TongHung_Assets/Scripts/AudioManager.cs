using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip attackClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip collectClip;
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
        sfxAudioSource.PlayOneShot(attackClip);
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
    // Update is called once per frame
    void Update()
    {
        
    }
}
