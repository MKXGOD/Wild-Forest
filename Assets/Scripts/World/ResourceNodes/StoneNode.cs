public class StoneNode : ResourceNode
{
    protected override void Harvest()
    {
        SpawnDrop();
        Destroy(gameObject);
    }
}
