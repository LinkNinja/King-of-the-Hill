using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    private Transform player;
    public float attackRange = 2f;
    private Animator animator;

    private BaseEnemyCombat combat;
    private EnemyHealth health;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        combat = GetComponent<BaseEnemyCombat>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        health = GetComponent<EnemyHealth>();

        if (player == null)
        {
            Debug.LogError("PLAYER NOT FOUND - CHECK TAG OR SPAWN TIMING");
        }

        if(combat == null)
        {
            Debug.LogError("NO COMBAT SCRIPT FOUND ON ENEMY: " + gameObject.name);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (health.isHurt || health.isDead)
        {
            rb.velocity = Vector2.zero;
            animator.SetBool("isRunning", false);
            return;
        }

        FacePlayer();

        if (combat.IsAttacking)
        {
            rb.velocity = Vector2.zero;
            animator.SetBool("isRunning", false);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if(distance > attackRange)
        {
            MoveTowardsPlayer();
        }
        else
        {
            rb.velocity = Vector2.zero;
            animator.SetBool("isRunning", false);
            combat.TryAttack();
        }
      
        
    }

    void MoveTowardsPlayer()
    {
        animator.SetBool("isRunning", true);
        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = direction * speed;
    }

    void AttackPlayer()
    {
        if (Vector2.Distance(transform.position, player.transform.position) <= attackRange)
        {
            rb.velocity = Vector2.zero;
            Debug.Log("Attack");
            animator.SetTrigger("Attack");
        }
    }



    void FacePlayer()
    {
        if (player == null)
            return;

        Vector3 scale = transform.localScale;

        if(player.position.x > transform.position.x)
       
            scale.x = Mathf.Abs(scale.x);
        else
        
            scale.x = -Mathf.Abs(scale.x);

        transform.localScale = scale;
        

           
    }
}
