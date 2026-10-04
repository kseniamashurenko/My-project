using System;
using UnityEngine;

public class EventBus 
{
    public event Action<Vector2> OnMovePressed;
    public event Action OnSpacePressed;
    public  event Action OnLeftMouseButtonPressed;
    public  event Action<bool> OnShiftPressed;
    public  event Action OnFPressed;
    public  event Action<bool> OnLeftMouseButtonPressedDown;
    
    public  event Action<Vector2> OnLookPressed;
    public void TriggerMove(Vector2 data)
    {
        OnMovePressed?.Invoke(data);
    }
    public void TriggerSpace()
    {
        OnSpacePressed?.Invoke();
    }

    public void TriggerShif(bool isPressed)
    {
        OnShiftPressed?.Invoke(isPressed);
    }
    public void TriggerF()
    {
        OnFPressed?.Invoke();
    }
    public void TriggerLeftMouseButton()
    {
        OnLeftMouseButtonPressed?.Invoke();
    }
    public void TriggerLook(Vector2 data)
    {
        OnLookPressed?.Invoke(data);
    }


}
