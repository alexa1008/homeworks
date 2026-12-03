using System;
using System.Collections.Generic;
using System.Text;

namespace saklaso
{
    internal interface IDamagable
    {
        void takedamage(int damage);
        void attack(int damage);
    }
}
