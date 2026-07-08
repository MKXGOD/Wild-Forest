using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnerManager : MonoBehaviour
{
    [SerializeField] private EnemyController enemyPrefab;
    [SerializeField] private EnemySpawnZone[] zones;
    

    [SerializeField] private int enemyCount = 5;

    private World world;
    private Transform target;

    private List<EnemyController> enemies = new();

    public void Init(World world, Transform target)
    {
        this.world = world;
        this.target = target;

        world.StateMachine.OnDayPartChanged += OnDayPartChanged;
    }

    private void OnDestroy()
    {
        world.StateMachine.OnDayPartChanged -= OnDayPartChanged;
    }


    private void OnDayPartChanged(DayPart part)
    {
        switch(part)
        {
            case DayPart.Night:
                SpawnEnemies();
                break;


            case DayPart.Morning:
                RemoveEnemies();
                break;
        }
    }

    private void SpawnEnemies()
    {
        int count = enemyCount;


        for(int i = 0; i < count; i++)
        {
            EnemySpawnZone zone =
                zones[Random.Range(0, zones.Length)];


            EnemyController enemy =
                Instantiate(
                    enemyPrefab,
                    zone.GetRandomSpawnPoint(),
                    Quaternion.identity);


            enemies.Add(enemy);
            enemy.Init(100, 10, 3, 25, 9);
            enemy.SetTarget(target);
        }
    }


    private void RemoveEnemies()
    {
        foreach(var enemy in enemies)
        {
            if(enemy != null)
                Destroy(enemy.gameObject);
        }

        enemies.Clear();
    }
}