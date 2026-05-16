using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{


    public int maxHealth = 100;
    private int currentHealth;
    [SerializeField]
    private Animator animator;
    public bool isHurt = false;
    public bool isDead = false;

    private Collider2D mainCollider;
    private BaseEnemyCombat combat;



    void Start()
    {
        currentHealth = maxHealth;
        mainCollider = GetComponent<Collider2D>();
        combat = GetComponent<BaseEnemyCombat>();
    }


    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        currentHealth -= amount;
        animator.SetTrigger("Hit");
        if (currentHealth <= 0)
        {
            Die();
            
        }
    }

    public void Die()
    {
        isDead = true;
        //Play death animations, drop loot,etc.
        animator.SetTrigger("Die");
        GetComponent<EnemyMovement>().enabled = false;
        GetComponent<BaseEnemyCombat>().enabled = false;
        mainCollider.enabled = false;

        //Play Enemy death sfx
        AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyDeathSFX);

        //Hit box colliders in children
        foreach(Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }


        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        Destroy(gameObject, 3f);
        GameManager.Instance.AddScore(1);
    }


    public void StartHurt()
    {
        isHurt = true;
        combat.CancelAttack();
    }
    public void EndHurt()
    {
        isHurt = false;
    }

}
