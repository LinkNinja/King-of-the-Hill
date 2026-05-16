using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BulletUI : MonoBehaviour
{

    [Header("Bullet Sprites")]
    public Sprite fullBullet;
    public Sprite emptyBullet;

    [Header("Setup")]
    public GameObject bulletPrefab;
    public ShootAtMouse playerShooting;



    private List<Image> bulletImages = new List<Image>();



    // Start is called before the first frame update
    void Start()
    {
        CreateBullets();
        UpdateBullets(playerShooting.CurrentAmmo);
        playerShooting.OnAmmoChanged += UpdateBullets;
        
    }




    void CreateBullets()
    {

        for(int i = 0; i< playerShooting.MaxAmmo; i++)
        {

            GameObject bullet = Instantiate(bulletPrefab, transform);
            Image img = bullet.GetComponent<Image>();
            bulletImages.Add(img);

        }

    }


    void UpdateBullets(int currentAmmo)
    {

        for(int i = 0; i < bulletImages.Count; i++)
        {
            if (i < currentAmmo)
                bulletImages[i].sprite = fullBullet;
            else
                bulletImages[i].sprite = emptyBullet;

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
