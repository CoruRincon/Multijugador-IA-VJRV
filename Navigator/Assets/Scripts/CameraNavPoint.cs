using UnityEngine;
using UnityEngine.AI;

public class CameraNavPoint : MonoBehaviour {
    public Camera cam;
    public float maxSampleDistance = 5f;

    public GameObject target;

    private void Update() {
        if (Input.GetMouseButtonDown(0))
            TryGetNavMeshPoint();
    }

    public bool TryGetNavMeshPoint() {
        Vector3 point = Vector3.zero;
        if (cam == null) cam = Camera.main;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity)) {
            if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, maxSampleDistance, NavMesh.AllAreas)) {
                point = navHit.position;
                target.transform.position = point;
                SendFetch();
                return true;
            }
        }
        return false;
    }

    private void SendFetch() {
        AgentAI[] agents = Object.FindObjectsByType<AgentAI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var agent in agents) {
            agent.fetched = false;
        }
    }
}