using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Arena.Level
{
    public class SpawnPoint: MonoBehaviour
    {
        [SerializeField] private float spawnRadius = 5f;
        
        public void Spawn(GameObject obj)
        {
            obj.transform.position = GetRandomPositionInRadius(obj);
        }
        
        private Vector3 GetRandomPositionInRadius(GameObject obj)
        {
            var randomCircle = Random.insideUnitCircle * spawnRadius;
            return transform.position + new Vector3(randomCircle.x, obj.transform.position.y, randomCircle.y);
        }
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, spawnRadius);
        }
    }
}