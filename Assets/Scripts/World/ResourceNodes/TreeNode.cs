using UnityEngine;
public class TreeNode : ResourceNode
{
    [SerializeField] private Sprite _felledSprites;
    protected override void Harvest()
    {
        SpawnDrop();
        _spriteRenderer.sprite = _felledSprites;
    }
}
