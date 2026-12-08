using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClassExample
{
    public class FullTimeEmployee : Employee
    {
        private double _monthlySalary;

        public FullTimeEmployee(int employeeId, string name, string department,double monthlySalary):base(employeeId, name, department)
        {
            _monthlySalary = monthlySalary;
        }
        public override double CalculateSalary()
        {
            return _monthlySalary;
        }
    }
}
