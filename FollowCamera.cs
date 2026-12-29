using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 localOffset = new Vector3(0f, 3.4f, -6.5f);
    public float positionSharpness = 7f;
    public float rotationSharpness = 8f;
    public float lookAhead = 3f;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.TransformPoint(localOffset);
        float posT = 1f - Mathf.Exp(-positionSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, posT);

        Vector3 lookPoint = target.position + target.forward * lookAhead + Vector3.up * 1.2f;
        Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position);
        float rotT = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotT);
    }
}
