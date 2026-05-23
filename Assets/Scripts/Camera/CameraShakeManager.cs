using Cinemachine;
using System.Collections;
using UnityEngine;

public class CameraShakeManager : SinglemonoBase<CameraShakeManager>
{
    [SerializeField] private float globalShakeForce = 0.5f;
    [SerializeField] private CinemachineImpulseListener ImpulseListener;

    private CinemachineImpulseDefinition impulseDefinition;

    protected override void Awake()
    {
        base.Awake();
    }

    public void CameraShake(CinemachineImpulseSource impulseSource)
    {
        impulseSource.GenerateImpulse(globalShakeForce);
    }

    public void UpdateScreenShakeFromShakeData(CameraShakeData cameraShakeData, CinemachineImpulseSource impulseSource)
    {
        InitScreenShakeSettings(cameraShakeData, impulseSource);

        impulseSource.GenerateImpulse(cameraShakeData.ImpactForce);
    }

    private void InitScreenShakeSettings(CameraShakeData cameraShakeData, CinemachineImpulseSource impulseSource)
    {
        impulseDefinition = impulseSource.m_ImpulseDefinition;

        //根据数据更新Impulse Source Settings
        impulseDefinition.m_ImpulseDuration = cameraShakeData.ImpactTime;
        impulseSource.m_DefaultVelocity = cameraShakeData.DefaultVelocity;
        impulseDefinition.m_CustomImpulseShape = cameraShakeData.ImpulseCurve;
        //根据数据更新Impulse Listener Settings
        ImpulseListener.m_ReactionSettings.m_FrequencyGain = cameraShakeData.ListenerFrequency;
        ImpulseListener.m_ReactionSettings.m_AmplitudeGain = cameraShakeData.ListenerAmplitude;
        ImpulseListener.m_ReactionSettings.m_Duration = cameraShakeData.ListenerDuration;
    }
}
