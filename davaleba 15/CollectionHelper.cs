using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba_15
{
    internal class CollectionHelper
    {
        public static void PrintReverse<T>(IList<T> source)
        {
            for (int i = source.Count - 1; i >= 0; i--)
            {
                Console.WriteLine(source[i]);
            }
        }

        public static T GetFirstElement<T>(IList<T> source)
        {
            return source[0];
        }

        public static T GetLastElement<T>(IList<T> source)
        {
            return source[source.Count - 1];
        }

        public static bool ContainsElement<T>(IList<T> source, T value)
        {
            foreach (var item in source)
            {
                if (item.Equals(value))
                {
                    return true;
                }
            }
            return false;
        }

        public static int CountElements<T>(IList<T> source)
        {
            int count = 0;

            foreach (var item in source)
            {
                count++;
            }

            return count;
        }
        public static int FindIndex<T>(IList<T> source, T value)
        {
            for (int i = 0; i < source.Count; i++)
            {
                if (source[i].Equals(value))
                {
                    return i ;
                }
            }
            return -1;
        }
    }
}
