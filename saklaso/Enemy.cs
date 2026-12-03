using System;
using System.Collections.Generic;
using System.Text;

namespace saklaso
{
    internal class Enemy:Sprite , IDamagable
    {
        public void attack(int damage)
        {
            Console.WriteLine("i am attacking");
        }

        public void takedamage(int damage)
        {
            Console.WriteLine("i am taking");
        }
    }
}
