using System;
using UnityEngine;

namespace Arena.GameEntity
{
    public class Player: MonoBehaviour
    {
        public static Player Instance { get; private set; }


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                Debug.LogError($"Дубликат игрока {name}");
            }
        }
    }
}