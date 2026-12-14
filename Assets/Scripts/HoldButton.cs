using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public UnityEvent OnPressDown;
    public UnityEvent OnRelease;

    public void OnPointerDown(PointerEventData data)
    {
        OnPressDown.Invoke();
    }
    public void OnPointerUp(PointerEventData data)
    {
        OnRelease.Invoke();
    }
}
