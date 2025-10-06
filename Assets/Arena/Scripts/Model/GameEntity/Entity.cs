using System;
using Arena.Utilities;
using UnityEngine;

namespace Arena.GameEntity
{
    public class Entity: MonoBehaviour
    {
        [SerializeField] private float maxHp;
        [SerializeField] private float hp;
        [SerializeField] private float speed;
        
        public float MaxHp
        {
            get => maxHp;
            set => maxHp = Mathf.Max(0, value);
        }
        
        public float Hp
        {
            get => hp;
            set
            {
                if (IsDied)
                {
                    return;
                }
                
                this.hp = Mathf.Clamp(value, 0, MaxHp);

                if (hp == 0)
                {
                    IsDied = true;
                    Died.SafeInvoke(this);
                }
            }
        }

        public float Speed => speed;
        public bool IsDied { get; private set; }
        public event Action<Entity> Died;
        

        public static Entity Create(GameObject prefab, float hp, float speed)
        {
            if (prefab == null)
            {
                return null;
            }
            
            var instance = Instantiate(prefab).AddComponent<Entity>();
            instance.maxHp = instance.hp = hp;
            instance.speed = speed;
            return instance;
        }
    }
}