using System;
using System.Collections.Generic;
using System.Text;

namespace davaleba_12
{
    internal class Student
    {
        public Student(string name, string surname, int age, int point)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Point = point;
        }

        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public int Point { get; set; }
    }
}
