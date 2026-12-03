using System;
using System.Collections.Generic;
using System.Text;

namespace saklaso
{
    internal class Food : Sprite, IEatable
    {
        public void die()
        {
            Console.WriteLine("i am dying");
        }
    }
}
