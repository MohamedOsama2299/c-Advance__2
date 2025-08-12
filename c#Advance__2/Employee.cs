using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Advance__2
{
    internal class Employee : IComparable
    {
        public int id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }

        public int CompareTo(object? other)
        {
            Employee E=(Employee)other;
            return this.Age.CompareTo(E.Age);
        }

        public override string ToString()
        {
            return $" ID:{id}, Name :{Name},Salary {Salary},Age {Age}";
        }
    }
}
