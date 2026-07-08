using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private InputActionReference _interactActionReference;
    private readonly List<IInteractable> _nearbyInteractables = new();

    private void OnEnable()
    {
        _interactActionReference.action.Enable();
    }

    private void OnDisable()
    {
        _interactActionReference.action.Disable();
    }

    private void Update()
    {
        if (_interactActionReference.action.triggered)
        {
            Debug.Log("Interact action triggered");
            InteractWithClosest();
        }
    }

    private void InteractWithClosest()
    {
        _nearbyInteractables.RemoveAll(i => i == null);

        IInteractable closest = GetClosestInteractable();

        closest?.Interact();
    }

    private IInteractable GetClosestInteractable()
    {
        if (_nearbyInteractables.Count == 0)
            return null;

        IInteractable closest = null;
        float closestDistance = float.MaxValue;

        foreach (var interactable in _nearbyInteractables)
        {
            MonoBehaviour interactableMono = interactable as MonoBehaviour;

            if (interactableMono == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                interactableMono.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = interactable;
            }
        }

        return closest;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IInteractable>(out var interactable))
        {
            _nearbyInteractables.Add(interactable);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<IInteractable>(out var interactable))
        {
            _nearbyInteractables.Remove(interactable);
        }
    }
}
