using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat_Melee : BaseEnemyCombat
{
    public float attackRange = 1.5f;
    public LayerMask playerLayer;



    public override void PerformAttack()
    {
        // Check if playeer is in range to try and attack
        float distance = Vector2.Distance(transform.position, player.position);
        if(distance <= attackRange)
        {
            IDamageable dmg = player.GetComponent<IDamageable>();
            if(dmg != null)
            {
                dmg.TakeDamage((int)damage);
                AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyMeleeAttackSFX);
            }
        }
    }


}
