using UnityEngine;
using UnityEngine.AI;

public class AgentAI : MonoBehaviour
{
    [SerializeField]
    float speed;

    [SerializeField]
    Transform target;

    private NavMeshAgent agent;

    private void Start() {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update() {
        agent.speed = speed;
        if (target != null && agent.isOnNavMesh)
            agent.SetDestination(target.transform.position);
    }
}
