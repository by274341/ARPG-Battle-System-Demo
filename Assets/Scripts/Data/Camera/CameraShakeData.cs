using UnityEngine;

[CreateAssetMenu(menuName = "Data/Camera/CameraShake")]
public class CameraShakeData : ScriptableObject
{
    [Header("Impulse Source Settings")]
    public float ImpactTime = 0.2f;
    public float ImpactForce = 1f;
    public Vector3 DefaultVelocity = new Vector3(0f, -1f, 0f);
    public AnimationCurve ImpulseCurve;

    [Header("Impulse Listener Settings")]
    public float ListenerAmplitude = 1f;
    public float ListenerFrequency = 1f;
    public float ListenerDuration = 1f;
}
