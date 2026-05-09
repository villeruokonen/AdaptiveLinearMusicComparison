using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private float _spawnRate;
    [SerializeField] private float _spawnRateJitter = 0.2f;

    private int _maxCount = 4;

    private HashSet<PooledEnemy> _pool = new();

    private int _totalSpawns;

    public int RemainingEnemiesToSpawn => _maxCount - _totalSpawns;

    public void SpawnEnemies(int maxCount)
    {
        _maxCount = maxCount;
        _totalSpawns = 0;

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (_totalSpawns < _maxCount)
        {
            CreateEnemy();
            _totalSpawns++;

            yield return new WaitForSeconds(_spawnRate + Random.Range(-_spawnRateJitter, _spawnRateJitter));
        }
    }

    private void CreateEnemy()
    {
        if (_pool.Count == 0 || _pool.Count(e => e.Available) == 0)
        {
            var enemyObject = Instantiate(_enemyPrefab, transform.position, Quaternion.identity);
            var enemy = enemyObject.GetComponent<Enemy>();
            enemy.NetworkObject.Spawn();

            _pool.Add(new PooledEnemy(enemy));
        }
        else
        {
            var pooledEnemy = _pool.First(e => e.Available);

            StartCoroutine(ResetPooledEnemy(pooledEnemy));
        }
    }

    private IEnumerator ResetPooledEnemy(PooledEnemy pooledEnemy)
    {
        pooledEnemy.Available = false;
        var enemy = pooledEnemy.Enemy;
        Vector3 targetPosition = transform.position;
        enemy.NetworkTransform.TeleportPosition(targetPosition);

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
