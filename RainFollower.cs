using UnityEngine;

public class RainFollower : MonoBehaviour
{
    public Transform followTarget;
    public ParticleSystem rain;
    [Range(0f, 1f)] public float intensity = 0.65f;
    public float heightAbovePlayer = 12f;
    public float followLerp = 12f;

    void Start()
    {
        if (rain && !rain.isPlaying) rain.Play();
        SetIntensity(intensity);
    }

    void LateUpdate()
    {
        if (followTarget)
        {
            Vector3 target = followTarget.position + Vector3.up * heightAbovePlayer;
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * followLerp);
        }
    }

    public void SetIntensity(float value)
    {
        intensity = Mathf.Clamp01(value);
        if (!rain) return;
        var emission = rain.emission;
        emission.rateOverTime = Mathf.Lerp(0f, 1800f, intensity);
    }
}
