using UnityEngine;
using UnityEngine.EventSystems;

public class MobileControlButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Control { Accelerate, Brake, SteerLeft, SteerRight, Handbrake }
    public Control control;
    public AutoController vehicle;
    public float steeringValue = 1f;

    public void OnPointerDown(PointerEventData eventData) => Apply(true);
    public void OnPointerUp(PointerEventData eventData) => Apply(false);

    void OnDisable() => Apply(false);

    void Apply(bool pressed)
    {
        if (!vehicle) return;
        switch (control)
        {
            case Control.Accelerate: vehicle.SetThrottle(pressed ? 1f : 0f); break;
            case Control.Brake: vehicle.SetBrake(pressed ? 1f : 0f); break;
            case Control.SteerLeft: vehicle.SetSteering(pressed ? -steeringValue : 0f); break;
            case Control.SteerRight: vehicle.SetSteering(pressed ? steeringValue : 0f); break;
            case Control.Handbrake: vehicle.SetHandbrake(pressed); break;
        }
    }
}
