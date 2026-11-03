using System;
using UnityEngine;
[Serializable]
public class EnemyState
{
    public EnemyController host;
    public EnemyState(EnemyController host)
    {
        this.host = host;
    }
    public virtual void OnApply() { }
    public virtual void OnRemove() { }
    public virtual void Process() { }
}
