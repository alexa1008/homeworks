using System;
using System.Collections.Generic;
using System.Text;

namespace saklaso
{
    internal class Gamer : Sprite, IDamagable ,IEatable
    {
        public void attack(int damage)
        {
            Console.WriteLine("i am attacking");
        }

        public void takedamage(int damage)
        {
            Console.WriteLine("i am taking");
        }

        public void die()
        {
            Console.WriteLine("i am dying, but i will return!");
        }
    }
}
