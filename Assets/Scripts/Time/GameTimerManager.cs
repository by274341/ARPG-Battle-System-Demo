using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTimerManager : SinglemonoBase<GameTimerManager>
{
    private float _globalTimeScale = 1f;
    private bool _isTimePaused = false;
    private bool _isInPerfectAvoid = false;

    private Dictionary<Object, float> _timeScaledObjects = new();

    // 标记是否是场景中的实例还是DontDestroyOnLoad的实例
    private bool _isPersistentInstance = false;

    protected override void Awake()
    {
        base.Awake();

        // 标记当前实例是否为持久化实例
        _isPersistentInstance = true;
    }

    private void Start()
    {
        // 确保只在持久化实例上注册事件
        if (_isPersistentInstance)
        {
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
        }
    }

    private void OnActiveSceneChanged(Scene previousScene, Scene newScene)
    {
        // 当切换到新场景时，清理可能关联到旧场景的对象
        CleanupSceneObjects(previousScene);
    }

    private void CleanupSceneObjects(Scene scene)
    {
        if (_timeScaledObjects.Count == 0) return;

        // 创建要移除的对象列表，避免在迭代中修改字典
        List<Object> objectsToRemove = new List<Object>();

        foreach (var obj in _timeScaledObjects.Keys)
        {
            // 检查对象是否属于已卸载的场景
            if (obj is GameObject go && go.scene == scene)
            {
                objectsToRemove.Add(obj);
            }
        }

        // 移除属于已卸载场景的对象
        foreach (var obj in objectsToRemove)
        {
            _timeScaledObjects.Remove(obj);
        }
    }

    private void OnSceneUnloaded(Scene scene)
    {
        // 清理场景相关数据
        ResetTimeScale();
        CleanupSceneObjects(scene);
        StopAllCoroutines();
    }

    private void OnDestroy()
    {
        // 确保事件被正确注销
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;

        _timeScaledObjects.Clear();
        StopAllCoroutines();
    }

    private void ResetTimeScale()
    {
        _globalTimeScale = 1f;
        _isTimePaused = false;
        _isInPerfectAvoid = false;
    }

    public float GetEffectiveTimeScale(Object target)
    {
        if(_timeScaledObjects.TryGetValue(target, out float timeScale))
        {
            return _globalTimeScale * timeScale;
        }

        return _globalTimeScale;
    }

    public void SetGlobalTimeScale(float timeScale)
    {
        _globalTimeScale = Mathf.Clamp(timeScale, 0.001f, 1f);

    }

    public void SetObjectTimeScale(Object target, float timeScale)
    {
        timeScale = Mathf.Clamp(timeScale, 0f, 1000f);

        if(_timeScaledObjects.ContainsKey(target))
        {
            _timeScaledObjects[target] = timeScale;
        }
        else
        {
            _timeScaledObjects.Add(target, timeScale);
        }
    }

    public void RemoveObjectTimeScale(Object target)
    {
        if(_timeScaledObjects.ContainsKey(target))
        {
            _timeScaledObjects.Remove(target);
        }
    }

    public void TriggerPerfectAvoid(float perfectAvoidTimeScale)
    {
        if (_isTimePaused) return;

        _isInPerfectAvoid = true;

        SetGlobalTimeScale(perfectAvoidTimeScale);
    }

    public void EndPerfectAvoid()
    {
        _isInPerfectAvoid = false;

        SetGlobalTimeScale(1f);
    }

    public void TriggerPerfectAvoidForDuration(float perfectAvoidTimeScale, float duration)
    {
        TriggerPerfectAvoid(perfectAvoidTimeScale);
        StartCoroutine(EndPerfectAvoidAfterDelay(duration));
    }

    private IEnumerator EndPerfectAvoidAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        EndPerfectAvoid();
    }

    public void PauseTime()
    {
        if(_isInPerfectAvoid)
        {
            _isInPerfectAvoid = false;
        }

        _isTimePaused = true;

        SetGlobalTimeScale(0f);
    }

    public void ResumeTime()
    {
        _isTimePaused = false;

        SetGlobalTimeScale(1f);
    }

    public void StopTimeForDuration(float duration)
    {
        PauseTime();
        StartCoroutine(ResumeTimeAfterDelay(duration));
    }

    private IEnumerator ResumeTimeAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        ResumeTime();
    }

    public void PartialTimeStop(float duration, List<Object> unaffectedObjects)
    {
        PauseTime();

        foreach (var obj in unaffectedObjects)
        {
            SetObjectTimeScale(obj, 1f / _globalTimeScale);
        }

        StartCoroutine(EndPartialTimeStopAfterDelay(duration, unaffectedObjects));
    }

    private IEnumerator EndPartialTimeStopAfterDelay(float delay, List<Object> affectedObjects)
    {
        yield return new WaitForSecondsRealtime(delay);

        ResumeTime();
        foreach(var obj in affectedObjects)
        {
            RemoveObjectTimeScale(obj);
        }
    }
}
