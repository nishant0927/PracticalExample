using AbstractClassExample;

public class Program
{
    static void Main()
    {
        // Full Time Employee
        Employee emp1 = new FullTimeEmployee(101, "Rahul", "IT", 50000);
        emp1.DisplayDetails();
        Console.WriteLine("Salary: " + emp1.CalculateSalary());

        Console.WriteLine("----------------");

        // Part Time Employee
        Employee emp2 = new PartTimeEmployee(102, "Amit", "Support", 200, 100);
        emp2.DisplayDetails();
        Console.WriteLine("Salary: " + emp2.CalculateSalary());
    }

}
