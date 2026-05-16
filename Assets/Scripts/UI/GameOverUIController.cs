using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUIController : MonoBehaviour
{


    [Header("UI References")]
    [SerializeField]
    private CanvasGroup blackFadeOverlay;
    [SerializeField]
    private CanvasGroup whiteFadeOverlay;
    [SerializeField]
    private RectTransform leftContainer;
    [SerializeField]
    private RectTransform rightContainer;
    [SerializeField]
    private GameObject gameOverPanel;

    [Header("Stats Text")]
    [SerializeField]
    private TMP_Text timeSurvivedText;
    [SerializeField]
    private TMP_Text enemiesKilledText;
    [SerializeField]
    private TMP_Text accuracyText;


    public void ShowGameOverUI(int score, float survivalTime, float accuracy)
    {
        StartCoroutine(GameOverSequence(score, survivalTime, accuracy));
    }

    private IEnumerator GameOverSequence(int score, float survivalTime, float accuracy)
    {
        yield return StartCoroutine(FadeBlackOverlay());
        gameOverPanel.SetActive(true);
        
        UpdateStatsUI(score, survivalTime, accuracy);
        yield return StartCoroutine(SlideInUI());


        //Play game over music
        AudioManager.Instance.PlayMusic(AudioManager.Instance.gameOverMusic);

    }


    private IEnumerator FadeBlackOverlay()
    {
        float duration = 1f;
        float t = 0f;
        
        while(t < duration)
        {
            t += Time.unscaledDeltaTime;
            blackFadeOverlay.alpha = Mathf.Lerp(0f, 1f, t / duration);
            yield return null;
        }

    }

    public IEnumerator FadeToWhite(float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            whiteFadeOverlay.alpha = Mathf.Lerp(0f, 1f, t / duration);
            yield return null;

        }
    }

    private IEnumerator SlideInUI()
    {

        float duration = 0.6f;
        float t = 0f;

        //Play slide in sfx
        AudioManager.Instance.PlaySFX(AudioManager.Instance.uiSlideInSFX);


        Vector2 leftStart = new Vector2(-600, leftContainer.anchoredPosition.y);
        Vector2 leftEnd = new Vector2(0, leftContainer.anchoredPosition.y);

        Vector2 rightStart = new Vector2(600, rightContainer.anchoredPosition.y);
        Vector2 rightEnd = new Vector2(0, rightContainer.anchoredPosition.y);


        while (t < duration)
        {

            t += Time.unscaledDeltaTime;
            float lerp = Mathf.SmoothStep(0f, 1f, t / duration);


            leftContainer.anchoredPosition = Vector2.Lerp(leftStart, leftEnd, lerp);
            rightContainer.anchoredPosition = Vector2.Lerp(rightStart, rightEnd, lerp);

            yield return null;
        }

    }

    private void UpdateStatsUI(int score, float survivalTime, float accuracy)
    {
        int minutes = Mathf.FloorToInt(survivalTime / 60f);
        int seconds = Mathf.FloorToInt(survivalTime % 60f);


        timeSurvivedText.text = $"Time Survived: {minutes:00}:{seconds:00}";
        enemiesKilledText.text = $"Enemies Killed: {score}";
        accuracyText.text = $"Accuracy: {accuracy:0.0}%";
    }


    public void OnTryAgainPressed()
    {
        //StartCoroutine(RestartSequence());
        AudioManager.Instance.PlaySFX(AudioManager.Instance.uiConfirmSFX);
        GameManager.Instance.RestartGame();
    }

    public void OnMainMenuPressed()
    {
        SceneManager.LoadScene("MainMenuScene");
        Debug.Log("LOAD MAIN MENU");
    }
}
