using UnityEngine;

public interface IAreaTriggered
{
    public void OnAreaTriggerEnter(IPhysUnit unit);
    public void OnAreaTriggerExit(IPhysUnit unit);
}