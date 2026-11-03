using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;
public class GUIClickController : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    public UnityEvent onLeftReleased = new UnityEvent();
    public UnityEvent onLeftPressed = new UnityEvent();
    public UnityEvent onRightReleased = new UnityEvent();
    public UnityEvent onRightPressed = new UnityEvent();
    public UnityEvent onMiddle = new UnityEvent();
    public UnityEvent onEnter = new UnityEvent();
    public UnityEvent onLeave = new UnityEvent();
    public bool mouseOn = false;
    public void OnPointerExit(PointerEventData eventData)
    {
        mouseOn = false;
        onLeave.Invoke();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseOn = true;
        onEnter.Invoke();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            onLeftReleased.Invoke();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            onRightReleased.Invoke();
        }
        else if (eventData.button == PointerEventData.InputButton.Middle)
        {
            onMiddle.Invoke();
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            onLeftPressed.Invoke();
        }
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            onRightPressed.Invoke();
        }
    }
}