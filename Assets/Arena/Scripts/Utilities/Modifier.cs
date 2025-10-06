using System;
using UnityEngine;

namespace Arena.Utilities
{
    [Serializable]
    public class Modifier
    {
        [SerializeField] private Mode mode;
        [SerializeField] private float modifier;

        public float Apply(float value)
        {
            return mode switch
            {
                Mode.Add => value + modifier,
                Mode.Multiplication => value * modifier,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        
        private enum Mode
        {
            Add,
            Multiplication
        }
    }
}