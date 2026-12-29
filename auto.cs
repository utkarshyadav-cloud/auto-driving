using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AutoController : MonoBehaviour
{
    [Header("Wheel colliders")]
    public WheelCollider frontLeft, frontRight, rearLeft, rearRight;
    [Header("Wheel meshes")]
    public Transform frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;

    [Header("Vehicle tuning")]
    public float motorTorque = 950f;
    public float maxForwardSpeedKph = 65f;
    public float maxReverseSpeedKph = 18f;
    public float steeringAtLowSpeed = 28f;
    public float steeringAtHighSpeed = 12f;
    public float serviceBrakeTorque = 1800f;
    public float handbrakeTorque = 2800f;
    public float downforce = 35f;

    [Header("Stability")]
    public float centreOfMassYOffset = -0.45f;
    public float antiRoll = 4500f;

    Rigidbody body;
    float steerInput, throttleInput, brakeInput;
    bool handbrake;

    public float SpeedKph => body ? body.linearVelocity.magnitude * 3.6f : 0f;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 720f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.centerOfMass += Vector3.up * centreOfMassYOffset;
    }

    // Connect these methods to mobile UI pointer-down/up events.
    public void SetSteering(float value) => steerInput = Mathf.Clamp(value, -1f, 1f);
    public void SetThrottle(float value) => throttleInput = Mathf.Clamp01(value);
    public void SetBrake(float value) => brakeInput = Mathf.Clamp01(value);
    public void SetHandbrake(bool value) => handbrake = value;

    void FixedUpdate()
    {
        float speed = SpeedKph;
        float steerLimit = Mathf.Lerp(steeringAtLowSpeed, steeringAtHighSpeed,
            Mathf.InverseLerp(0f, maxForwardSpeedKph, speed));
        float steer = steerInput * steerLimit;

        if (frontLeft) frontLeft.steerAngle = steer;
        if (frontRight) frontRight.steerAngle = steer;

        float signedForwardSpeed = Vector3.Dot(body.linearVelocity, transform.forward) * 3.6f;
        float torque = 0f;

        if (throttleInput > 0.01f && signedForwardSpeed < maxForwardSpeedKph)
            torque = throttleInput * motorTorque;
        else if (throttleInput < 0f && signedForwardSpeed > -maxReverseSpeedKph)
            torque = throttleInput * motorTorque * 0.55f;

        if (rearLeft) rearLeft.motorTorque = torque;
        if (rearRight) rearRight.motorTorque = torque;

        float brake = brakeInput * serviceBrakeTorque;
        if (handbrake) brake = handbrakeTorque;

        ApplyBrake(frontLeft, brake);
        ApplyBrake(frontRight, brake);
        ApplyBrake(rearLeft, brake);
        ApplyBrake(rearRight, brake);

        body.AddForce(-transform.up * downforce * body.linearVelocity.magnitude,
            ForceMode.Force);

        ApplyAntiRoll(frontLeft, frontRight);
        ApplyAntiRoll(rearLeft, rearRight);
    }

    static void ApplyBrake(WheelCollider wheel, float value)
    {
        if (wheel) wheel.brakeTorque = value;
    }

    void ApplyAntiRoll(WheelCollider left, WheelCollider right)
    {
        if (!left || !right) return;
        WheelHit hit;
        float travelL = 1f, travelR = 1f;
        bool groundedL = left.GetGroundHit(out hit);
        if (groundedL)
            travelL = (-left.transform.InverseTransformPoint(hit.point).y - left.radius) /
                      left.suspensionDistance;
        bool groundedR = right.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-right.transform.InverseTransformPoint(hit.point).y - right.radius) /
                      right.suspensionDistance;

        float force = (travelL - travelR) * antiRoll;
        if (groundedL) body.AddForceAtPosition(left.transform.up * -force, left.transform.position);
        if (groundedR) body.AddForceAtPosition(right.transform.up * force, right.transform.position);
    }

    void LateUpdate()
    {
        UpdateWheel(frontLeft, frontLeftMesh);
        UpdateWheel(frontRight, frontRightMesh);
        UpdateWheel(rearLeft, rearLeftMesh);
        UpdateWheel(rearRight, rearRightMesh);
    }

    static void UpdateWheel(WheelCollider wheel, Transform visual)
    {
        if (!wheel || !visual) return;
        wheel.GetWorldPose(out Vector3 pos, out Quaternion rot);
        visual.SetPositionAndRotation(pos, rot);
    }
}
