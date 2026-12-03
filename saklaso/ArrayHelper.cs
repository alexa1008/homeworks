using System;
using System.Collections.Generic;
using System.Text;

namespace saklaso
{
    internal static class ArrayHelper
    {
        //public static void PrintArray(int[] arr)
        //{
        //    foreach (var item in arr)
        //    {
        //        Console.WriteLine(item);
        //    }
        //}

        public static void PrintArray<T>(this T[] arr)
        {
            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }
        }
        public static void SayHello(string name)
        {
            Console.WriteLine($"GAMARJOBA {name}");
        }
}
