using UnityEngine;

public class Campfire : MonoBehaviour
{
    [SerializeField] private float fireLength = 10f; // в секундах
    [SerializeField] private float fireRadius = 1.4f;
    [SerializeField] private float heatPerSecond = 1f;

    private CircleCollider2D _collider;

    private void Start()
    {
        _collider = GetComponentInChildren<CircleCollider2D>();

        if (_collider == null)
        {
            Debug.LogError("CircleCollider2D not found in children of Campfire.");
            return;
        }

        _collider.radius = fireRadius;
    }

    private void Update()
    {
        fireLength -= Time.deltaTime;
        if (fireLength <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        var playerController = other.GetComponentInParent<PlayerController>();

        if (playerController != null)
        {
            playerController.AddHeat(heatPerSecond);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, fireRadius);
    }
}
