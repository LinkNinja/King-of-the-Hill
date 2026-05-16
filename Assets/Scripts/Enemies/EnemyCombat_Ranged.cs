using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat_Ranged : BaseEnemyCombat
{


    [Header("Ranged Settings")]
    public Transform firePoint;
    public LayerMask playerLayer;
    public GameObject bulletTrailPrefab;



    protected void ShootRayCast()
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
