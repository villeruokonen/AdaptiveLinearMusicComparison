using System;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Manages all enemy spawners
/// </summary>
public class SpawnerManager : MonoBehaviour
{
    [SerializeField] private EnemySpawner[] _spawners;

    public int GetNumRemainingEnemiesToSpawn()
    {
        int remaining = 0;
        foreach (var spawner in _spawners)
        {
            remaining += spawner.RemainingEnemiesToSpawn;
        }

        return remaining;
    }

    public int GetNumLivingEnemies()
    {
        var allEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        int livingEnemies = 0;
        foreach (var enemy in allEnemies)
        {
            if (!enemy.GetComponent<Health>().IsDead)
                livingEnemies++;
        }

        return livingEnemies;
    }

    public int GetNumLivingEnemiesForIntensity()
    {
        var allEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        int livingEnemies = 0;
        foreach (var enemy in allEnemies)
        {
            if (!enemy.GetComponent<Health>().IsDead)
                livingEnemies += enemy.CombatIntensityWeight;
        }

        return livingEnemies;
    }

    public void SpawnEnemies(int numEnemies, int round)
    {
        int enemiesToAssign = numEnemies;
        int variation = 1;
        int numEnemiesPerSpawner = enemiesToAssign / _spawners.Length;
        foreach (var spawner in _spawners)
        {
            if (enemiesToAssign <= 0)
                break;

            int actualAssignments = Mathf.Min(numEnemiesPerSpawner + Random.Range(-variation, variation + 1), enemiesToAssign);

            spawner.SpawnEnemies(actualAssignments, round);
            enemiesToAssign -= actualAssignments;
        }
    }
}
