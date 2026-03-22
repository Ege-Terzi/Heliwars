using UnityEngine;
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool IsHeld { get; private set; } // True while the button is currently being pressed/held

    public void OnPointerDown(PointerEventData eventData) => IsHeld = true; // Set held state when pointer/touch presses down
    public void OnPointerUp(PointerEventData eventData) => IsHeld = false;  // Clear held state when pointer/touch is released
}