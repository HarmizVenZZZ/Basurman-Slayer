using UnityEngine;
using UnityEngine.Events;

public class AnimationEventCollector : MonoBehaviour
{
    public UnityEvent onAttackStart = new UnityEvent();
    public UnityEvent onAttackHit = new UnityEvent();
    public UnityEvent onAttackRelax = new UnityEvent();
    public UnityEvent onFootstep = new UnityEvent();

    public void OnAttackStartEvent()
    {
        onAttackStart.Invoke();
    }
    public void OnAttackHitEvent()
    {
        onAttackHit.Invoke();
    }
    public void OnAttackRelaxEvent()
    {
        onAttackRelax.Invoke();
    }
    public void OnFootStep()
    {
        onFootstep.Invoke();
    }
}
