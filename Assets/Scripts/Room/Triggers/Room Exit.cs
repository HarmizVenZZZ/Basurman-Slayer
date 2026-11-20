using UnityEngine;
using UnityEngine.Events;

public class RoomExit : MonoBehaviour,IAreaTriggered
{
    public UnityEvent onExit = new UnityEvent();
    public AreaTrigger areaTrigger;
    public float timeMax = 0.5f;
    public float time = 0;
    public bool playerIsInside = false;
    public bool exit = false;
    void Start()
    {
        areaTrigger.trigger = this;
    }
    void Update()
    {
        ProcessTime();
    }
    void ProcessTime()
    {
        UI.TransitionController.SetAlpha(time / timeMax);
        if (!playerIsInside)
        {
            time = 0;
            return;
        }
        time = Mathf.Min(time + Time.deltaTime, timeMax);
        if (time >= timeMax)
        {
            exit = true;
            onExit.Invoke();
        }
    }
    public void OnAreaTriggerEnter(IPhysUnit unit)
    { 
        if (unit is PlayerController) playerIsInside = true;
    }
    public void OnAreaTriggerExit(IPhysUnit unit)
    {
        if (unit is PlayerController) playerIsInside = false;
    }
}
