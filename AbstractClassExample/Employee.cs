using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClassExample
{
    public abstract class Employee
    {
        // 1. Field
        protected int _employeeId;
        // 2. Properties
        public string Name { get; set; }
        public string Department { get; set; }
        // 3. Constructor
        public Employee(int employeeId, string name, string department)
        {
            _employeeId = employeeId;
            Name = name;
            Department = department;
        }
        // 4. Implemented (Normal) Method
        public void DisplayDetails()
        {
            Console.WriteLine("Employee ID: " + _employeeId);
            Console.WriteLine("Employee Name: " + Name);
            Console.WriteLine("Department: " + Department);
        }
        // 5. Non-implemented (Abstract) Method
        public abstract double CalculateSalary();


    }
}
