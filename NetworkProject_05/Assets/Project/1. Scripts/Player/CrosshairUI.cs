using UnityEngine;
using UnityEngine.InputSystem;

public class CrosshairUI : MonoBehaviour
{
    [SerializeField] private InputActionReference _mousePositionAction;
    [SerializeField] private RectTransform _crosshair;

    private void OnEnable() => BindInputActions();
    private void OnDisable() => UnbindInputActions();

    private void MoveCrosshair(Vector2 mousePosition)
    {
        _crosshair.transform.position = mousePosition;
    }

    private void HandleMousePositionAction(InputAction.CallbackContext context)
    {
        Vector2 mousePosition = context.ReadValue<Vector2>();
        MoveCrosshair(mousePosition);
    }

    private void BindInputActions()
    {
        _mousePositionAction.action.performed += HandleMousePositionAction;
    }

    private void UnbindInputActions()
    {
        _mousePositionAction.action.performed -= HandleMousePositionAction;
    }
}
