public class Program
{
    static void Main()
    {
        int a = 100;

        // Copy value of a into b
        int b = a;

        // Change b
        b = 200;
        Console.WriteLine("Value of a: " + a);
        Console.WriteLine("Value of b: " + b);


        Employee emp1 = new Employee();

        emp1.Name = "Rahul";
        emp1.Salary = 30000;

        // Copy reference of emp1 into emp2
        Employee emp2 = emp1;

        // Change through emp2
        emp2.Salary = 50000;

        Console.WriteLine("Employee 1 Salary: " + emp1.Salary);
        Console.WriteLine("Employee 2 Salary: " + emp2.Salary);
    }
}

class Employee
{
    public string Name { get; set; }
    public int Salary { get; set; }
}
