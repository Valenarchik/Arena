using System;
using System.Collections;
using Arena.GameEntity;
using Arena.Utilities;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Arena.Level
{
    public class WaveGenerator: MonoBehaviour
    {
        [SerializeField] private WaveGeneratorSettings settings;
        private SpawnPoint[] spawnPoints;

        private int waveCount;
        private int enemyCount;
        private float enemySpeed;
        private float enemyCooldown;

        private bool waveFinished;
        private int diedEnemies;

        public int WaveCount => waveCount;
        public float TimeBetweenWaveInSeconds => settings.TimeBetweenWaveInSeconds;
        public int EnemyCount => enemyCount;
        public int DiedEnemies => diedEnemies;

        public event Action OnWave;
        public event Action OnDieEnemy;
        
        private void Start()
        {
            spawnPoints = FindObjectsOfType<SpawnPoint>();
            
        }

        public void StartSpawnEnemies()
        {
            StopAllCoroutines();
            waveCount = 0;
            enemyCount = settings.EnemyCount;
            enemySpeed = settings.Speed;
            enemyCooldown = settings.EnemySpawnCooldownInSeconds;
            StartCoroutine(SpawnEnemiesCoroutine());
        }

        private IEnumerator SpawnEnemiesCoroutine()
        {
            while (true)
            {
                waveFinished = false;
                diedEnemies = 0;
                waveCount++;
                OnWave.SafeInvoke();
                yield return new WaitForSeconds(settings.TimeBetweenWaveInSeconds);
                yield return SpawnEnemies();
                yield return new WaitWhile(() => !waveFinished);
                ApplyAllModifiers();
            }
        }

        private IEnumerator SpawnEnemies()
        {
            for (var i = 0; i < enemyCount; i++)
            {
                var instance = Entity.Create(settings.EnemyPrefab, 100, enemySpeed);
                instance.Died += EntityOnDied;
                var randomSpawn = spawnPoints.RandomElement();
                randomSpawn.Spawn(instance.gameObject);
                instance.GetComponent<Enemy>().Initialize(Player.Instance);
                yield return new WaitForSeconds(enemyCooldown * Random.Range(0f, 1f));
            }
        }

        private void EntityOnDied(Entity entity)
        {
            Destroy(entity.gameObject);
            diedEnemies++;
            waveFinished = diedEnemies == enemyCount;
            OnDieEnemy.SafeInvoke();
        }

        private void ApplyAllModifiers()
        {
            enemyCount = (int) settings.EnemyCountModifier.Apply(enemyCount);
            enemySpeed = settings.SpeedModifier.Apply(enemySpeed);
            enemyCooldown = settings.EnemySpawnCooldownModifier.Apply(enemyCooldown);
        }
    }
}