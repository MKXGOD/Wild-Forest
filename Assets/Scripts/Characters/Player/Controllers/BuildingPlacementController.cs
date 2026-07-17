using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingPlacementController
{
    private const float PlacementOffsetDistance = 1f;
    private const float PreviewAlpha = 0.5f;

    private readonly Transform _playerTransform;
    private readonly Func<Vector2> _getFacingDirection;

    private GameObject _previewInstance;
    private GameObject _buildingPrefab;
    private ItemData _item;
    private Inventory _inventory;

    public bool IsPlacing { get; private set; }

    public BuildingPlacementController(Transform playerTransform, Func<Vector2> getFacingDirection)
    {
        _playerTransform = playerTransform;
        _getFacingDirection = getFacingDirection;
    }

    public void StartPlacement(GameObject buildingPrefab, ItemData item, Inventory inventory)
    {
        if (IsPlacing)
            CancelPlacement();

        _buildingPrefab = buildingPrefab;
        _item = item;
        _inventory = inventory;

        _previewInstance = UnityEngine.Object.Instantiate(buildingPrefab, GetPlacementPosition(), Quaternion.identity);
        PreparePreview(_previewInstance);

        IsPlacing = true;
    }

    public void Tick()
    {
        if (!IsPlacing)
            return;

        _previewInstance.transform.position = GetPlacementPosition();

        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                ConfirmPlacement();
                return;
            }

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                CancelPlacement();
                return;
            }
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CancelPlacement();
        }
    }

    public void CancelPlacement()
    {
        if (!IsPlacing)
            return;

        UnityEngine.Object.Destroy(_previewInstance);
        Clear();
    }

    private void ConfirmPlacement()
    {
        Vector3 position = _previewInstance.transform.position;

        UnityEngine.Object.Destroy(_previewInstance);
        UnityEngine.Object.Instantiate(_buildingPrefab, position, Quaternion.identity);

        _inventory.RemoveItem(_item, 1);

        Clear();
    }

    private void Clear()
    {
        _previewInstance = null;
        _buildingPrefab = null;
        _item = null;
        _inventory = null;
        IsPlacing = false;
    }

    private Vector3 GetPlacementPosition()
    {
        Vector2 facing = _getFacingDirection();

        if (facing.sqrMagnitude < 0.01f)
            facing = Vector2.down;

        return _playerTransform.position + (Vector3)(facing.normalized * PlacementOffsetDistance);
    }

    private void PreparePreview(GameObject preview)
    {
        foreach (var collider in preview.GetComponentsInChildren<Collider2D>())
        {
            collider.enabled = false;
        }

        foreach (var behaviour in preview.GetComponentsInChildren<MonoBehaviour>())
        {
            behaviour.enabled = false;
        }

        foreach (var spriteRenderer in preview.GetComponentsInChildren<SpriteRenderer>())
        {
            var color = spriteRenderer.color;
            color.a = PreviewAlpha;
            spriteRenderer.color = color;
        }
    }
}
