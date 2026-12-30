using UnityEngine;
using UnityEngine.InputSystem;

public class InputActionManager : SingletonBehaviour<InputActionManager>
{
    [SerializeField] private InputActionAsset _playerInputAction;
    private InputActionMap _playerActionMap;
    private InputActionMap _uiActionMap;
    private InputActionMap _currentActionMap;


    private void Awake()
    {
        SetSingleton();
        CacheComponents();
    }

    /// <summary>
    /// 플레이어 Input 활성화
    /// </summary>
    public void ActivatePlayerInputAction()
    {
        _currentActionMap?.Disable();
        _playerActionMap.Enable();
        _currentActionMap = _playerActionMap;
        Cursor.visible = false;
    }

    /// <summary>
    /// UI Input 활성화
    /// </summary>
    public void ActivateUIInputAction()
    {
        _currentActionMap?.Disable();
        _uiActionMap.Enable();
        _currentActionMap = _uiActionMap;
        Cursor.visible = true;
    }

    /// <summary>
    /// 현재 Input 비활성화
    /// </summary>
    public void DeactivateCurrentInputAction()
    {
        _currentActionMap?.Disable();
        Cursor.visible = true;
    }

    private void CacheComponents()
    {
        _playerActionMap = _playerInputAction.FindActionMap("Player");
        _uiActionMap = _playerInputAction.FindActionMap("UI");
    }
}
