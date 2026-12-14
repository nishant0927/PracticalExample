using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor_Example
{
    public class Employee
    {
        private Employee()
        {
            Console.WriteLine("Private Constructor called");
        }
        public int Id { get; set; }
    }

    //public class FullTimeEmployee : Employee
    //{

    //}
}
