using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeartsUI : MonoBehaviour
{
    [Header("HeartSprites")]
    public Sprite fullHeart;
    public Sprite halfHeart;
    public Sprite emptyHeart;


    [Header("Setup")]
    public GameObject heartPrefab; // heart prefab
    public PlayerHealth playerHealth;


    private List<Image> heartImages = new List<Image>();



    // Start is called before the first frame update
    void Start()
    {
        CreateHearts();
        UpdateHearts(playerHealth.CurrentHealth);
        playerHealth.OnHealthChanged += UpdateHearts;
    }


    void CreateHearts()
    {
        int totalHearts = playerHealth.MaxHealth / 2;

        //For loop to fill the heart panel
        for(int i = 0; i < totalHearts; i++)
        {
            GameObject heart = Instantiate(heartPrefab, transform);
            Image img = heart.GetComponent<Image>();
            heartImages.Add(img);
        }

    }


    void UpdateHearts(int currentHealth)
    {

        for(int i = 0; i < heartImages.Count; i++)
        {
            int heartHealth = currentHealth - (i * 2);
            if (heartHealth >= 2)
                heartImages[i].sprite = fullHeart;
            else if (heartHealth == 1)
                heartImages[i].sprite = halfHeart;
            else
                heartImages[i].sprite = emptyHeart;



        }


    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
