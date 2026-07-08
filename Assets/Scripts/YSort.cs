using UnityEngine;

public class YSort : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _renderer;

    private int lastOrder;

    private void LateUpdate()
    {
        int order = Mathf.RoundToInt(-transform.position.y * 100);

        if (order != lastOrder)
        {
            _renderer.sortingOrder = order;
            lastOrder = order;
        }
    }
}
