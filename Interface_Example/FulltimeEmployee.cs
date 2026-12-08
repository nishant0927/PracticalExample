using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Example
{
    public class FulltimeEmployee : IEmployee
    {
        public int EmployeeId { get ; set; }
        public string EmployeeName { get; set; }

        public event EventHandler EmployeeUpdated;

        public void CalculateSalary()
        {
            Console.WriteLine("Full Time Employee Salary: 50000");
        }

        public void UpdateEmployee()
        {
            EmployeeName = "Nishant";
            Console.WriteLine("Full Time Employee details updated.");
            EmployeeUpdated?.Invoke(this, EventArgs.Empty);
        }
    }
}
