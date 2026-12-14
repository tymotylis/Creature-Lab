using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VelocityBasedEngager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public float MovementToDecide;


    //DecidingOnDragout means that it's deciding whether it should scroll or dragout, DecidingOnButton is analogous
    private enum Decision { Idle, DecidingOnDragout, DecidingOnButton, Scroll, Button, Dragout }
    private Decision decision = Decision.Idle;
    private Vector2 mousePos;
    private Button button;
    PartDragout dragout;
    ScrollRect scroll;

    public void OnPointerDown(PointerEventData eventData)
    {
        List<RaycastResult> elems = RaycastMouse();

        button = null;
        dragout = null;
        scroll = null;

        foreach (var elem in elems)
        {
            Button _button = elem.gameObject.GetComponent<Button>();
            PartDragout _dragout = elem.gameObject.GetComponent<PartDragout>();
            ScrollRect _scroll = elem.gameObject.GetComponent<ScrollRect>();

            if (_button != null && _button.interactable) button = _button;
            if (_dragout != null && _dragout.PayWall == null) dragout = _dragout;
            if (_scroll != null) scroll = _scroll;
        }

        decision = Decision.Idle;
        if (scroll == null)
        {
            if (button != null)
            {
                decision = Decision.Button;
                //button.OnPointerDown(eventData);
            }
            else if (dragout != null)
            {
                decision = Decision.Dragout;
                dragout.OnPointerDown(eventData);
            }
        }
        else if (button != null)
        {
            decision = Decision.DecidingOnButton;
            scroll.OnBeginDrag(eventData);
        }
        else if (dragout != null)
        {
            decision = Decision.DecidingOnDragout;
            scroll.OnBeginDrag(eventData);
        }
        else
        {
            decision = Decision.Scroll;
            scroll.OnBeginDrag(eventData);
        }
        mousePos = Input.mousePosition;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (decision == Decision.Button)
        {
            button.OnPointerClick(eventData);
        }
        if (decision == Decision.Dragout) dragout.OnPointerUp(eventData);
        if (decision == Decision.Scroll) scroll.OnEndDrag(eventData);
        if (decision == Decision.DecidingOnButton)
        {
            scroll.OnEndDrag(eventData);
            button.OnPointerClick(eventData);
        }
        if (decision == Decision.DecidingOnDragout) scroll.OnEndDrag(eventData);


        decision = Decision.Idle;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (decision == Decision.Scroll || decision == Decision.DecidingOnButton || decision == Decision.DecidingOnDragout)
        {
            scroll.OnDrag(eventData);
        }

        if ((decision == Decision.DecidingOnDragout || decision == Decision.DecidingOnButton) && Vector2.Distance(Input.mousePosition, mousePos) >= MovementToDecide)
        {
            if (decision == Decision.DecidingOnButton)
            {
                decision = Decision.Scroll;
            }
            else if (decision == Decision.DecidingOnDragout)
            {
                float horizontalDistance = Mathf.Abs(Input.mousePosition.x - mousePos.x);
                float verticalDistance = Mathf.Abs(Input.mousePosition.y - mousePos.y);

                if (horizontalDistance <= verticalDistance)
                {
                    decision = Decision.Scroll;
                }
                else
                {
                    decision = Decision.Dragout;
                    scroll.OnEndDrag(eventData);
                    dragout.OnPointerDown(eventData);
                }
            }
        }
    }

    private List<RaycastResult> RaycastMouse()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            pointerId = -1,
        };

        pointerData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        return results;
    }

    
}
