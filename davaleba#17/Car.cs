using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba_17
{
    internal class Car
    {
        public Car(string mark, string model, int year, decimal price, string color)
        {
            Mark = mark;
            Model = model;
            Year = year;
            Price = price;
            Color = color;
        }

        public string Mark { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string Color { get; set; }




    }
}
