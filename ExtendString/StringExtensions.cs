using System;
using System.Collections.Generic;
using System.Text;

namespace ExtendString
{
    public static class StringExtensions
    {

        private static readonly Random Random;
        
        static StringExtensions()
        {
            Random = new Random();
        }
        
        public static string ToRandomCase(this string s)
        {
            StringBuilder newString = new StringBuilder();
            foreach (char c in s)
            {
                char newC = Random.Next(0, 2) == 0 ? char.ToLower(c) : char.ToUpper(c);
                newString.Append(newC);
            }
            return newString.ToString();
        }
        
        public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, int count, Func<TSource, bool> predicate)
        {
            int done = 0;
            foreach (TSource element in source)
            {
                if (predicate(element))
                {
                    yield return element;
                }
                done++;
                if (done > count) break;
            }
        }
        
    }
}