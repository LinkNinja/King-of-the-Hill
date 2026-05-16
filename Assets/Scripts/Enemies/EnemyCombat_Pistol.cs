using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat_Pistol : EnemyCombat_Ranged
{
    public override void PerformAttack()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyPistolShotSFX);
        ShootRayCast();

    }
}
