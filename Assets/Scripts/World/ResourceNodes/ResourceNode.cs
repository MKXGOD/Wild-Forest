using UnityEngine;

public abstract class ResourceNode : MonoBehaviour, IInteractable
{
    [SerializeField] private Sprite[] _sprites;
    protected SpriteRenderer _spriteRenderer;

    [SerializeField] protected ItemPickup pickupPrefab;
    [SerializeField] protected ItemData dropItem;
    [SerializeField] protected int minDrop = 1;
    [SerializeField] protected int maxDrop = 3;

    [SerializeField] protected float minScale = 0.2f;
    [SerializeField] protected float maxScale = 0.4f;

    protected abstract void Harvest();
    private void Awake()
    {
        float scale = Random.Range(minScale, maxScale);
        transform.localScale = Vector3.one * scale;

        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_sprites.Length > 0)
        {
            _spriteRenderer.sprite =
                _sprites[Random.Range(0, _sprites.Length)];
        }
    }

    public void Interact()
    {
        Harvest();
    }

    protected void SpawnDrop()
    {
        ItemPickup pickup = Instantiate(
            pickupPrefab,
            transform.position,
            Quaternion.identity
        );

        pickup.gameObject.transform.SetParent(transform.parent);
        pickup.Initialize(dropItem, Random.Range(minDrop, maxDrop + 1));
    }
}
