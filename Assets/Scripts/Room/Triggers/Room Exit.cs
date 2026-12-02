using UnityEngine;
using UnityEngine.Events;

public class RoomExit : MonoBehaviour,IAreaTriggered
{
    public static RoomExit lastExit;
    public static UnityEvent onExit = new UnityEvent();
    public string exitInfo = "";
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
        if (RoomController.Instance.roomActive.exitCondition.isOpen
            && !playerIsInside && time > 0)
        {
            time = 0;
            return;
        }
        time = Mathf.Min(time + Time.deltaTime, timeMax);
        if (time >= timeMax)
        {
            exit = true;
            lastExit = this;

            onExit.Invoke();
        }
    }
    public void OnAreaTriggerEnter(IPhysUnit unit)
    {
        if (unit is PlayerController)
        {
            playerIsInside = true;
            UI.TransitionController.SetMode(
                UI.TransitionController.Mode.TransitionStart,
                UI.TransitionController.Instance.time, 
                timeMax);
        }
    }
    public void OnAreaTriggerExit(IPhysUnit unit)
    {
        if (unit is PlayerController) playerIsInside = false;
        UI.TransitionController.SetMode(
            UI.TransitionController.Mode.TransitionEnd, 
            UI.TransitionController.Instance.time, 
            timeMax);
    }
}
