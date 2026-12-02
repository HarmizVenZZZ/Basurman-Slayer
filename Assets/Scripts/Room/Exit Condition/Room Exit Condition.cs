using UnityEngine;
using UnityEngine.Events;

public class RoomExitCondition : MonoBehaviour
{
    public Room room;
    public bool isOpen = false;
    public readonly UnityEvent onOpen = new UnityEvent();
    public virtual void Init() { }
    public virtual void Stop() { }
    public void Open()
    {
        isOpen = true;
        onOpen.Invoke();
    }
    public void Close()
    {
        isOpen = false;

    }
}
