using UnityEngine;
using UnityEngine.AI;

namespace Arena.GameEntity
{
    public class Enemy: MonoBehaviour
    {
        [SerializeField] private NavMeshAgent navMeshAgent;

        private Player target;
        
        public void Initialize(Player target)
        {
            navMeshAgent.speed = GetComponent<Entity>().Speed;
            navMeshAgent.enabled = true;
            this.target = target;
        }

        private void Update()
        {
            if (target == null)
            {
                return;
            }
                
            Move();
        }
        
        private void Move()
        {
            navMeshAgent.SetDestination(Player.Instance.transform.position);
        }
    }
}