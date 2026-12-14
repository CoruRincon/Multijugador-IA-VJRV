using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [SerializeField]
    float speed;

    [SerializeField]
    float maxMovement;

    [SerializeField]
    bool horizontal;

    [SerializeField]
    LayerMask layermask;

    Vector3 position;

    [SerializeField]
    bool positiveMovement;

    float totalMovement;

    private void Start() {
        position = transform.position;
    }

    void Update() {
        if (totalMovement >= maxMovement) {
            positiveMovement = !positiveMovement;
            totalMovement = 0;
        }

        checkHit();

        switch (horizontal) {
            case true:
                if (positiveMovement) {
                    position = new Vector3(position.x, position.y, position.z += speed * Time.deltaTime);
                } else {
                    position = new Vector3(position.x, position.y, position.z += -speed * Time.deltaTime);
                }
                break;

            case false:
                if (positiveMovement) {
                    position = new Vector3(position.x, position.y += speed * Time.deltaTime, position.z);
                }
                else { 
                    position = new Vector3(position.x, position.y += -speed * Time.deltaTime, position.z);
                }
                break;
        }

        transform.position = position;

        totalMovement += speed * Time.deltaTime;
    }

    void checkHit() {
        RaycastHit hit;

        switch (horizontal) {
            case true:
                if (positiveMovement) {
                    Physics.Raycast(transform.position, transform.forward, out hit, layermask);
                }
                else {
                    Physics.Raycast(transform.position, -transform.forward, out hit, layermask);
                }
                break;

            case false:
                if (positiveMovement) {
                    Physics.Raycast(transform.position, transform.up, out hit, layermask);
                }
                else {
                    Physics.Raycast(transform.position, -transform.up, out hit, layermask);
                }
                break;
        }

        //Debug.Log(hit.collider);

        if (hit.collider != null && hit.distance <= transform.localScale.z) {
            positiveMovement = !positiveMovement;
            totalMovement = 0;
        }
    }
}
