using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{

    public enum HitboxType { Head, Body}
    public HitboxType hitboxType;
    private EnemyHealth enemyHealth;


    private void Awake()
    {
        enemyHealth = GetComponentInParent<EnemyHealth>();
    }

    public void ApplyHit()
    {
        if(hitboxType == HitboxType.Head)
        {
            //Instant Kill.
            enemyHealth.TakeDamage(enemyHealth.maxHealth);
            //Play Death sfx
            AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyDeathSFX);
        }
        else
        {
            //Body Shot
            enemyHealth.TakeDamage(25);
            //Play hurt sfx
            AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyHurtSFX);
        }

    }
 
}
