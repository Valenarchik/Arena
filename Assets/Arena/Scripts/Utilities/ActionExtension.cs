using System;
using UnityEngine;

namespace Arena.Utilities
{
    public static class ActionExtension
    {
        public static void SafeInvoke(this Action action)
        {
            try
            {
                action?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
        
        public static void SafeInvoke<T>(this Action<T> action, T parameter)
        {
            try
            {
                action?.Invoke(parameter);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
    }
}