using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TestKeyListener : MonoBehaviour
{
    [SerializeField] private TestKeyContext[] _testKeyContexts;
    private Action<InputAction.CallbackContext>[] _handlers;

    private void OnEnable()
    {
        CreateHandlers();
        ActiveInputActions();
        BindInputActions();
    }

    private void OnDisable()
    {
        DeactiveInputActions();
        UnbindInputActions();
    }

    private void CreateHandlers()
    {
        _handlers = new Action<InputAction.CallbackContext>[_testKeyContexts.Length];

        for(int i = 0; i < _testKeyContexts.Length; i++)
        {
            UnityEvent response = _testKeyContexts[i].Response;
            _handlers[i] = (context) => response?.Invoke();
        }
    }

    private void ActiveInputActions()
    {
        foreach(TestKeyContext context in _testKeyContexts)
        {
            context.ActionReference.action.Enable();
        }
    }

    private void DeactiveInputActions()
    {
        foreach (TestKeyContext context in _testKeyContexts)
        {
            context.ActionReference.action.Disable();
        }
    }

    private void BindInputActions()
    {
        for (int i = 0; i < _testKeyContexts.Length; i++)
        {
            _testKeyContexts[i].ActionReference.action.performed += _handlers[i];
        }
    }

    private void UnbindInputActions()
    {
        for (int i = 0; i < _testKeyContexts.Length; i++)
        {
            _testKeyContexts[i].ActionReference.action.performed -= _handlers[i];
        }
    }
}
