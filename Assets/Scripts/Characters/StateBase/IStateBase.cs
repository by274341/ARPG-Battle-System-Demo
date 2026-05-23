using UnityEngine;
using System;

public abstract class IStateBase
{
    public virtual void Init(IStateMachineOwner owner) { }

    public virtual void UnInit() { }

    public virtual void Enter() { }

    public virtual void Update() { }

    public virtual void FixedUpdate() { }
    
    public virtual void LateUpdate() { }

    public virtual void Exit() { }
}
