using UnityEngine;

public class EnemySpawnZone : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;

    public Vector3 GetRandomSpawnPoint()
    {
        int index = Random.Range(0, spawnPoints.Length);

        return spawnPoints[index].position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        foreach (var point in spawnPoints)
        {
            Gizmos.DrawSphere(point.position, 0.2f);
        }
    }
}