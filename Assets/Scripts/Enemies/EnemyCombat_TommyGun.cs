using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat_TommyGun : EnemyCombat_Ranged
{


    [Header("Tommy Gun Settings")]
    public int burstCount = 5;
    public float burstDelay = 0.1f;


    public override void PerformAttack()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyTommyGunShotSFX);
        StartCoroutine(BurstFire());
    }


    private IEnumerator BurstFire()
    {

        for (int i = 0; i<burstCount; i++)
        {
            ShootRayCast();
            
            yield return new WaitForSeconds(burstDelay);


        }
    }

}
