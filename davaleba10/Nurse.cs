using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba10
{
    internal class Nurse:Employee
    {
        public string Departament { get; set; }


        private int _shiftsCompleted;

        public int ShiftsCompleted
        {
            get { return _shiftsCompleted; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException(" raodenoba 0ze naklebi ar unda iyos");
                }
                _shiftsCompleted = value;
            }
        }

        public override void PerformDuty()
        {
            Console.WriteLine("eqtani pacients exmareba");
        }

        public override decimal CalculateBonus()
        {
            return ShiftsCompleted*10m;
        }
    }
}
