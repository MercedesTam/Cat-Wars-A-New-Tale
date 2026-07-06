using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class UnitController : MonoBehaviour
{
    NavMeshAgent agent;
    [Tooltip("Assign the selection ring/visual here")]
    public GameObject selectionVisual;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (selectionVisual) selectionVisual.SetActive(false);
    }

    public void SetSelected(bool selected)
    {
        if (selectionVisual) selectionVisual.SetActive(selected);
    }

    public void MoveTo(Vector3 destination)
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(destination);
    }

    // Optional: simple debug to show agent target in Scene
    void OnDrawGizmosSelected()
    {
        if (agent != null && agent.hasPath)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, agent.destination);
        }
    }
}
