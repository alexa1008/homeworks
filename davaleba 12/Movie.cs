using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba_12
{
    internal class Movie
    {
        public Movie(string name, int year)
        {
            Name = name;
            Year = year;
        }

        public string Name { get; set; }
        public int Year { get; set; }
    }
}
