using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba_17
{
    internal class Admin
    {
        private List<Car> cars = new List<Car>();

        public void ShowAll()
        {
            string[] lines = File.ReadAllLines("Data/Car.txt");
            


            foreach (var item in cars)
            {
                Console.WriteLine(lines);
            }
        }
    }
}
