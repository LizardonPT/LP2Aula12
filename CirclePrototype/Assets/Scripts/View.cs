using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class View : MonoBehaviour
{
    public event Action<Vector2> MouseClick;

    // Update is called once per frame
    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 clickRawPos = Mouse.current.position.ReadValue();
            Vector2 clickPos = Camera.main.ScreenToWorldPoint(clickRawPos);

            OnMouseClick(clickPos);
        }
    }

    protected virtual void OnMouseClick(Vector2 clickPos)
    {
        MouseClick?.Invoke(clickPos);
    }


}
