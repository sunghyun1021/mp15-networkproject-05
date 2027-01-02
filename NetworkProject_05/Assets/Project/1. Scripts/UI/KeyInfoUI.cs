using UnityEngine;
using UnityEngine.InputSystem;

public class KeyInfoUI : MonoBehaviour
{
    [SerializeField] private InputActionReference _toggleKeyInfoAction;
    [SerializeField] private GameObject _keyInfoList;

    private void OnEnable() => BindInputActions();
    private void OnDisable() => UnbindInputActions();

    private void ToggleKeyInfo(InputAction.CallbackContext context)
    {
        if (_keyInfoList.activeSelf) _keyInfoList.SetActive(false);
        else _keyInfoList.SetActive(true);
    }

    private void BindInputActions()
    {
        _toggleKeyInfoAction.action.performed += ToggleKeyInfo;
    }

    private void UnbindInputActions()
    {
        _toggleKeyInfoAction.action.performed += ToggleKeyInfo;
    }
}
