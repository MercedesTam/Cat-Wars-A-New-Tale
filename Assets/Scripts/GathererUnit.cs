using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class GathererUnit : MonoBehaviour
{
    [Header("Carrying")]
    public ResourceType carriedType;
    public int carriedAmount = 0;
    public int maxCarry = 10;

    [Header("Distances")]
    public float gatherDistance = 2f;
    public float dropoffDistance = 2.5f;

    [Header("Timing")]
    public float gatherInterval = 1f; // 1 resource per second

    private NavMeshAgent agent;
    private BaseBuilding playerBase;

    private Coroutine jobRoutine;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        playerBase = BaseBuilding.PlayerBase;
        if (playerBase == null)
            Debug.LogWarning($"{name}: No PlayerBase found. Make sure AstralSpire has BaseBuilding.", this);
    }

    /// <summary>Called by SelectionManager when right-clicking a resource node.</summary>
    public void Gather(ResourceNode node)
    {
        if (node == null) return;

        // stop old job
        if (jobRoutine != null)
            StopCoroutine(jobRoutine);

        jobRoutine = StartCoroutine(GatherJob(node));
    }

    IEnumerator GatherJob(ResourceNode node)
    {
        // Step 1: Walk to node
        agent.isStopped = false;
        agent.SetDestination(node.transform.position);

        while (node != null && Vector3.Distance(transform.position, node.transform.position) > gatherDistance)
            yield return null;

        if (node == null)
        {
            jobRoutine = null;
            yield break;
        }

        carriedType = node.resourceType;

        // Step 2: Gather 1 per interval until full or node empty
        while (node != null && carriedAmount < maxCarry)
        {
            int gained = node.Harvest(1);
            if (gained <= 0) break;

            carriedAmount += gained;
            yield return new WaitForSeconds(gatherInterval);
        }

        // Step 3: Return to base drop-off point
        if (playerBase == null)
        {
            Debug.LogWarning($"{name}: PlayerBase is missing during deposit.", this);
            jobRoutine = null;
            yield break;
        }

        Vector3 dropPos = playerBase.GetDropOffPosition();
        agent.SetDestination(dropPos);

        while (Vector3.Distance(transform.position, dropPos) > dropoffDistance)
            yield return null;

        // Step 4: Deposit
        if (carriedAmount > 0)
        {
            playerBase.Deposit(carriedType, carriedAmount);
            carriedAmount = 0;
        }

        jobRoutine = null;
    }
}
