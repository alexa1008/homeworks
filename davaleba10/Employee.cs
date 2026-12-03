using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba10
{
    internal class Employee
    {
        public string Fullname { get; set; }

		private decimal _salary;

		public decimal Salary
		{
			get { return _salary; }
			set { 
				if(value <= 0)
				{
                    throw new ArgumentException("the salary is incorrect");
                }
                _salary = value;
            }
			
		}


		public void ShowInfo()
		{ 
            Console.WriteLine($"{Fullname}, {Salary}");
        }

		public virtual void PerformDuty()
		{
            Console.WriteLine("movaleobis shesruleba");
		}

		public virtual decimal CalculateBonus()
		{
			return 0m;
		}

    }
}
