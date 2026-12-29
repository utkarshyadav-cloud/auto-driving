using UnityEngine;

public class WaypointTraffic : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 9f;
    public float turnSpeed = 4f;
    public float reachDistance = 2f;
    int index;

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        Transform target = waypoints[index];
        if (!target) return;

        Vector3 flat = target.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude < reachDistance)
        {
            index = (index + 1) % waypoints.Length;
            return;
        }

        Quaternion desired = Quaternion.LookRotation(flat.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnSpeed * Time.deltaTime);
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
