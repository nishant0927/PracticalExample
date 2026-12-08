using Interface_Example;

public class Program
{
    static void Main()
    {
        IEmployee employee = new FulltimeEmployee();
        employee.EmployeeId = 101;
        employee.EmployeeName = "John Doe";
        Console.WriteLine($"Employee ID: {employee.EmployeeId}, Employee Name: {employee.EmployeeName}");
        employee.CalculateSalary();
        employee.EmployeeUpdated += (sender,e) =>
        {
            Console.WriteLine($"Employee Updated: {employee.EmployeeName}");
        };
        ((FulltimeEmployee)employee).UpdateEmployee();
    }
}
