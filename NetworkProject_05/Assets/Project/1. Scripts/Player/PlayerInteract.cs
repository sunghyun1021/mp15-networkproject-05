using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : NetworkBehaviour, IInteractor
{
    [SerializeField] private InputActionReference _interactAction;
    [SerializeField] private InputActionReference _releaseAction;
    [SerializeField] private PlayerInteractableDetection _detection;
    private IInteractable _hoveredInteractable;
    private bool _isInteracting;

    public ulong ClientId => OwnerClientId;

    public override void OnNetworkSpawn() => BindInputActions();
    private void Update() => FindClosestInteractable();
    public override void OnNetworkDespawn() => UnbindInputActions();

    public void Interact()
    {
        _hoveredInteractable?.Interact(this);
    }

    public void Release()
    {
        _hoveredInteractable?.Release(this);
    }

    private void FindClosestInteractable()
    {
        if (!IsOwner || _isInteracting) return;

        float minDistance = float.MaxValue;
        Transform closestTransform = null;
        foreach (Transform transform in _detection.DetectedInteractables)
        {
            float distance = Vector3.SqrMagnitude(base.transform.position - transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestTransform = transform;
            }
        }

        IInteractable closestInteractable = closestTransform?.GetComponent<IInteractable>();

        if (_hoveredInteractable == closestInteractable) return;

        _hoveredInteractable?.OnHoverFinished(this);
        _hoveredInteractable = closestInteractable;
        _hoveredInteractable?.OnHoverStarted(this);
    }

    private void HandleInteractAction(InputAction.CallbackContext context)
    {
        if (_hoveredInteractable == null) return;
        _isInteracting = true;
        InputActionManager.Instance.ActivateUIInputAction();
        Interact();
    }

    private void HandleReleaseAction(InputAction.CallbackContext context)
    {
        if (_hoveredInteractable == null) return;
        _isInteracting = false;
        InputActionManager.Instance.ActivatePlayerInputAction();
        Release();
    }

    private void BindInputActions()
    {
        if (!IsOwner) return;
        _interactAction.action.performed += HandleInteractAction;
        _releaseAction.action.performed += HandleReleaseAction;
    }

    private void UnbindInputActions()
    {
        if (!IsOwner) return;
        _interactAction.action.performed -= HandleInteractAction;
        _releaseAction.action.performed -= HandleReleaseAction;
    }
}
