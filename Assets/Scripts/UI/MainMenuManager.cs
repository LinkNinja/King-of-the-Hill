using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{

    private void Start()
    {
        AudioManager.Instance.PlayMusicWithFade(AudioManager.Instance.mainMenuMusic, 5f, 1f);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

    }

    public void StartGame()
    {

        GameManager.ResetGameOverState();
        SceneManager.LoadScene("GameplayScene");
    }

    public void OpenSettings()
    {
        
    }

    public void QuitGame()
    {
        Application.Quit();
        
    }

}
