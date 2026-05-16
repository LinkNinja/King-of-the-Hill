using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour, IDamageable
{

   [SerializeField]
    private int maxHealth = 6;
    [SerializeField]
    private int currentHealth;

    [SerializeField]
    private float invincibilityDuration;
    
    private float flashInterval = 0.1f;

    private bool isInvincible = false;

    private SpriteRenderer spriteRenderer;

    public event Action<int> OnHealthChanged;
   

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }



    public void TakeDamage(int amount)
    {
        if (isInvincible)
            return;


        AudioManager.Instance.PlaySFX(AudioManager.Instance.playerHurtSFX);
        currentHealth -= amount;
        OnHealthChanged?.Invoke(currentHealth);

        if (GameSettings.CameraShakeEnabled)
        {
            // Camera shake on hit
            CinemachineShake.Instance.ShakeCamera(1f, .1f);

        }

        // Start Invincibility Coroutine
        StartCoroutine(InvincibilityRoutine());

        if (currentHealth <= 0)
        {
            Die();
            GameManager.Instance.TriggerGameOver();
        }
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;

        float elapsed = 0f;

        while (elapsed < invincibilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval;
        }

        spriteRenderer.enabled = true;
        isInvincible = false;
    }


    void Die()
    {
     
        AudioManager.Instance.PlaySFX(AudioManager.Instance.playerDeathSFX);
        FindAnyObjectByType<EnemySpawner>().StopSpawning();
    }

}
