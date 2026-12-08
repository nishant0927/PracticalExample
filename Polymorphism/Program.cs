using Polymorphism;

public class Program
{
    
    static void Main()
    {

        // call Method Overloading
        Console.WriteLine("Method Overloading Example:");
        Calculator calculator = new Calculator();
       int result1= calculator.Add(5, 10);
        double result2 = calculator.Add(5.7, 8.9);
        int result3 = calculator.Add(2, 4, 6);
        Console.WriteLine($"Addition of two int No:  {result1}");
        Console.WriteLine($"Addition of two double No:  {result2}");
        Console.WriteLine($"Addition of three int No:  {result3}");
        Console.WriteLine();
       // call Method Overriding
       Console.WriteLine("Method Overriding Example:");
        PaymentService payment;
        payment = new CreditCardPayment();
        payment.ProcessPayment(5000);

        payment = new UPIPayment();
        payment.ProcessPayment(2000);

        payment = new NetBankingPayment();
        payment.ProcessPayment(3000);


    }
}
