using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba10
{
    internal class Doctor : Employee
    {
        public string Specialization { get; set; }

        private int _patientsExamined;

        public int PatientsExamined
        {
            get { return _patientsExamined; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("pacientebis raodenoba 0ze naklebi ar unda iyos");
                }
                _patientsExamined = value;
            }
        }


        public override void PerformDuty()
        {
            Console.WriteLine("eqimi pacients sinjavs");
        }

        public override decimal CalculateBonus()
        {
            return PatientsExamined * 20m;
        }

    }
}

