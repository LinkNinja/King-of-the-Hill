using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{

    public static AudioManager Instance;

    [Header("Mixer")]
    public AudioMixer audioMixer;

    [Header("Player SFX")]
    public AudioClip shootSFX;
    public AudioClip reloadStartSFX;
    public AudioClip reloadCompleteSFX;
    public AudioClip emptyClickSFX;
    public AudioClip playerHurtSFX;
    public AudioClip playerDeathSFX;

    [Header("Enemy SFX")]
    public AudioClip enemyHurtSFX;
    public AudioClip enemyDeathSFX;


    [Header("Enemy Attacks")]
    public AudioClip enemyMeleeAttackSFX;
    public AudioClip enemyPistolShotSFX;
    public AudioClip enemyTommyGunShotSFX;


    [Header("UI SFX")]
    public AudioClip uiClickSFX;
    public AudioClip uiHoverSFX;
    public AudioClip uiSlideInSFX;
    public AudioClip uiConfirmSFX;

    private AudioSource sfxSource;

    [Header("Music")]
    public AudioSource musicSource;
    public AudioClip gameplayMusic;
    public AudioClip mainMenuMusic;
    public AudioClip gameOverMusic;


    private void Start()
    {
        ApplySavedMixerValues();
    }

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        sfxSource = GetComponent<AudioSource>();
    }

    private void ApplySavedMixerValues()
    {
        float master = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
        float music = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        audioMixer.SetFloat("MasterVolume", Mathf.Log10(master) * 20f);
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(music) * 20f);
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(sfx) * 20f);
    }



    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if(sfxSource == null)
        {
            Debug.LogWarning("SFX Source is missing on AudioManager");
            return;
        }

        if(clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }

    }


    public void PlayMusic(AudioClip clip, float volume = 1f)
    {
        if(musicSource == null)
        {
            Debug.LogWarning("MusicSource is missing in AudioManager");
            return;
        }

        if (clip == null)
            return;

        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.loop = true;
        musicSource.Play();
    }


    private IEnumerator FadeInMusic(AudioClip clip, float duration, float targetVolume)
    {
        if (musicSource == null || clip == null)
            yield break;

        musicSource.clip = clip;
        musicSource.volume = 0f;
        musicSource.loop = true;
        musicSource.Play();

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(0f, targetVolume, t / duration);
            yield return null;
        }

        musicSource.volume = targetVolume;

    }

    public void PlayMusicWithFade(AudioClip clip, float duration = 1f, float targetVolume = 1f)
    {
        StartCoroutine(FadeInMusic(clip, duration, targetVolume));
    }

}
