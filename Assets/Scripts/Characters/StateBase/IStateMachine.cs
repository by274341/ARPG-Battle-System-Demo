using System;
using System.Collections.Generic;
using UnityEngine;

public interface IStateMachineOwner { }
public class IStateMachine
{
    private IStateMachineOwner owner;
    private IStateBase currentState;
    private Dictionary<Type, IStateBase> stateDic = new Dictionary<Type, IStateBase>();
    public bool HasState { get => currentState != null; }
    public Type CurrentStateType { get => currentState.GetType(); }

    public void Init(IStateMachineOwner owner)
    {
        this.owner = owner;
    }

    public void ChangeState<T>() where T : IStateBase,new()
    {
        if(HasState && CurrentStateType == typeof(T))
        {
            return;
        }

        if(HasState)
        {
            currentState.Exit();
            MonoManager.Instance.RemoveUpdateListener(currentState.Update);
            MonoManager.Instance.RemoveFixedUpdateListener(currentState.FixedUpdate);
            MonoManager.Instance.RemoveLateUpdateListener(currentState.LateUpdate);
        }

        currentState = GetState<T>();
        currentState.Enter();
        MonoManager.Instance.AddUpdateListener(currentState.Update);
        MonoManager.Instance.AddFixedUpdateListener(currentState.FixedUpdate);
        MonoManager.Instance.AddLateUpdateListener(currentState.LateUpdate);
    }

    public void Stop()
    {
        currentState.Exit();
        MonoManager.Instance.RemoveUpdateListener(currentState.Update);
        MonoManager.Instance.RemoveFixedUpdateListener(currentState.FixedUpdate);
        MonoManager.Instance.RemoveLateUpdateListener(currentState.LateUpdate);
        currentState = null;

        foreach(var item in stateDic.Values)
        {
            item.UnInit();
        }

        stateDic.Clear();
    }

    private IStateBase GetState<T>() where T : IStateBase,new()
    {
        Type type = typeof(T);
        if(!stateDic.TryGetValue(type,out IStateBase state))
        {
            state = new T();
            state.Init(owner);
            stateDic.Add(type,state);
        }

        return state;
    }
}
