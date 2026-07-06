using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class CombatUnit : UnitBase
{
    private NavMeshAgent agent;
    private UnitBase currentTarget;
    private bool isAttacking = false;

    protected override void Start()
    {
        base.Start();
        agent = GetComponent<NavMeshAgent>();
    }

    public void AttackTarget(UnitBase target)
    {
        if (target == null || target.faction == faction) return; // no friendly fire

        currentTarget = target;
        StopAllCoroutines();
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        // stop if target missing or dead
        while (currentTarget != null && !currentTarget.IsDead)
        {
            if (agent == null)
            {
                Debug.LogWarning($"{name}: No NavMeshAgent found!");
                yield break;
            }

            // also check if target’s transform still exists
            if (currentTarget.transform == null) yield break;

            agent.SetDestination(currentTarget.transform.position);

            float distance = Vector3.Distance(transform.position, currentTarget.transform.position);

            if (distance <= attackRange)
            {
                agent.isStopped = true;
                if (!isAttacking)
                    StartCoroutine(DoAttack());
            }
            else
                agent.isStopped = false;

            yield return null;
        }

        agent.isStopped = false;
        currentTarget = null;
    }


    IEnumerator DoAttack()
    {
        isAttacking = true;
        currentTarget.TakeDamage(attackDamage);
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }
}
