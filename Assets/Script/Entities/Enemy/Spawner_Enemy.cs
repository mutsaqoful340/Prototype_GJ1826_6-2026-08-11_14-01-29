using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner_Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject playerConstraint;
    [SerializeField] private GameObject[] enemyPrefab;
    [SerializeField] private float minSpawnRadius = 10f;
    [SerializeField] private float maxSpawnRadius = 20f;
    [SerializeField] private int enemiesToSpawn = 3;
    [SerializeField] private float spawnInterval = 3f;

    private float _spawnTimer;

    [Header("Additional References")]
    public GameObject folder;

    void Start()
    {
        if (folder == null)
        {
            Debug.LogWarning("Spawner_Enemy: 'folder' is not assigned. Enemies will be spawned at root level.");
        }
    }

    private void Update()
    {
        _spawnTimer -= Time.deltaTime;
        if (_spawnTimer <= 0f)
        {
            SpawnEnemy();
            _spawnTimer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab != null && folder != null)
        {
            Vector3 center = playerConstraint != null ? playerConstraint.transform.position : Vector3.zero;
            for (int i = 0; i < enemiesToSpawn; i++)
            {
                GameObject prefab = enemyPrefab[Random.Range(0, enemyPrefab.Length)];
                float radius = Random.Range(minSpawnRadius, maxSpawnRadius);
                Vector2 randomCircle = Random.insideUnitCircle.normalized * radius;
                Vector3 spawnPos = center + new Vector3(randomCircle.x, 0f, randomCircle.y);
                GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity, folder.transform);
            }
        }
        else
        {
            Debug.LogWarning("Enemy prefab or spawn point is not assigned.");
        }
    }
}
