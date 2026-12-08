using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClassExample
{
    public class PartTimeEmployee : Employee
    {
        private double _hourlyRate;
        private int _totalHours;
        public PartTimeEmployee(int employeeId,string name,string department,double hourlyRate,int totalHours): base(employeeId, name, department)
        {
            _hourlyRate = hourlyRate;
            _totalHours = totalHours;
        }
        public override double CalculateSalary()
        {
            return _hourlyRate * _totalHours;
        }

        
    }
}
