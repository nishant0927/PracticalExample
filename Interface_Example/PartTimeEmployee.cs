using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Example
{
    public class PartTimeEmployee: IEmployee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public event EventHandler EmployeeUpdated;

        public void CalculateSalary()
        {
            Console.WriteLine("Part Time Employee Salary: 20000");
        }

        public void UpdateEmployee()
        {
            EmployeeName = "Nishant Kumar";
            Console.WriteLine("Part Time Employee details updated.");
            EmployeeUpdated?.Invoke(this, EventArgs.Empty);
        }
    }
    
}
