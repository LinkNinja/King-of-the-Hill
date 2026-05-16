using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class ScoreUI : MonoBehaviour
{


    [SerializeField] private TMP_Text scoreText;


    // Start is called before the first frame update
    void Start()
    {

        GameManager.Instance.OnScoreChanged += UpdateScoreText;

        UpdateScoreText(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void UpdateScoreText(int newScore)
    {

        scoreText.text = "Score: " + newScore;


    }
}
