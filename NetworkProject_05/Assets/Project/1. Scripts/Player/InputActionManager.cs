using UnityEngine;
using UnityEngine.InputSystem;

public class InputActionManager : SingletonBehaviour<InputActionManager>
{
    [SerializeField] private InputActionAsset _playerInputAction;
    private InputActionMap _playerActionMap;

    private void Awake() => CacheComponents();

    /// <summary>
    /// 플레이어 Input 활성화
    /// </summary>
    public void ActivatePlayerInputActions()
    {
        _playerActionMap.Enable();
        Cursor.visible = false;
    }

    /// <summary>
    /// 플레이어 Input 비활성화
    /// </summary>
    public void DeactivatePlayerInputActions()
    {
        _playerActionMap.Disable();
        Cursor.visible = true;
    }

    private void CacheComponents()
    {
        _playerActionMap = _playerInputAction.FindActionMap("Player");
    }
}
