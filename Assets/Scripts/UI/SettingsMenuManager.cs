using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SettingsMenuManager : MonoBehaviour
{

    [Header("Audio")]
    public AudioMixer audioMixer;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Gameplay")]
    public Toggle camerShakeToggle;
    public Toggle damageFlashToggle;

    [Header("Visual")]
    public Toggle fullScreenToggle;
    public Toggle vSyncToggle;

    void Start()
    {
        InitializeDefaultAudioSettings();
        LoadSettings();
        
    }

  
    public void SetMasterVolume(float value)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    public void SetMusicVolume(float value)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat("SFXVolume", value);
    }


    public void SetCameraShake(bool enabled)
    {
        PlayerPrefs.SetInt("CameraShake", enabled ? 1 : 0);
        //Camera shake read this value
    }

    public void SetDamageFlash(bool enabled)
    {
        PlayerPrefs.SetInt("DamageFlash", enabled ? 1 : 0);
        //Damage flash system read this value
    }

    public void SetFullScreen(bool enabled)
    {
        Screen.fullScreen = enabled;
        PlayerPrefs.SetInt("Fullscreen", enabled ? 1 : 0);
    }

    public void SetVSync(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        PlayerPrefs.SetInt("VSync", enabled ? 1 : 0);

    }


    private void InitializeDefaultAudioSettings()
    {
        
        if (!PlayerPrefs.HasKey("MasterVolume"))
        {
            PlayerPrefs.SetFloat("MasterVolume", 0.5f);
            PlayerPrefs.SetFloat("MusicVolume", 0.5f);
            PlayerPrefs.SetFloat("SFXVolume", 0.5f);
            PlayerPrefs.Save();
        }
    }

    //LOAD SETTINGS
    private void LoadSettings()
    {

        float master = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
        float music = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 0.5f);


        masterSlider.value = master;
        musicSlider.value = music;
        sfxSlider.value = sfx;

        SetMasterVolume(master);
        SetMusicVolume(music);
        SetSFXVolume(sfx);
    
        bool shake = PlayerPrefs.GetInt("CameraShake", 1) == 1;
        bool flash = PlayerPrefs.GetInt("DamageFlash", 1) == 1;

        camerShakeToggle.isOn = shake;
        damageFlashToggle.isOn = flash;

        bool fullScreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        bool vsync = PlayerPrefs.GetInt("VSync", 1) == 1;

        fullScreenToggle.isOn = fullScreen;
        vSyncToggle.isOn = vsync;

        Screen.fullScreen = fullScreen;
        QualitySettings.vSyncCount = vsync ? 1 : 0;


    }

}
