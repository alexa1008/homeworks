using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba10
{
    internal class Receptionist: Employee
    {
        private int _registeredPatients;

        public int RegisteredPatients
        {
            get { return _registeredPatients; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException(" raodenoba 0ze naklebi ar unda iyos");
                }
                _registeredPatients = value;
            }
        }
        public override void PerformDuty()
        {
            Console.WriteLine("registratori pacients aregistrirebs");
        }

        public override decimal CalculateBonus()
        {
            return RegisteredPatients * 5m;
        }
    }
}
