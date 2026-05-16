using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackCooldown;
    public float damage = 10f;

    [Header("Shooting")]
    public Transform firePoint; // assign in inspector
    public LayerMask playerLayer;
    public GameObject bulletTrailPrefab; // optional tracer

    private Animator animator;
    private float lastAttackTime;
    public bool IsAttacking { get; private set; }

    private Transform player;
    

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }


    public void TryAttack()
    {
        if(Time.time >= lastAttackTime + attackCooldown)
        {
            IsAttacking = true;
            animator.SetTrigger("Attack");
            lastAttackTime = Time.time;
        }
    }


    public void EndAttack()
    {
        IsAttacking = false;
    }


    public void ShootPlayer()
    {
        if (player == null || firePoint == null) return;

        Vector2 direction = (player.position - firePoint.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(
            firePoint.position,
            direction,
            100f,
            playerLayer
        );

        if (hit.collider != null)
        {
            // Use IDamageable so this works for any damageable target
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage((int)damage);
            }

            // Optional: spawn tracer from firePoint to hit point
            if (bulletTrailPrefab != null)
            {
                GameObject trail = Instantiate(bulletTrailPrefab, firePoint.position, Quaternion.identity);
                StartCoroutine(AnimateTrail(trail, hit.point));
            }
        }
        else
        {
            // Optional: tracer to "miss" point far away
            if (bulletTrailPrefab != null)
            {
                Vector2 missPoint = (Vector2)firePoint.position + direction * 20f;
                GameObject trail = Instantiate(bulletTrailPrefab, firePoint.position, Quaternion.identity);
                StartCoroutine(AnimateTrail(trail, missPoint));
            }
        }
    }

    private IEnumerator AnimateTrail(GameObject trail, Vector2 targetPoint)
    {
        float time = 0f;
        float duration = 0.1f;

        Vector2 start = firePoint.position;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            trail.transform.position = Vector2.Lerp(start, targetPoint, t);
            yield return null;
        }

        Destroy(trail);
    }

}
