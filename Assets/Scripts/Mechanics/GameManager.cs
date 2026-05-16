using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance { get; private set; }
    public event Action<int> OnScoreChanged;
    private int currentScore = 0;
    private float survivalTime = 0f;
    public static bool IsGameOver { get; private set; }

    [SerializeField]
    private GameOverUIController gameOverUI;

    [SerializeField]
    private Animator playerAnimator;

    [SerializeField]
    private PlayerStats playerStats;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

    }

    private void Start()
    {
        AudioManager.Instance.PlayMusic(AudioManager.Instance.gameplayMusic);
        IsGameOver = false;
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        OnScoreChanged?.Invoke(currentScore);
    }


    public int GetScore()
    {
        return currentScore;
    }


    public void UpdateSurvivalTime(float time)
    {
        survivalTime = time;
    }


    public float GetSurvivalTime()
    {
        return survivalTime;
    }


    public void TriggerGameOver()
    {

        IsGameOver = true;
        StartCoroutine(FadeOutMusic());
        StartCoroutine(GameOverSequence());
        
    }

    private IEnumerator GameOverSequence()
    {
        // wait for player death animation
        yield return new WaitUntil(() => playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);

        // freeze gameplay after death animation finishes
        Time.timeScale = 0f;

        // calculate accuracy
        float accuracy = playerStats.GetAccuracy();

        // show GAME OVER UI (FADE BLACK THEN SLIDE IN)
        gameOverUI.ShowGameOverUI(currentScore, survivalTime, accuracy);

        // wait for button clicks
        
    }

    public void RestartGame()
    {
        IsGameOver = false;
        StartCoroutine(RestartSequence());
    }

    private IEnumerator RestartSequence()
    {
        yield return StartCoroutine(gameOverUI.FadeToWhite(0.6f));

        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }

    public void StopGamePlay()
    {
        Time.timeScale = 0f;
    }

    private IEnumerator FadeOutMusic()
    {
        float duration = 1f;
        float startVolume = AudioManager.Instance.musicSource.volume;

        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            float v = Mathf.Lerp(startVolume, 0f, t / duration);
            AudioManager.Instance.musicSource.volume = v;
            
            yield return null;
        }

        AudioManager.Instance.musicSource.Stop();
        AudioManager.Instance.musicSource.volume = startVolume;
    }

    public static void ResetGameOverState()
    {
        IsGameOver = false;
    }
}