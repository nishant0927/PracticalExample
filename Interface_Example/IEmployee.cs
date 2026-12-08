using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Example
{
    public interface IEmployee:Class1
    {
        int EmployeeId { get; set; }
        string EmployeeName { get; set; }
        void CalculateSalary();
        event EventHandler EmployeeUpdated;
    }
}
