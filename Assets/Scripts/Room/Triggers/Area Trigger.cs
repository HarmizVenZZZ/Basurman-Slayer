using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    public PhysMaskArea physMask;
    public IAreaTriggered trigger;
    void Start()
    {
        physMask.onUnitEnter.AddListener(OnEnter);
        physMask.onUnitLeave.AddListener(OnExit);
    }
    void OnEnter(IPhysUnit unit)
    {
        trigger.OnAreaTriggerEnter(unit);
    }
    void OnExit(IPhysUnit unit)
    {
        trigger.OnAreaTriggerExit(unit);
    }
}
