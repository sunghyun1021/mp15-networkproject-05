using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractableDetection : MonoBehaviour
{
    [SerializeField] private LayerMask _interactableLayerMask;
    private List<Transform> _detectedInteractables = new();

    public List<Transform> DetectedInteractables => _detectedInteractables;

    private void OnTriggerEnter(Collider other)
    {
        if (_interactableLayerMask.Contains(other))
        {
            _detectedInteractables.Add(other.transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (_interactableLayerMask.Contains(other))
        {
            _detectedInteractables.Remove(other.transform);
        }
    }
}
