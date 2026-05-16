using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    

    public void OnTryAgainPressed()
    {
        //StartCoroutine(RestartSequence());
        AudioManager.Instance.PlaySFX(AudioManager.Instance.uiConfirmSFX);
        GameManager.Instance.RestartGame();
    }

    public void OnMainMenuPressed()
    {
        //SceneManager.LoadScene("Main Menu");
        Debug.Log("LOAD MAIN MENU");
    }


}
