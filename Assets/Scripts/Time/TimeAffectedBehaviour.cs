using UnityEngine;

public class TimeAffectedBehaviour : MonoBehaviour
{
    private GameObject _cachedGameObject;

    public float TimeDeltaTime => GameTimerManager.Instance.GetEffectiveTimeScale(this.gameObject) * Time.unscaledDeltaTime;

    public float TimeFixedDeltaTime => GameTimerManager.Instance.GetEffectiveTimeScale(this.gameObject) * Time.fixedUnscaledDeltaTime;

    protected virtual void Awake()
    {
        // 缓存GameObject引用
        _cachedGameObject = gameObject;
    }

    protected virtual void OnDestroy()
    {
        // 确保管理器实例存在且GameObject引用有效
        if (GameTimerManager.Instance != null && _cachedGameObject != null)
        {
            GameTimerManager.Instance.RemoveObjectTimeScale(_cachedGameObject);
        }
    }
}
