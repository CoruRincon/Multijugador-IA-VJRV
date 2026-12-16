using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class AgentAI : MonoBehaviour
{
    public enum AgentType {
        FETCH,
        PATROL,
        PATROL_RANDOM,
        POINT,
        POINT_PATROL
    }


    [SerializeField]
    Transform player;

    [SerializeField]
    AgentType agentType;

    [SerializeField]
    float speed;

    [SerializeField]
    Transform target;
    
    [SerializeField]
    Transform[] patrolTarget;

    [SerializeField]
    int maxPatrolSize;

    [SerializeField] 
    Vector3 center = new Vector3(0f, 50f, 0f);

    [SerializeField]
    float randomPointRadius;

    [SerializeField]
    LayerMask hitLayers = ~0;

    private NavMeshAgent agent;

    private Animator anim;

    public bool fetched;

    private int routeIndex;

    [SerializeField]
    Vector3[] randomPatrolTargets;

    private void Start() {
        InitializeAgent();
    }

    private void InitializeAgent() {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        switch (agentType) {
            case AgentType.FETCH:

            break;

            case AgentType.PATROL:
                routeIndex = 0;
            break;

            case AgentType.PATROL_RANDOM:
                agent.SetDestination(GetRandomCheckpoint());
            break;

            case AgentType.POINT:
                agent.SetDestination(GetRandomPoint());
            break;

            case AgentType.POINT_PATROL:
                randomPatrolTargets = new Vector3[maxPatrolSize];
                for (int i = 0; i < maxPatrolSize; i++) {
                    randomPatrolTargets[i] = GetRandomPoint();
                }
            break;
        }
    }

    private void Update() {
        agent.speed = speed;

        switch (agentType) {
            case AgentType.FETCH:
                if (target != null && agent.isOnNavMesh)
                    if(!fetched)
                        agent.SetDestination(target.transform.position);
                    else 
                        agent.SetDestination(GameObject.FindGameObjectWithTag("Player").transform.position);

                break;

            case AgentType.PATROL:
                if (CheckDestinationReached()) {
                    if (routeIndex >= patrolTarget.Length - 1)
                        routeIndex = 0;
                    else
                        routeIndex++;
                }

                agent.SetDestination(patrolTarget[routeIndex].transform.position);
                
                break;

            case AgentType.PATROL_RANDOM:
                if (CheckDestinationReached()) {
                    agent.SetDestination(GetRandomCheckpoint());
                }
                break;

            case AgentType.POINT:
                if (CheckDestinationReached()) {
                    agent.SetDestination(GetRandomPoint());
                }
                break;

            case AgentType.POINT_PATROL:
                if (randomPatrolTargets.Length > 0) {
                    if (CheckDestinationReached()) {
                        if (routeIndex >= randomPatrolTargets.Length - 1)
                            routeIndex = 0;
                        else
                            routeIndex++;
                    }

                    agent.SetDestination(randomPatrolTargets[routeIndex]);
                }

                break;
        }

        if(anim != null) {
            float velocity = agent.velocity.magnitude / agent.speed;
            if (velocity >= 0.2f) {
                anim.SetBool("isWalking", true);
            } else {
                anim.SetBool("isWalking", false);
            }
        }
    }

    private Vector3 GetRandomPoint() {
        for (int i = 0; i < 10; i++) {
            // New random origin on every attempt
            Vector2 offset = Random.insideUnitCircle * randomPointRadius;
            Vector3 origin = new Vector3(center.x + offset.x, center.y, center.z + offset.y);

            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, Mathf.Infinity, hitLayers)) {
                // Use the return value, and return the snapped position
                if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, 0.5f, NavMesh.AllAreas)) {
                    Debug.DrawLine(origin, navHit.position, Color.green, 2f);
                    return navHit.position;
                }
            }

            Debug.DrawRay(origin, Vector3.down * 1000f, Color.red, 2f);
        }

        Debug.LogWarning("No valid random point found, staying in place");
        return transform.position;
    }

    private Vector3 GetRandomCheckpoint() {
        Vector3 newPos = patrolTarget[Random.Range(0, patrolTarget.Length)].transform.position;
        while (newPos == agent.destination){
            newPos = patrolTarget[Random.Range(0, patrolTarget.Length)].transform.position;
        }
        return newPos;
    }

    private bool CheckDestinationReached() {
        if (agent.pathPending) return false;

        if (agent.remainingDistance <= agent.stoppingDistance) {
            if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
                return true;
        }
        return false;
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Fetch")){
            fetched = true;
        }
    }
}
