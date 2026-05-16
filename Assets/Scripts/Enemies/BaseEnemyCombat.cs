using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseEnemyCombat : MonoBehaviour
{

    [Header("Attack Settings")]
    public float attackCoolDown = 1.5f;
    public float damage = 10f;

    protected Animator animator;
    protected Transform player;
    protected float lastAttackTime;

    public bool IsAttacking { get; protected set; }

    // Start is called before the first frame update
    protected virtual void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
   
    }

    public void TryAttack()
    {
        if(Time.time > lastAttackTime + attackCoolDown && !IsAttacking)
        {
            IsAttacking = true;
            animator.SetTrigger("Attack");
            lastAttackTime = Time.time;
        }
    }

    public virtual void PerformAttack()
    {

    }


    public void EndAttack()
    {
        IsAttacking = false;
    }

    public void CancelAttack()
    {
        IsAttacking = false;
        animator.ResetTrigger("Attack");
    }


}
