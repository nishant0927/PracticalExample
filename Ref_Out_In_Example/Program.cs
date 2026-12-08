using Ref_Out_In_Example;

public class Program
{

    static void Main()
    {
        //Ref
        decimal salary = 30000;
        Ref.UpdateSalary(ref salary);
        Console.WriteLine(salary);
        //Out
        int employeeId;
        Out.GetEmployee(out employeeId);
        Console.WriteLine(employeeId);
        //In
        decimal basicSalary = 30000;
        In.CalculateBonus(in basicSalary);
        Console.WriteLine(basicSalary);

    }
}
