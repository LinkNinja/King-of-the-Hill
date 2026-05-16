using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenuManager : MonoBehaviour
{

    public GameObject pauseMenuPanel;
    public GameObject settingsPanel;
    public GameObject crosshair;

    public static bool isPaused { get; private set; }

    // Start is called before the first frame update
    void Start()
    {

        isPaused = false;
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {

        if (GameManager.IsGameOver)
            return;


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel.activeSelf)
            {
                // if settings is open close it and return to pause menu
                settingsPanel.SetActive(false);
                pauseMenuPanel.SetActive(true);
            }
            else
            {
                if (isPaused)
                    ResumeGame();
                else
                    PauseGame();
            }


        }
        
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pauseMenuPanel.SetActive(true);

        crosshair.SetActive(false);
        Cursor.visible = true;
        

    }

    public void ResumeGame()
    {
        if (GameManager.IsGameOver)
            return;

        isPaused = false;
        Time.timeScale = 1f;
        pauseMenuPanel.SetActive(false);


        crosshair.SetActive(true);

        Cursor.visible = false;

        
    }


    public void OpenSettings()
    {
        pauseMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void ReturnToMainMenu()
    {


        Time.timeScale = 1f;
        isPaused = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
