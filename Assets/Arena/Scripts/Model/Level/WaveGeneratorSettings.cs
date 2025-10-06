using Arena.Utilities;
using UnityEngine;

namespace Arena.Level
{
    [CreateAssetMenu]
    public class WaveGeneratorSettings: ScriptableObject
    {
        [SerializeField] private GameObject enemyPrefab;
        
        [Header("")]
        [SerializeField, Min(0)] private int enemyCount = 1;
        [SerializeField] private Modifier enemyCountModifier;
        [Header("")]
        [SerializeField, Min(0)] private float speed = 10;
        [SerializeField] private Modifier speedModifier;
        [Header("")]
        [SerializeField, Min(0)] private float timeBetweenWaveInSeconds = 1;

        [Header("")] 
        [SerializeField, Min(0)] private float enemySpawnCooldownInSeconds = 1;
        [SerializeField] private Modifier enemySpawnCooldownModifier;

        public GameObject EnemyPrefab => enemyPrefab;
        public int EnemyCount => enemyCount;
        public Modifier EnemyCountModifier => enemyCountModifier;
        public float Speed => speed;
        public Modifier SpeedModifier => speedModifier;
        public float TimeBetweenWaveInSeconds => timeBetweenWaveInSeconds;
        public float EnemySpawnCooldownInSeconds => enemySpawnCooldownInSeconds;
        public Modifier EnemySpawnCooldownModifier => enemySpawnCooldownModifier;
    }
}