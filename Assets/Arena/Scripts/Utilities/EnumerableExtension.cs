using System;
using System.Collections.Generic;
using System.Linq;

namespace Arena.Utilities
{
    public static class EnumerableExtension
    {
        public static T RandomElement<T>(this IEnumerable<T> enumerable, Random random = null)
        {
            if (enumerable is null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            random ??= new Random();
            
            var list = enumerable as IReadOnlyList<T> ?? enumerable.ToList();
            return list.Count == 0
                ? throw new InvalidOperationException("Cant get random element because enumerable is empty!")
                : list[random.Next(0, list.Count)];
        }
    }
}