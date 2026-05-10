using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public struct EnemyType
    {
        public GameObject prefab;
        [Range(0f, 1f)] public float baseChance;
        public float chanceIncreasePerRound;
        [Min(1)] public int combatIntensityWeight;
        [Min(1)] public int minRound;
    }

    [SerializeField] private EnemyType[] _enemyTypes;
    [SerializeField] private float _spawnRate;
    [SerializeField] private float _spawnRateJitter = 0.2f;

    private int _maxCount = 4;

    private Dictionary<int, HashSet<PooledEnemy>> _poolsByType = new();

    private int _totalSpawns;

    private int _round;

    public int RemainingEnemiesToSpawn => _maxCount - _totalSpawns;

    public void SpawnEnemies(int maxCount, int round)
    {
        _maxCount = maxCount;
        _totalSpawns = 0;
        _round = round;

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (_totalSpawns < _maxCount)
        {
            yield return new WaitForSeconds(_spawnRate + Random.Range(-_spawnRateJitter, _spawnRateJitter));

            CreateEnemy();
            _totalSpawns++;
        }
    }

    private void CreateEnemy()
    {
        if (_enemyTypes == null || _enemyTypes.Length == 0)
        {
            Debug.LogError("No enemy types configured in EnemySpawner!");
            return;
        }

        int typeIndex = PickEnemyTypeIndex();
        EnemyType selectedType = _enemyTypes[typeIndex];

        if (!_poolsByType.ContainsKey(typeIndex))
            _poolsByType[typeIndex] = new HashSet<PooledEnemy>();

        HashSet<PooledEnemy> pool = _poolsByType[typeIndex];

        if (pool.Count == 0 || pool.Count(e => e.Available) == 0)
        {
            var enemyObject = Instantiate(selectedType.prefab, transform.position, Quaternion.identity);
            var enemy = enemyObject.GetComponent<Enemy>();
            enemy.InitializeForRound(_round, selectedType.combatIntensityWeight);

            pool.Add(new PooledEnemy(enemy));
        }
        else
        {
            var pooledEnemy = pool.First(e => e.Available);
            StartCoroutine(ResetPooledEnemy(pooledEnemy, selectedType.combatIntensityWeight));
        }
    }

    private int PickEnemyTypeIndex()
    {
        float[] adjustedChances = new float[_enemyTypes.Length];
        float totalChance = 0f;

        for (int i = 0; i < _enemyTypes.Length; i++)
        {
            if (_round < _enemyTypes[i].minRound)
            {
                adjustedChances[i] = 0f;
                continue;
            }

            float adjustedChance = _enemyTypes[i].baseChance +
                (_enemyTypes[i].chanceIncreasePerRound * Mathf.Max(0, _round - 1));
            adjustedChances[i] = Mathf.Clamp01(adjustedChance);
            totalChance += adjustedChances[i];
        }

        if (totalChance <= 0f)
        {
            for (int i = 0; i < _enemyTypes.Length; i++)
            {
                if (_round >= _enemyTypes[i].minRound)
                    return i;
            }

            return 0;
        }

        float roll = Random.value * totalChance;
        float accumulated = 0f;

        for (int i = 0; i < adjustedChances.Length; i++)
        {
            accumulated += adjustedChances[i];
            if (roll <= accumulated)
                return i;
        }

        return _enemyTypes.Length - 1;
    }

    private IEnumerator ResetPooledEnemy(PooledEnemy pooledEnemy, int combatIntensityWeight)
    {
        pooledEnemy.Available = false;
        var enemy = pooledEnemy.Enemy;
        enemy.InitializeForRound(_round, combatIntensityWeight);
        enemy.SetPosition(transform.position);

        yield return new WaitForSeconds(0.1f);
        
        enemy.ResetEnemy();
    }

    private class PooledEnemy
    {
        public Enemy Enemy;
        public bool Available;

        public PooledEnemy(Enemy enemy)
        {
            Enemy = enemy;
            enemy.OnDeath.AddListener(() => Available = true);
        }
    }
}
