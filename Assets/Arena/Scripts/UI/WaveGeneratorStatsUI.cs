using System.Collections;
using Arena.Level;
using TMPro;
using UnityEngine;

namespace Arena.UI
{
    public class WaveGeneratorStatsUI: MonoBehaviour
    {
        [SerializeField] private WaveGenerator waveGenerator;
        [SerializeField] private TMP_Text waveNumber;
        [SerializeField] private TMP_Text waveTime;
        [SerializeField] private TMP_Text enemiesCount;

        private void OnEnable()
        {
            waveGenerator.OnWave += OnWave;
            waveGenerator.OnDieEnemy += OnDieEnemy;
        }

        private void OnDisable()
        {
            waveGenerator.OnWave -= OnWave;
            waveGenerator.OnDieEnemy -= OnDieEnemy;
        }

        private void OnWave()
        {
            waveNumber.text = $"Волна {waveGenerator.WaveCount}";
            OnDieEnemy();
            StopAllCoroutines();
            StartCoroutine(AnimateTime(waveGenerator.TimeBetweenWaveInSeconds));
        }
        
        private void OnDieEnemy()
        {
            enemiesCount.text = $"Осталось врагов: {waveGenerator.EnemyCount - waveGenerator.DiedEnemies}";
        }

        private IEnumerator AnimateTime(float time)
        {
            while (time > 0)
            {
                waveTime.text = $"{time:F2}";
                yield return null;
                time -= Time.deltaTime;
            }
            
            waveTime.text = "0";
        }
    }
}